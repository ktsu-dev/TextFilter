// Copyright (c) 2023-2026 ktsu-dev contributors

namespace ktsu.TextFilter;

using System.Collections.Generic;

using DotNet.Globbing;
using DotNet.Globbing.Evaluation;
using DotNet.Globbing.Token;

/// <summary>
/// Matches a parsed DotNet.Glob pattern in time proportional to the pattern times the text.
/// </summary>
/// <remarks>
/// DotNet.Glob backtracks recursively over every <c>*</c>, so a pattern with several stars that fails
/// near the end of a long token costs exponential time: <c>*-*-*-*-*-*-*-*x</c> against an 80-dash line
/// took almost a minute (ktsu-dev/TextFilter#131). Between its stars a pattern is a run of tokens that
/// each consume a fixed number of characters, so the pattern is split at the stars into fixed-length
/// segments. The first segment must match at the start and the last at the end; each segment between
/// them is placed at the leftmost position it matches, which leaves the most room for the ones after it
/// and so never needs revisiting. The segments are evaluated with DotNet.Glob's own token evaluators,
/// built with the same options, so literals, <c>?</c>, character lists, ranges, negation and case
/// sensitivity behave exactly as before.
/// <para>
/// TextFilter masks path separators before parsing, so its <c>*</c> already matches any character.
/// A pattern still holding a path separator or a <c>**</c> directory wildcard, which TextFilter's own
/// preprocessing removes, or any token this class does not know, is left to DotNet.Glob unchanged.
/// </para>
/// </remarks>
internal sealed class LinearGlobMatcher
{
	private readonly Glob glob;

	// The fixed-length segments between the stars, and each segment's length in characters. Null when
	// the pattern is left to DotNet.Glob.
	private readonly IGlobTokenEvaluator[][]? segments;
	private readonly int[]? segmentLengths;

	private LinearGlobMatcher(Glob glob, IGlobTokenEvaluator[][]? segments, int[]? segmentLengths, SupplementaryCharacterMap supplementaryCharacters)
	{
		this.glob = glob;
		this.segments = segments;
		this.segmentLengths = segmentLengths;
		SupplementaryCharacters = supplementaryCharacters;
	}

	/// <summary>
	/// The stand-ins the pattern was parsed with, which a text must be given before it is matched.
	/// </summary>
	internal SupplementaryCharacterMap SupplementaryCharacters { get; }

	/// <summary>
	/// Creates a matcher for <paramref name="glob"/>, which must have been parsed with <paramref name="options"/>
	/// from a pattern that <paramref name="supplementaryCharacters"/> was applied to.
	/// </summary>
	internal static LinearGlobMatcher Create(Glob glob, GlobOptions options, SupplementaryCharacterMap supplementaryCharacters)
	{
		GlobTokenEvaluatorFactory factory = new(options.Evaluation);
		List<IGlobTokenEvaluator[]> segments = [];
		List<int> segmentLengths = [];
		List<IGlobTokenEvaluator> current = [];
		int currentLength = 0;

		foreach (IGlobToken token in glob.Tokens)
		{
			if (token is WildcardToken)
			{
				segments.Add([.. current]);
				segmentLengths.Add(currentLength);
				current.Clear();
				currentLength = 0;
				continue;
			}

			IGlobTokenEvaluator? evaluator = token switch
			{
				LiteralToken literal => factory.CreateTokenEvaluator(literal),
				AnyCharacterToken anyCharacter => factory.CreateTokenEvaluator(anyCharacter),
				CharacterListToken characterList => factory.CreateTokenEvaluator(characterList),
				LetterRangeToken letterRange => factory.CreateTokenEvaluator(letterRange),
				NumberRangeToken numberRange => factory.CreateTokenEvaluator(numberRange),
				_ => null,
			};

			if (evaluator is null || evaluator.ConsumesVariableLength)
			{
				return new(glob, null, null, supplementaryCharacters);
			}

			current.Add(evaluator);
			currentLength += evaluator.ConsumesMinLength;
		}

		segments.Add([.. current]);
		segmentLengths.Add(currentLength);
		return new(glob, [.. segments], [.. segmentLengths], supplementaryCharacters);
	}

	/// <summary>
	/// Determines whether <paramref name="text"/> matches the whole pattern.
	/// </summary>
	internal bool IsMatch(string text)
	{
		if (segments is null || segmentLengths is null)
		{
			return glob.IsMatch(text);
		}

		int last = segments.Length - 1;

		if (last == 0)
		{
			return segmentLengths[0] == text.Length && SegmentMatchesAt(segments[0], text, 0);
		}

		if (!SegmentMatchesAt(segments[0], text, 0))
		{
			return false;
		}

		int position = segmentLengths[0];
		int lastStart = text.Length - segmentLengths[last];

		for (int index = 1; index < last; index++)
		{
			int length = segmentLengths[index];
			int start = position;
			while (start + length <= lastStart && !SegmentMatchesAt(segments[index], text, start))
			{
				start++;
			}

			if (start + length > lastStart)
			{
				return false;
			}

			position = start + length;
		}

		return lastStart >= position && SegmentMatchesAt(segments[last], text, lastStart);
	}

	// Takes a string rather than a span: DotNet.Glob's evaluators take a span on .NET and a string on
	// netstandard, and a string converts to either.
	private static bool SegmentMatchesAt(IGlobTokenEvaluator[] segment, string text, int start)
	{
		int position = start;
		foreach (IGlobTokenEvaluator evaluator in segment)
		{
			if (position + evaluator.ConsumesMinLength > text.Length
				|| !evaluator.IsMatch(text, position, out int next))
			{
				return false;
			}

			position = next;
		}

		return true;
	}
}
