// Copyright (c) 2023-2026 ktsu-dev contributors

namespace ktsu.TextFilter;

public static partial class TextFilter
{
	/// <summary>
	/// A glob filter parsed once into the globs each of its tokens resolves to, so matching many items against the
	/// same filter does only the work that depends on the item (#190). It is the single implementation of glob
	/// matching: <see cref="DoesMatchGlob(string, string, TextFilterMatchOptions, TextFilterCaseSensitivity)"/> compiles a filter for one text, and <c>Filter</c> compiles one per call.
	/// </summary>
	private sealed class CompiledGlobFilter
	{
		private static readonly LinearGlobMatcher[][] NoGlobs = [];

		private readonly TextFilterMatchOptions matchOptions;
		private readonly bool hasNoTokens;

		// Set only under ByWholeString when every token is plain and the filter contains whitespace: the whole
		// filter is then also tried as one glob, since no single token can equal a text with a space in it (#113).
		private readonly LinearGlobMatcher[]? wholeFilterGlobs;

		// Unparseable tokens are left out of all three lists. An unparseable excluded token excludes nothing, an
		// unparseable required token matches everything, and an unparseable optional token is dropped before Any or
		// All is applied, so each one has the same effect as not being there.
		private readonly LinearGlobMatcher[][] excluded;
		private readonly LinearGlobMatcher[][] required;
		private readonly LinearGlobMatcher[][] optional;

		private CompiledGlobFilter(TextFilterMatchOptions matchOptions, bool hasNoTokens, LinearGlobMatcher[]? wholeFilterGlobs, LinearGlobMatcher[][] excluded, LinearGlobMatcher[][] required, LinearGlobMatcher[][] optional)
		{
			this.matchOptions = matchOptions;
			this.hasNoTokens = hasNoTokens;
			this.wholeFilterGlobs = wholeFilterGlobs;
			this.excluded = excluded;
			this.required = required;
			this.optional = optional;
		}

		internal static CompiledGlobFilter Compile(string filter, TextFilterMatchOptions matchOptions, TextFilterCaseSensitivity caseSensitivity)
		{
			// Validated here rather than when the first item is matched, so an unknown option fails the same way
			// whether or not there are items.
			_ = matchOptions switch
			{
				TextFilterMatchOptions.ByWholeString or TextFilterMatchOptions.ByWordAll or TextFilterMatchOptions.ByWordAny => 0,
				_ => throw new NotImplementedException($"{nameof(TextFilterMatchOptions)}.{matchOptions} has not been implemented"),
			};

			Dictionary<TextFilterTokenType, HashSet<string>> filterTokens = ExtractGlobFilterTokens(filter);
			if (filterTokens.Count == 0)
			{
				return new(matchOptions, hasNoTokens: true, null, NoGlobs, NoGlobs, NoGlobs);
			}

			LinearGlobMatcher[]? wholeFilterGlobs = null;

			// Each token's prefix escape is removed here too, as ExtractGlobFilterTokens does, or "\+my page"
			// would keep its backslash as a literal separator and never match "+my page" (#216).
			if (matchOptions is TextFilterMatchOptions.ByWholeString
				&& filterTokens.Count == 1
				&& filterTokens.ContainsKey(TextFilterTokenType.Optional))
			{
				string wholeFilter = UnescapeLeadingPrefixes(filter.Trim());
				if (wholeFilter.Any(char.IsWhiteSpace))
				{
					wholeFilterGlobs = ResolveGlob(wholeFilter, caseSensitivity);
				}
			}

			return new(
				matchOptions,
				hasNoTokens: false,
				wholeFilterGlobs,
				Resolve(filterTokens, TextFilterTokenType.Excluded, caseSensitivity),
				Resolve(filterTokens, TextFilterTokenType.Required, caseSensitivity),
				Resolve(filterTokens, TextFilterTokenType.Optional, caseSensitivity));
		}

		private static LinearGlobMatcher[][] Resolve(Dictionary<TextFilterTokenType, HashSet<string>> filterTokens, TextFilterTokenType tokenType, TextFilterCaseSensitivity caseSensitivity)
		{
			if (!filterTokens.TryGetValue(tokenType, out HashSet<string>? tokens))
			{
				return NoGlobs;
			}

			List<LinearGlobMatcher[]> resolved = new(tokens.Count);
			foreach (string token in tokens)
			{
				if (ResolveGlob(token, caseSensitivity) is LinearGlobMatcher[] globs)
				{
					resolved.Add(globs);
				}
			}

			return [.. resolved];
		}

		internal bool Matches(string text)
		{
			if (hasNoTokens)
			{
				return true; // empty filter matches all text
			}

			if (wholeFilterGlobs is not null && AnyGlobMatches(wholeFilterGlobs, Mask(text)))
			{
				return true;
			}

			// Each word is normalized and masked once, rather than once for every glob it is tried against.
			string[] words = MaskedWords(text);

			foreach (LinearGlobMatcher[] globs in excluded)
			{
				if (AnyWordMatches(globs, words))
				{
					return false; // text contains an excluded token
				}
			}

			if (optional.Length != 0)
			{
				// Under ByWordAll every optional token must appear among the words; otherwise any one is enough.
				bool requireAll = matchOptions is TextFilterMatchOptions.ByWordAll;
				bool anyMatched = false;
				bool allMatched = true;
				foreach (LinearGlobMatcher[] globs in optional)
				{
					if (AnyWordMatches(globs, words))
					{
						anyMatched = true;
						if (!requireAll)
						{
							break;
						}
					}
					else
					{
						allMatched = false;
						if (requireAll)
						{
							break;
						}
					}
				}

				if (requireAll ? !allMatched : !anyMatched)
				{
					return false; // optional tokens were set but text does not contain any optional tokens
				}
			}

			// A required token asks whether it appears among the text's words, the same question an excluded token
			// asks, under every match option (see DoesMatchGlob).
			foreach (LinearGlobMatcher[] globs in required)
			{
				if (!AnyWordMatches(globs, words))
				{
					return false; // text does not contain all required tokens
				}
			}

			return true;
		}

		private string[] MaskedWords(string text)
		{
			string[] words = matchOptions is TextFilterMatchOptions.ByWholeString
				? [text]
				: text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);

			for (int i = 0; i < words.Length; i++)
			{
				words[i] = Mask(words[i]);
			}

			return words;
		}

		private static string Mask(string word) => MaskPathSeparators(ToNormalizationFormC(word));

		private static bool AnyWordMatches(LinearGlobMatcher[] globs, string[] maskedWords)
		{
			foreach (string word in maskedWords)
			{
				if (AnyGlobMatches(globs, word))
				{
					return true;
				}
			}

			return false;
		}

		// Every matcher resolved from one filter token shares the token's supplementary character map, so the text is
		// mapped once per token, and a text with no supplementary character is returned as it is (#176).
		private static bool AnyGlobMatches(LinearGlobMatcher[] globs, string maskedText)
		{
			string mappedText = globs[0].SupplementaryCharacters.Apply(maskedText);
			foreach (LinearGlobMatcher glob in globs)
			{
				if (glob.IsMatch(mappedText))
				{
					return true;
				}
			}

			return false;
		}
	}
}
