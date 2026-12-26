// Copyright (c) 2023-2026 ktsu-dev contributors

namespace ktsu.TextFilter;

using System.Collections.Generic;
using System.Text;

/// <summary>
/// Stands in a single UTF-16 code unit for each character outside the Basic Multilingual Plane, so a
/// glob counts an emoji or a CJK Extension B character as the one character the user sees.
/// </summary>
/// <remarks>
/// DotNet.Glob compares UTF-16 code units, so a supplementary character, which is a surrogate pair, is
/// two characters to it: <c>icon?.png</c> missed <c>icon😀.png</c> and <c>x[!a]</c> missed <c>x😀</c>
/// (ktsu-dev/TextFilter#176). Each distinct supplementary character in a pattern is given its own
/// stand-in, applied to the pattern and to every text matched against it, and every supplementary
/// character in a text that the pattern does not name becomes one shared stand-in, which <c>?</c>,
/// <c>*</c> and negated classes count as one character and nothing else matches.
/// <para>
/// The stand-ins are low surrogates, which on their own are not well-formed UTF-16, so they cannot
/// alias a character in well-formed text the way a private-use stand-in would alias an icon glyph
/// (ktsu-dev/TextFilter#194). A lone surrogate already in a pattern or a text is left as it is.
/// </para>
/// </remarks>
internal sealed class SupplementaryCharacterMap
{
	private const char FirstStandIn = '\uDC00';

	// Shared by every supplementary character in a text that the pattern does not name.
	private const char UnnamedStandIn = '\uDFFF';

	/// <summary>
	/// The map for a pattern that names no supplementary character.
	/// </summary>
	internal static SupplementaryCharacterMap Empty { get; } = new([]);

	private readonly Dictionary<int, char> standIns;

	private SupplementaryCharacterMap(Dictionary<int, char> standIns) => this.standIns = standIns;

	/// <summary>
	/// Builds the map for <paramref name="pattern"/>, giving each distinct supplementary character in it
	/// a stand-in, in code point order so a range between two of them keeps its direction.
	/// </summary>
	/// <exception cref="System.ArgumentException">
	/// The pattern names more distinct supplementary characters than there are stand-ins.
	/// </exception>
	internal static SupplementaryCharacterMap Create(string pattern)
	{
		SortedSet<int> codePoints = [];
		int index = 0;
		while (index < pattern.Length)
		{
			if (char.IsSurrogatePair(pattern, index))
			{
				codePoints.Add(char.ConvertToUtf32(pattern, index));
				index += 2;
				continue;
			}

			index++;
		}

		if (codePoints.Count == 0)
		{
			return Empty;
		}

		if (codePoints.Count > UnnamedStandIn - FirstStandIn)
		{
			throw new System.ArgumentException("The pattern names more supplementary characters than can be matched.", nameof(pattern));
		}

		Dictionary<int, char> standIns = [];
		char next = FirstStandIn;
		foreach (int codePoint in codePoints)
		{
			standIns.Add(codePoint, next++);
		}

		return new(standIns);
	}

	/// <summary>
	/// Replaces each supplementary character in <paramref name="value"/> with its stand-in, or with the
	/// shared stand-in if the pattern does not name it. A value with none is returned as it is.
	/// </summary>
	internal string Apply(string value)
	{
		int first = IndexOfSurrogatePair(value, 0);
		if (first < 0)
		{
			return value;
		}

		StringBuilder result = new(value.Length);
		result.Append(value, 0, first);
		int index = first;
		while (index < value.Length)
		{
			if (char.IsSurrogatePair(value, index))
			{
				result.Append(standIns.TryGetValue(char.ConvertToUtf32(value, index), out char standIn) ? standIn : UnnamedStandIn);
				index += 2;
				continue;
			}

			result.Append(value[index]);
			index++;
		}

		return result.ToString();
	}

	private static int IndexOfSurrogatePair(string value, int start)
	{
		for (int index = start; index < value.Length - 1; index++)
		{
			if (char.IsSurrogatePair(value, index))
			{
				return index;
			}
		}

		return -1;
	}
}
