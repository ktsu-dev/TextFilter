// Copyright (c) 2023-2026 ktsu-dev contributors

namespace TextFilter.Test;

using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using ktsu.TextFilter;
using Microsoft.VisualStudio.TestTools.UnitTesting;

[TestClass]
public class TextFilterTests
{
	[TestMethod]
	public void RankWithKeySelectorReturnsCorrectRanking()
	{
		List<(int Id, string Text)> items =
		[
						(1, "hello world"),
						(2, "hello"),
						(3, "world")
					];
		List<(int Id, string Text)> result = [.. TextFilter.Rank(items, item => item.Text, "helo")];
		CollectionAssert.AreEqual(new List<(int, string)> { (2, "hello"), (1, "hello world"), (3, "world") }, result);
	}

	[TestMethod]
	public void RankWithKeySelectorEmptyItemsReturnsEmpty()
	{
		List<(int Id, string Text)> items = [];
		List<(int Id, string Text)> result = [.. TextFilter.Rank(items, item => item.Text, "helo")];
		Assert.IsEmpty(result);
	}

	[TestMethod]
	public void RankWithKeySelectorNullItemsThrowsArgumentNullException()
	{
		Assert.ThrowsExactly<ArgumentNullException>(() => TextFilter.Rank<(int, string)>(null!, item => item.Item2, "helo").ToList());
	}

	[TestMethod]
	public void RankWithKeySelectorNullKeySelectorThrowsArgumentNullException()
	{
		List<(int Id, string Text)> items =
		[
						(1, "hello world"),
						(2, "hello"),
						(3, "world")
					];
		Assert.ThrowsExactly<ArgumentNullException>(() => TextFilter.Rank(items, null!, "helo").ToList());
	}

	[TestMethod]
	public void RankWithKeySelectorNullFilterThrowsArgumentNullException()
	{
		List<(int Id, string Text)> items =
		[
						(1, "hello world"),
						(2, "hello"),
						(3, "world")
					];
		Assert.ThrowsExactly<ArgumentNullException>(() => TextFilter.Rank(items, item => item.Text, null!).ToList());
	}

	[TestMethod]
	public void FilterGlobByWordAnyReturnsCorrectResults()
	{
		List<string> strings = ["hello world", "hello", "world"];
		List<string> result = [.. TextFilter.Filter(strings, "hello*", TextFilterType.Glob, TextFilterMatchOptions.ByWordAny)];
		CollectionAssert.AreEqual(new List<string> { "hello world", "hello" }, result);
	}

	[TestMethod]
	public void FilterRegexByWordAnyReturnsCorrectResults()
	{
		List<string> strings = ["hello world", "hello", "world"];
		List<string> result = [.. TextFilter.Filter(strings, "^hello", TextFilterType.Regex, TextFilterMatchOptions.ByWordAny)];
		CollectionAssert.AreEqual(new List<string> { "hello world", "hello" }, result);
	}

	[TestMethod]
	public void FilterFuzzyByWordAnyReturnsCorrectResults()
	{
		List<string> strings = ["hello world", "hello", "world"];
		List<string> result = [.. TextFilter.Filter(strings, "helo", TextFilterType.Fuzzy, TextFilterMatchOptions.ByWordAny)];
		CollectionAssert.AreEqual(new List<string> { "hello", "hello world" }, result);
	}

	[TestMethod]
	public void IsMatchGlobByWordAnyReturnsTrue()
	{
		bool result = TextFilter.IsMatch("hello world", "hello*", TextFilterType.Glob, TextFilterMatchOptions.ByWordAny);
		Assert.IsTrue(result, "Glob pattern 'hello*' should match 'hello world'.");
	}

	[TestMethod]
	public void IsMatchRegexByWordAnyReturnsTrue()
	{
		bool result = TextFilter.IsMatch("hello world", "^hello", TextFilterType.Regex, TextFilterMatchOptions.ByWordAny);
		Assert.IsTrue(result, "Regex pattern '^hello' should match 'hello world'.");
	}

	[TestMethod]
	public void IsMatchFuzzyByWordAnyReturnsTrue()
	{
		bool result = TextFilter.IsMatch("hello world", "helo", TextFilterType.Fuzzy, TextFilterMatchOptions.ByWordAny);
		Assert.IsTrue(result, "Fuzzy pattern 'helo' should match 'hello world'.");
	}

	[TestMethod]
	public void DoesMatchGlobByWordAnyReturnsTrue()
	{
		bool result = TextFilter.DoesMatchGlob("hello world", "hello*", TextFilterMatchOptions.ByWordAny);
		Assert.IsTrue(result, "Glob pattern 'hello*' should match 'hello world' by word.");
	}

	[TestMethod]
	public void DoesMatchRegexByWordAnyReturnsTrue()
	{
		bool result = TextFilter.DoesMatchRegex("hello world", "^hello", TextFilterMatchOptions.ByWordAny);
		Assert.IsTrue(result, "Regex pattern '^hello' should match 'hello world' by word.");
	}

	[TestMethod]
	public void AnyTokenMatchesGlobFilterReturnsTrue()
	{
		HashSet<string> textTokens = ["hello", "world"];
		bool result = TextFilter.AnyTokenMatchesGlobFilter("hello*", textTokens);
		Assert.IsTrue(result, "At least one token should match glob filter 'hello*'.");
	}

	[TestMethod]
	public void AllTokensMatchGlobFilterReturnsFalse()
	{
		HashSet<string> textTokens = ["hello", "world"];
		bool result = TextFilter.AllTokensMatchGlobFilter("hello*", textTokens);
		Assert.IsFalse(result, "Not all tokens match glob filter 'hello*' so should return false.");
	}

	[TestMethod]
	public void ExtractTextTokensByWholeStringReturnsCorrectTokens()
	{
		HashSet<string> result = TextFilter.ExtractTextTokens("hello world", TextFilterMatchOptions.ByWholeString);
		CollectionAssert.AreEqual(new List<string> { "hello world" }, result.ToList());
	}

	[TestMethod]
	public void ExtractTextTokensByWordAllReturnsCorrectTokens()
	{
		HashSet<string> result = TextFilter.ExtractTextTokens("hello world", TextFilterMatchOptions.ByWordAll);
		CollectionAssert.AreEqual(new List<string> { "hello", "world" }, result.ToList());
	}

	[TestMethod]
	public void ExtractTextTokensByWordAnyReturnsCorrectTokens()
	{
		HashSet<string> result = TextFilter.ExtractTextTokens("hello world", TextFilterMatchOptions.ByWordAny);
		CollectionAssert.AreEqual(new List<string> { "hello", "world" }, result.ToList());
	}

	[TestMethod]
	public void ExtractGlobFilterTokensReturnsCorrectTokens()
	{
		Dictionary<TextFilterTokenType, HashSet<string>> result = TextFilter.ExtractGlobFilterTokens("hello* +required -excluded");
		CollectionAssert.AreEqual(new List<string> { "hello*" }, result[TextFilterTokenType.Optional].ToList());
		CollectionAssert.AreEqual(new List<string> { "required" }, result[TextFilterTokenType.Required].ToList());
		CollectionAssert.AreEqual(new List<string> { "excluded" }, result[TextFilterTokenType.Excluded].ToList());
	}

	[TestMethod]
	public void DoesMatchGlobWithExcludedTokenReturnsFalse()
	{
		bool result = TextFilter.DoesMatchGlob("hello world", "hello* -world", TextFilterMatchOptions.ByWordAny);
		Assert.IsFalse(result, "Text containing excluded token 'world' should return false.");
	}

	[TestMethod]
	public void DoesMatchGlobWithRequiredTokenReturnsTrue()
	{
		bool result = TextFilter.DoesMatchGlob("hello world", "hello* +world", TextFilterMatchOptions.ByWordAny);
		Assert.IsTrue(result, "Text containing required token 'world' should return true.");
	}

	[TestMethod]
	public void DoesMatchGlobWithOptionalTokenReturnsTrue()
	{
		bool result = TextFilter.DoesMatchGlob("hello world", "hello* world", TextFilterMatchOptions.ByWordAny);
		Assert.IsTrue(result, "Text matching optional tokens should return true.");
	}

	[TestMethod]
	public void DoesMatchRegexWithMultipleTokensReturnsTrue()
	{
		bool result = TextFilter.DoesMatchRegex("hello world", "^hello|world$", TextFilterMatchOptions.ByWordAny);
		Assert.IsTrue(result, "Regex with multiple alternatives should match.");
	}

	[TestMethod]
	public void DoesMatchRegexWithNoMatchReturnsFalse()
	{
		bool result = TextFilter.DoesMatchRegex("hello world", "^test", TextFilterMatchOptions.ByWordAny);
		Assert.IsFalse(result, "Non-matching regex pattern should return false.");
	}

	[TestMethod]
	public void FilterEmptyStringsReturnsEmpty()
	{
		List<string> strings = [];
		List<string> result = [.. TextFilter.Filter(strings, "hello*", TextFilterType.Glob, TextFilterMatchOptions.ByWordAny)];
		Assert.IsEmpty(result);
	}

	[TestMethod]
	public void FilterNullStringsThrowsArgumentNullException()
	{
		Assert.ThrowsExactly<ArgumentNullException>(() => TextFilter.Filter(null!, "hello*", TextFilterType.Glob, TextFilterMatchOptions.ByWordAny).ToList());
	}

	[TestMethod]
	public void FilterEmptyFilterReturnsAllStrings()
	{
		List<string> strings = ["hello world", "hello", "world"];
		List<string> result = [.. TextFilter.Filter(strings, "", TextFilterType.Glob, TextFilterMatchOptions.ByWordAny)];
		CollectionAssert.AreEqual(strings, result);
	}

	[TestMethod]
	public void FilterNullFilterThrowsArgumentNullException()
	{
		List<string> strings = ["hello world", "hello", "world"];
		Assert.ThrowsExactly<ArgumentNullException>(() => TextFilter.Filter(strings, null!, TextFilterType.Glob, TextFilterMatchOptions.ByWordAny).ToList());
	}

	[TestMethod]
	public void FilterLargeDatasetPerformance()
	{
		List<string> strings = [.. Enumerable.Range(0, 100000).Select(i => "string" + i)];
		List<string> result = [.. TextFilter.Filter(strings, "string*", TextFilterType.Glob, TextFilterMatchOptions.ByWordAny)];
		Assert.HasCount(100000, result);
	}

	[TestMethod]
	public void FilterConcurrentAccess()
	{
		List<string> strings = ["hello world", "hello", "world"];
		List<Task> tasks = [];

		for (int i = 0; i < 100; i++)
		{
			tasks.Add(Task.Run(() =>
			{
				List<string> result = [.. TextFilter.Filter(strings, "hello*", TextFilterType.Glob, TextFilterMatchOptions.ByWordAny)];
				CollectionAssert.AreEqual(new List<string> { "hello world", "hello" }, result);
			}));
		}

		Task.WaitAll([.. tasks]);
	}

	[TestMethod]
	public void IsMatchNullTextThrowsArgumentNullException()
	{
		Assert.ThrowsExactly<ArgumentNullException>(() => TextFilter.IsMatch(null!, "hello*", TextFilterType.Glob, TextFilterMatchOptions.ByWordAny));
	}

	[TestMethod]
	public void IsMatchNullFilterThrowsArgumentNullException()
	{
		Assert.ThrowsExactly<ArgumentNullException>(() => TextFilter.IsMatch("hello world", null!, TextFilterType.Glob, TextFilterMatchOptions.ByWordAny));
	}

	[TestMethod]
	public void AnyTokenMatchesGlobFilterNullFilterTokenThrowsArgumentNullException()
	{
		HashSet<string> textTokens = ["hello", "world"];
		Assert.ThrowsExactly<ArgumentNullException>(() => TextFilter.AnyTokenMatchesGlobFilter(null!, textTokens));
	}

	[TestMethod]
	public void AnyTokenMatchesGlobFilterNullTextTokensThrowsArgumentNullException()
	{
		Assert.ThrowsExactly<ArgumentNullException>(() => TextFilter.AnyTokenMatchesGlobFilter("hello*", null!));
	}

	[TestMethod]
	public void AllTokensMatchGlobFilterNullFilterTokenThrowsArgumentNullException()
	{
		HashSet<string> textTokens = ["hello", "world"];
		Assert.ThrowsExactly<ArgumentNullException>(() => TextFilter.AllTokensMatchGlobFilter(null!, textTokens));
	}

	[TestMethod]
	public void AllTokensMatchGlobFilterNullTextTokensThrowsArgumentNullException()
	{
		Assert.ThrowsExactly<ArgumentNullException>(() => TextFilter.AllTokensMatchGlobFilter("hello*", null!));
	}

	[TestMethod]
	public void DoesMatchGlobNullTextThrowsArgumentNullException()
	{
		Assert.ThrowsExactly<ArgumentNullException>(() => TextFilter.DoesMatchGlob(null!, "hello*", TextFilterMatchOptions.ByWordAny));
	}

	[TestMethod]
	public void DoesMatchGlobNullFilterThrowsArgumentNullException()
	{
		Assert.ThrowsExactly<ArgumentNullException>(() => TextFilter.DoesMatchGlob("hello world", null!, TextFilterMatchOptions.ByWordAny));
	}

	[TestMethod]
	public void DoesMatchRegexNullTextThrowsArgumentNullException()
	{
		Assert.ThrowsExactly<ArgumentNullException>(() => TextFilter.DoesMatchRegex(null!, "^hello", TextFilterMatchOptions.ByWordAny));
	}

	[TestMethod]
	public void DoesMatchRegexNullFilterThrowsArgumentNullException()
	{
		Assert.ThrowsExactly<ArgumentNullException>(() => TextFilter.DoesMatchRegex("hello world", null!, TextFilterMatchOptions.ByWordAny));
	}

	[TestMethod]
	public void RankFuzzyReturnsCorrectRanking()
	{
		List<string> strings = ["hello world", "hello", "world"];
		List<string> result = [.. TextFilter.Rank(strings, "helo")];
		CollectionAssert.AreEqual(new List<string> { "hello", "hello world", "world" }, result);
	}

	[TestMethod]
	[DataRow("hello", "hell", "say hello to everyone in the room")]
	[DataRow("abc", "ab", "axxxxxxbxxxxxxc")]
	[DataRow("readme", "read", "docs/ReleaseNotes/readme.md")]
	[DataRow("config", "conf", "src/app/settings/config.json")]
	public void RankPutsARealMatchAboveAHigherScoringNearMiss(string filter, string nearMiss, string match)
	{
		List<string> result = [.. TextFilter.Rank([nearMiss, match], filter)];
		CollectionAssert.AreEqual(new List<string> { match, nearMiss }, result);
	}

	[TestMethod]
	public void RankWithKeySelectorPutsARealMatchAboveAHigherScoringNearMiss()
	{
		List<(int Id, string Text)> items = [(1, "hell"), (2, "say hello to everyone in the room")];
		List<(int Id, string Text)> result = [.. TextFilter.Rank(items, item => item.Text, "hello")];
		CollectionAssert.AreEqual(new List<(int, string)> { (2, "say hello to everyone in the room"), (1, "hell") }, result);
	}

	[TestMethod]
	public void RankEmptyStringsReturnsEmpty()
	{
		List<string> strings = [];
		List<string> result = [.. TextFilter.Rank(strings, "helo")];
		Assert.IsEmpty(result);
	}

	[TestMethod]
	public void RankNullStringsThrowsArgumentNullException()
	{
		Assert.ThrowsExactly<ArgumentNullException>(() => TextFilter.Rank(null!, "helo").ToList());
	}

	[TestMethod]
	public void RankNullFilterThrowsArgumentNullException()
	{
		List<string> strings = ["hello world", "hello", "world"];
		Assert.ThrowsExactly<ArgumentNullException>(() => TextFilter.Rank(strings, null!).ToList());
	}
	[TestMethod]
	public void FilterWithKeySelectorReturnsCorrectResults()
	{
		List<(int Id, string Text)> items =
		[
									(1, "hello world"),
									(2, "hello"),
									(3, "world")
								];
		List<(int Id, string Text)> result = [.. TextFilter.Filter(items, item => item.Text, "hello*", TextFilterType.Glob, TextFilterMatchOptions.ByWordAny)];
		CollectionAssert.AreEqual(new List<(int, string)> { (1, "hello world"), (2, "hello") }, result);
	}

	[TestMethod]
	public void FilterWithKeySelectorEmptyItemsReturnsEmpty()
	{
		List<(int Id, string Text)> items = [];
		List<(int Id, string Text)> result = [.. TextFilter.Filter(items, item => item.Text, "hello*", TextFilterType.Glob, TextFilterMatchOptions.ByWordAny)];
		Assert.IsEmpty(result);
	}

	[TestMethod]
	public void FilterWithKeySelectorNullItemsThrowsArgumentNullException()
	{
		Assert.ThrowsExactly<ArgumentNullException>(() => TextFilter.Filter<(int, string)>(null!, item => item.Item2, "hello*", TextFilterType.Glob, TextFilterMatchOptions.ByWordAny).ToList());
	}

	[TestMethod]
	public void FilterWithKeySelectorNullKeySelectorThrowsArgumentNullException()
	{
		List<(int Id, string Text)> items =
		[
									(1, "hello world"),
									(2, "hello"),
									(3, "world")
								];
		Assert.ThrowsExactly<ArgumentNullException>(() => TextFilter.Filter(items, null!, "hello*", TextFilterType.Glob, TextFilterMatchOptions.ByWordAny).ToList());
	}

	[TestMethod]
	public void FilterWithKeySelectorNullFilterThrowsArgumentNullException()
	{
		List<(int Id, string Text)> items =
		[
									(1, "hello world"),
									(2, "hello"),
									(3, "world")
								];
		Assert.ThrowsExactly<ArgumentNullException>(() => TextFilter.Filter(items, item => item.Text, null!).ToList());
	}
	[TestMethod]
	public void GetHintReturnsCorrectHintForGlob()
	{
		string result = TextFilter.GetHint(TextFilterType.Glob);
		Assert.AreEqual("glob pattern, 'optional1* opti?nal2 +required -excluded' etc, text must contain one of the optional tokens, all of the required tokens, and none of the excluded tokens; a token starting with + is required, and one starting with -, ! or ^ is excluded; put \\ before a leading +, -, ! or ^ to match it literally, as in \\+page.svelte", result);
	}

	[TestMethod]
	public void GetHintReturnsCorrectHintForRegex()
	{
		string result = TextFilter.GetHint(TextFilterType.Regex);
		Assert.AreEqual("regex pattern, text must match the regex pattern", result);
	}

	[TestMethod]
	public void GetHintReturnsCorrectHintForFuzzy()
	{
		string result = TextFilter.GetHint(TextFilterType.Fuzzy);
		Assert.AreEqual("fuzzy pattern, text is ranked by how well it matches the pattern", result);
	}

	[TestMethod]
	public void GetHintThrowsNotImplementedExceptionForUnknownFilterType()
	{
		Assert.ThrowsExactly<NotImplementedException>(() => TextFilter.GetHint((TextFilterType)999));
	}

	[TestMethod]
	public void DoesMatchRegexValidPatternReturnsTrue()
	{
		bool result = TextFilter.DoesMatchRegex("hello world", "^hello", TextFilterMatchOptions.ByWordAny);
		Assert.IsTrue(result, "Valid regex pattern '^hello' should match 'hello world'.");
	}

	[TestMethod]
	public void DoesMatchRegexInvalidPatternReturnsTrue()
	{
		bool result = TextFilter.DoesMatchRegex("hello world", "[", TextFilterMatchOptions.ByWordAny);
		Assert.IsTrue(result, "Invalid regex pattern should return true as a fallback.");
	}

	[TestMethod]
	public void DoesMatchRegexByWholeStringReturnsTrue()
	{
		bool result = TextFilter.DoesMatchRegex("hello world", "^hello world$", TextFilterMatchOptions.ByWholeString);
		Assert.IsTrue(result, "Regex matching whole string should return true.");
	}

	[TestMethod]
	public void DoesMatchRegexByWordAnyReturnsFalse()
	{
		bool result = TextFilter.DoesMatchRegex("hello world", "^test", TextFilterMatchOptions.ByWordAny);
		Assert.IsFalse(result, "Non-matching regex should return false for ByWordAny.");
	}

	[TestMethod]
	[DataRow("hello world", "hello world")]
	[DataRow("hello world", @"o\sw")]
	[DataRow("hello world", "o w")]
	[DataRow("New York City", "New York")]
	[DataRow("12 items left", @"\d+\s+items")]
	public void IsMatchRegexSpanningWhitespaceMatchesUnderTheDefaults(string text, string pattern) =>
		Assert.IsTrue(TextFilter.IsMatch(text, pattern, TextFilterType.Regex));

	[TestMethod]
	public void IsMatchRegexByWordAnyStillMatchesAWordAnchoredPattern()
	{
		Assert.IsTrue(TextFilter.IsMatch("hello world", "^world", TextFilterType.Regex, TextFilterMatchOptions.ByWordAny));
		Assert.IsTrue(TextFilter.IsMatch("hello world", "hello$", TextFilterType.Regex, TextFilterMatchOptions.ByWordAny));
		Assert.IsFalse(TextFilter.IsMatch("hello world", "hello  world", TextFilterType.Regex, TextFilterMatchOptions.ByWordAny));
	}

	[TestMethod]
	public void FilterRegexSpanningWhitespaceKeepsMatchingItemsUnderTheDefaults()
	{
		List<string> strings = ["New York City", "York", "Newark"];
		List<string> result = [.. TextFilter.Filter(strings, "New York", TextFilterType.Regex)];
		CollectionAssert.AreEqual(new List<string> { "New York City" }, result);
	}

	[TestMethod]
	public void DoesMatchRegexByWordAllStillRequiresEveryWordToMatchOnItsOwn()
	{
		// Documented: a whitespace-spanning pattern needs ByWholeString when every word must match.
		Assert.IsFalse(TextFilter.DoesMatchRegex("hello world", "hello world", TextFilterMatchOptions.ByWordAll));
		Assert.IsTrue(TextFilter.DoesMatchRegex("hello world", "hello world", TextFilterMatchOptions.ByWholeString));
	}

	[TestMethod]
	public void DoesMatchRegexByWordAllReturnsFalse()
	{
		bool result = TextFilter.DoesMatchRegex("hello world", "^test", TextFilterMatchOptions.ByWordAll);
		Assert.IsFalse(result, "Non-matching regex should return false for ByWordAll.");
	}

	[TestMethod]
	public void DoesMatchRegexByWholeStringReturnsFalse()
	{
		bool result = TextFilter.DoesMatchRegex("hello world", "^test$", TextFilterMatchOptions.ByWholeString);
		Assert.IsFalse(result, "Non-matching regex should return false for ByWholeString.");
	}

	[TestMethod]
	public void DoesMatchGlobWithEmptyFilterReturnsTrue()
	{
		bool result = TextFilter.DoesMatchGlob("hello world", "", TextFilterMatchOptions.ByWordAny);
		Assert.IsTrue(result, "Empty filter should match any text.");
	}

	[TestMethod]
	public void DoesMatchGlobWithAllRequiredTokensReturnsTrue()
	{
		bool result = TextFilter.DoesMatchGlob("hello world", "hello* +hello +world", TextFilterMatchOptions.ByWordAny);
		Assert.IsTrue(result, "Text containing all required tokens should return true.");
	}

	[TestMethod]
	public void DoesMatchGlobWithMissingRequiredTokenReturnsFalse()
	{
		bool result = TextFilter.DoesMatchGlob("hello world", "hello* +missing", TextFilterMatchOptions.ByWordAny);
		Assert.IsFalse(result, "Text missing a required token should return false.");
	}

	[TestMethod]
	public void DoesMatchGlobWithExcludedAndRequiredTokensReturnsFalse()
	{
		bool result = TextFilter.DoesMatchGlob("hello world", "hello* +world -hello", TextFilterMatchOptions.ByWordAny);
		Assert.IsFalse(result, "Text containing excluded token should return false even with required token present.");
	}

	[TestMethod]
	public void DoesMatchGlobWithExcludedAndRequiredTokensReturnsTrue()
	{
		bool result = TextFilter.DoesMatchGlob("hello world", "hello* +world -missing", TextFilterMatchOptions.ByWordAny);
		Assert.IsTrue(result, "Text with required token and not containing excluded token should return true.");
	}

	[TestMethod]
	public void DoesMatchGlobWithByWholeStringOptionReturnsFalse()
	{
		bool result = TextFilter.DoesMatchGlob("hello world", "hello", TextFilterMatchOptions.ByWholeString);
		Assert.IsFalse(result, "Partial match with ByWholeString option should return false.");
	}

	[TestMethod]
	public void DoesMatchGlobWithByWordAllOptionReturnsTrue()
	{
		bool result = TextFilter.DoesMatchGlob("hello world", "hello* world*", TextFilterMatchOptions.ByWordAll);
		Assert.IsTrue(result, "All words matching with ByWordAll option should return true.");
	}

	[TestMethod]
	public void DoesMatchGlobWithByWordAllOptionReturnsFalse()
	{
		bool result = TextFilter.DoesMatchGlob("hello world", "hello* missing*", TextFilterMatchOptions.ByWordAll);
		Assert.IsFalse(result, "Not all words matching with ByWordAll option should return false.");
	}

	[TestMethod]
	public void DoesMatchGlobWithRequiredTokenByWordAllReturnsTrue()
	{
		bool result = TextFilter.DoesMatchGlob("hello world", "hello* +world", TextFilterMatchOptions.ByWordAll);
		Assert.IsTrue(result, "A required token present among the text's words should return true under ByWordAll.");
	}

	[TestMethod]
	public void DoesMatchGlobWithAllRequiredTokensByWordAllReturnsTrue()
	{
		bool result = TextFilter.DoesMatchGlob("hello world", "+hello +world", TextFilterMatchOptions.ByWordAll);
		Assert.IsTrue(result, "Every required token being present should return true under ByWordAll.");
	}

	[TestMethod]
	public void DoesMatchGlobWithMissingRequiredTokenByWordAllReturnsFalse()
	{
		bool result = TextFilter.DoesMatchGlob("hello world", "hello* +missing", TextFilterMatchOptions.ByWordAll);
		Assert.IsFalse(result, "A required token absent from the text should still return false under ByWordAll.");
	}

	[TestMethod]
	public void DoesMatchGlobHandlesPartialFilter()
	{
		bool result = TextFilter.DoesMatchGlob("hello world", "-", TextFilterMatchOptions.ByWordAll);
		Assert.IsTrue(result, "Partial filter with only '-' should return true.");
	}

	// ---- Case sensitivity (issue #97) ----

	[TestMethod]
	public void GlobIsCaseSensitiveByDefault()
	{
		bool result = TextFilter.IsMatch("IMG_1234.JPG", "*.jpg", TextFilterType.Glob, TextFilterMatchOptions.ByWholeString);
		Assert.IsFalse(result, "Glob matching should remain case sensitive when no sensitivity is requested.");
	}

	[TestMethod]
	public void GlobMatchesAcrossCaseWhenCaseInsensitiveIsRequested()
	{
		bool result = TextFilter.IsMatch("IMG_1234.JPG", "*.jpg", TextFilterType.Glob, TextFilterMatchOptions.ByWholeString, TextFilterCaseSensitivity.CaseInsensitive);
		Assert.IsTrue(result, "'*.jpg' should match 'IMG_1234.JPG' when case insensitive matching is requested.");
	}

	[TestMethod]
	public void GlobCaseInsensitivityAppliesToTheFilterAsWellAsTheText()
	{
		bool result = TextFilter.IsMatch("photo.png", "*.PNG", TextFilterType.Glob, TextFilterMatchOptions.ByWholeString, TextFilterCaseSensitivity.CaseInsensitive);
		Assert.IsTrue(result, "An uppercase filter should match lowercase text when case insensitive matching is requested.");
	}

	[TestMethod]
	public void GlobCaseInsensitivityDoesNotMatchUnrelatedText()
	{
		bool result = TextFilter.IsMatch("IMG_1234.PNG", "*.jpg", TextFilterType.Glob, TextFilterMatchOptions.ByWholeString, TextFilterCaseSensitivity.CaseInsensitive);
		Assert.IsFalse(result, "Case insensitivity should fold case only, not widen the match to a different extension.");
	}

	[TestMethod]
	public void RegexIsCaseSensitiveByDefault()
	{
		bool result = TextFilter.IsMatch("IMG_1234.JPG", @".*\.jpg", TextFilterType.Regex, TextFilterMatchOptions.ByWholeString);
		Assert.IsFalse(result, "Regex matching should remain case sensitive when no sensitivity is requested.");
	}

	[TestMethod]
	public void RegexMatchesAcrossCaseWhenCaseInsensitiveIsRequested()
	{
		bool result = TextFilter.IsMatch("IMG_1234.JPG", @".*\.jpg", TextFilterType.Regex, TextFilterMatchOptions.ByWholeString, TextFilterCaseSensitivity.CaseInsensitive);
		Assert.IsTrue(result, "The sensitivity setting should reach the regex path, not only the glob path.");
	}

	[TestMethod]
	public void TheTwoSensitivitiesDoNotCollideInTheGlobCache()
	{
		// Both caches are keyed by pattern text. Without the sensitivity in the key, whichever of
		// these ran first would decide the answer for the other, in whichever order they ran.
		Assert.IsFalse(TextFilter.IsMatch("A.TXT", "*.txt", TextFilterType.Glob, TextFilterMatchOptions.ByWholeString, TextFilterCaseSensitivity.CaseSensitive));
		Assert.IsTrue(TextFilter.IsMatch("A.TXT", "*.txt", TextFilterType.Glob, TextFilterMatchOptions.ByWholeString, TextFilterCaseSensitivity.CaseInsensitive));

		// Same check with the insensitive variant cached first, on a pattern used nowhere else, so
		// the isolation holds in both orders rather than only the one the pair above happens to take.
		Assert.IsTrue(TextFilter.IsMatch("B.MD", "*.md", TextFilterType.Glob, TextFilterMatchOptions.ByWholeString, TextFilterCaseSensitivity.CaseInsensitive));
		Assert.IsFalse(TextFilter.IsMatch("B.MD", "*.md", TextFilterType.Glob, TextFilterMatchOptions.ByWholeString, TextFilterCaseSensitivity.CaseSensitive));
	}

	[TestMethod]
	public void GlobByWholeStringNeedsOnlyOneOptionalTokenToMatch()
	{
		// The glob hint promises "one of the optional tokens". ByWholeString used to require all of
		// them, so a filter of alternatives such as extension globs matched nothing at all.
		Assert.IsTrue(TextFilter.IsMatch("photo.jpg", "*.jpg *.png", TextFilterType.Glob, TextFilterMatchOptions.ByWholeString));
		Assert.IsFalse(TextFilter.IsMatch("notes.txt", "*.jpg *.png", TextFilterType.Glob, TextFilterMatchOptions.ByWholeString));
		CollectionAssert.AreEqual(
			new List<string> { "a.jpg", "b.png" },
			TextFilter.Filter(["a.jpg", "b.png", "c.txt"], "*.jpg *.png", TextFilterType.Glob, TextFilterMatchOptions.ByWholeString).ToList());
	}

	[TestMethod]
	public void GlobByWordAllStillNeedsEveryOptionalTokenToMatch()
	{
		Assert.IsTrue(TextFilter.IsMatch("red apple", "red* app*", TextFilterType.Glob, TextFilterMatchOptions.ByWordAll));
		Assert.IsFalse(TextFilter.IsMatch("red apple", "red* pear*", TextFilterType.Glob, TextFilterMatchOptions.ByWordAll));
	}

	[TestMethod]
	public void RegexCaseInsensitivityDoesNotDependOnTheCurrentCulture()
	{
		// Turkish folds "i" to "İ" and "I" to "ı", so IgnoreCase without CultureInvariant stops
		// treating "i" and "I" as the same letter. Only a pattern containing that letter shows it:
		// ".*\.jpg" matches "IMG_1234.JPG" across case under tr-TR perfectly well, which is why the
		// case-insensitivity tests above never caught this.
		CultureInfo original = CultureInfo.CurrentCulture;
		try
		{
			CultureInfo.CurrentCulture = new CultureInfo("tr-TR");

			// The premise, stated rather than assumed: under globalization-invariant mode this
			// culture request silently resolves to the invariant culture, and the assertion below
			// would then pass without ever exercising the fold it is about.
			if (CultureInfo.CurrentCulture.TextInfo.ToUpper("i") == "I")
			{
				Assert.Inconclusive("This runtime does not apply Turkish case mapping, so the regression cannot be provoked here.");
			}

			Assert.IsTrue(
				TextFilter.IsMatch("IMG_5678.JPG", "img", TextFilterType.Regex, TextFilterMatchOptions.ByWholeString, TextFilterCaseSensitivity.CaseInsensitive),
				"A case-insensitive filter should fold i and I whatever locale the calling thread runs under.");
		}
		finally
		{
			CultureInfo.CurrentCulture = original;
		}
	}

	[TestMethod]
	public void ARegexCompiledUnderOneCultureAnswersTheSameUnderAnother()
	{
		// The cache is keyed by pattern and sensitivity, not by culture, so a culture-dependent fold
		// is not merely wrong under tr-TR -- it leaks. Whichever culture compiled the pattern first
		// decides the answer for every later caller on every thread. A pattern used nowhere else, so
		// this owns its cache entry and the ordering below is the one that actually runs.
		CultureInfo original = CultureInfo.CurrentCulture;
		try
		{
			CultureInfo.CurrentCulture = new CultureInfo("tr-TR");
			bool underTurkish = TextFilter.IsMatch("MINI.TXT", "mini", TextFilterType.Regex, TextFilterMatchOptions.ByWholeString, TextFilterCaseSensitivity.CaseInsensitive);

			CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
			bool underInvariant = TextFilter.IsMatch("MINI.TXT", "mini", TextFilterType.Regex, TextFilterMatchOptions.ByWholeString, TextFilterCaseSensitivity.CaseInsensitive);

			Assert.IsTrue(underTurkish, "The first caller's culture should not decide the answer.");
			Assert.AreEqual(underTurkish, underInvariant, "A cached pattern should answer the same for every caller.");
		}
		finally
		{
			CultureInfo.CurrentCulture = original;
		}
	}

	[TestMethod]
	public void AnInlineIgnoreCaseFoldsTheSameWhateverCultureCompiledIt()
	{
		// Under CaseSensitive the pattern can still ask for a fold itself with (?i), and that fold is
		// culture-dependent unless CultureInvariant is set. Compiled under tr-TR first, "(?i)img" would
		// then miss "IMG_1234.JPG" for every later caller, because the cache keeps the first compile.
		CultureInfo original = CultureInfo.CurrentCulture;
		try
		{
			CultureInfo.CurrentCulture = new CultureInfo("tr-TR");
			if (CultureInfo.CurrentCulture.TextInfo.ToUpper("i") == "I")
			{
				Assert.Inconclusive("This runtime does not apply Turkish case mapping, so the regression cannot be provoked here.");
			}

			bool underTurkish = TextFilter.IsMatch("IMG_1234.JPG", "(?i)img", TextFilterType.Regex, TextFilterMatchOptions.ByWholeString);

			CultureInfo.CurrentCulture = new CultureInfo("en-US");
			bool underEnglish = TextFilter.IsMatch("IMG_1234.JPG", "(?i)img", TextFilterType.Regex, TextFilterMatchOptions.ByWholeString);

			Assert.IsTrue(underTurkish, "An inline (?i) should fold i and I whatever locale compiled the pattern.");
			Assert.IsTrue(underEnglish, "The first caller's culture should not decide the answer for later callers.");
		}
		finally
		{
			CultureInfo.CurrentCulture = original;
		}
	}

	[TestMethod]
	public void TheTwoSensitivitiesDoNotCollideInTheRegexCache()
	{
		Assert.IsFalse(TextFilter.IsMatch("C.TXT", @".*\.txt", TextFilterType.Regex, TextFilterMatchOptions.ByWholeString, TextFilterCaseSensitivity.CaseSensitive));
		Assert.IsTrue(TextFilter.IsMatch("C.TXT", @".*\.txt", TextFilterType.Regex, TextFilterMatchOptions.ByWholeString, TextFilterCaseSensitivity.CaseInsensitive));
	}

	[TestMethod]
	public void CaseInsensitivityReachesRequiredAndExcludedTokens()
	{
		// Required and excluded tokens go through their own call sites, so they need their own guard:
		// threading the sensitivity into the optional branch alone would leave these two behind.
		Assert.IsTrue(TextFilter.IsMatch("READ ME", "+read", TextFilterType.Glob, TextFilterMatchOptions.ByWordAny, TextFilterCaseSensitivity.CaseInsensitive),
			"A required token should honour case insensitivity.");
		Assert.IsFalse(TextFilter.IsMatch("READ ME", "-read", TextFilterType.Glob, TextFilterMatchOptions.ByWordAny, TextFilterCaseSensitivity.CaseInsensitive),
			"An excluded token should honour case insensitivity.");
	}

	[TestMethod]
	public void FilterHonoursCaseInsensitivity()
	{
		List<string> strings = ["IMG_1.JPG", "IMG_2.PNG", "notes.txt"];
		List<string> result = [.. TextFilter.Filter(strings, "*.jpg", TextFilterType.Glob, TextFilterMatchOptions.ByWholeString, TextFilterCaseSensitivity.CaseInsensitive)];
		Assert.AreSequenceEqual<string>(["IMG_1.JPG"], result, "Filter should pass the sensitivity through to IsMatch.");
	}

	[TestMethod]
	public void FuzzyMatchingIsAlwaysCaseInsensitive()
	{
		// Pins the claim made in TextFilterCaseSensitivity's own docs. The setting is deliberately
		// ignored here, so both values must agree - and both must agree with today's behaviour.
		Assert.IsTrue(TextFilter.IsMatch("HELLO", "hello", TextFilterType.Fuzzy, TextFilterMatchOptions.ByWholeString, TextFilterCaseSensitivity.CaseSensitive));
		Assert.IsTrue(TextFilter.IsMatch("HELLO", "hello", TextFilterType.Fuzzy, TextFilterMatchOptions.ByWholeString, TextFilterCaseSensitivity.CaseInsensitive));
	}

	[TestMethod]
	public void ACatastrophicallyBacktrackingPatternTimesOutInsteadOfHanging()
	{
		// Filter patterns are caller-supplied, so this is the ReDoS shape: (a+)+$ against a run of
		// 'a' terminated by a non-matching character backtracks exponentially. Without a timeout on
		// the Regex this call does not return; with one it must come back quickly and report false.
		string pattern = "(a+)+$";
		string text = new string('a', 40) + "X";

		System.Diagnostics.Stopwatch stopwatch = System.Diagnostics.Stopwatch.StartNew();
		bool result = TextFilter.IsMatch(text, pattern, TextFilterType.Regex, TextFilterMatchOptions.ByWholeString);
		stopwatch.Stop();

		Assert.IsFalse(result, "A pattern that cannot be evaluated in time should report no match, not throw.");
		Assert.IsLessThan(15_000, stopwatch.ElapsedMilliseconds, "The match should be bounded by the regex timeout rather than running unbounded.");
	}

	[TestMethod]
	public void FilteringManyItemsWithATimedOutPatternPaysTheTimeoutOnce()
	{
		// The timeout bounds one IsMatch call. Unless the timed-out pattern is remembered, every item
		// runs it again and the whole Filter takes one timeout per item: ten seconds here. Each test
		// uses its own pathological pattern, because the regex cache is shared across tests.
		string pattern = "(c+)+$";
		List<string> items = [.. Enumerable.Range(0, 10).Select(i => new string('c', 40) + "X" + i)];

		System.Diagnostics.Stopwatch stopwatch = System.Diagnostics.Stopwatch.StartNew();
		List<string> results = [.. TextFilter.Filter(items, pattern, TextFilterType.Regex, TextFilterMatchOptions.ByWholeString)];
		stopwatch.Stop();

		Assert.IsEmpty(results, "A pattern that cannot be evaluated in time should match nothing.");
		Assert.IsLessThan(4_000, stopwatch.ElapsedMilliseconds, "Filter should pay the regex timeout about once, not once per item.");
	}

	[TestMethod]
	public void MatchingManyWordsWithATimedOutPatternPaysTheTimeoutOnce()
	{
		// Under ByWordAny the pattern is tried against the whole text and then each word in turn,
		// so eight pathological words would otherwise cost nine timeouts in one call.
		string pattern = "(d+)+$";
		string text = string.Join(" ", Enumerable.Range(0, 8).Select(i => new string('d', 40) + "X" + i));

		System.Diagnostics.Stopwatch stopwatch = System.Diagnostics.Stopwatch.StartNew();
		bool result = TextFilter.IsMatch(text, pattern, TextFilterType.Regex, TextFilterMatchOptions.ByWordAny);
		stopwatch.Stop();

		Assert.IsFalse(result, "A pattern that cannot be evaluated in time should report no match.");
		Assert.IsLessThan(4_000, stopwatch.ElapsedMilliseconds, "IsMatch should pay the regex timeout about once, not once per word.");
	}

	[TestMethod]
	public void APatternThatTimedOutAtOneCaseSensitivityStillWorksAtTheOther()
	{
		string pattern = "(f+)+$";

		Assert.IsFalse(TextFilter.IsMatch(new string('f', 40) + "X", pattern, TextFilterType.Regex, TextFilterMatchOptions.ByWholeString, TextFilterCaseSensitivity.CaseSensitive));
		Assert.IsTrue(
			TextFilter.IsMatch("FFF", pattern, TextFilterType.Regex, TextFilterMatchOptions.ByWholeString, TextFilterCaseSensitivity.CaseInsensitive),
			"Remembering the timeout is per case sensitivity, so the case-insensitive pattern should still match.");
	}

	[TestMethod]
	public void AnOrdinaryRegexIsUnaffectedByTheTimeout()
	{
		// Guards the direction the timeout could have broken: a normal pattern still matches.
		Assert.IsTrue(TextFilter.IsMatch("hello world", "^hello", TextFilterType.Regex, TextFilterMatchOptions.ByWholeString));
		Assert.IsFalse(TextFilter.IsMatch("hello world", "^goodbye", TextFilterType.Regex, TextFilterMatchOptions.ByWholeString));
	}

	[TestMethod]
	public void TheRegexCacheStaysBoundedAsDistinctPatternsArrive()
	{
		// The keystroke case from the report: every prefix a user types is a distinct key. Feeding
		// more distinct patterns than the cap must not leave more than the cap cached.
		for (int i = 0; i < (TextFilter.MaxCacheEntries * 2); i++)
		{
			TextFilter.IsMatch("hello world", $"^p{i}x", TextFilterType.Regex, TextFilterMatchOptions.ByWholeString);
		}

		Assert.IsLessThanOrEqualTo(
			TextFilter.MaxCacheEntries,
			TextFilter.RegexCacheCount,
			"The regex cache should be bounded, not grow with every pattern ever seen.");
	}

	[TestMethod]
	public void TheGlobCacheStaysBoundedAsDistinctPatternsArrive()
	{
		for (int i = 0; i < (TextFilter.MaxCacheEntries * 2); i++)
		{
			TextFilter.IsMatch("hello world", $"*q{i}z*", TextFilterType.Glob, TextFilterMatchOptions.ByWholeString);
		}

		Assert.IsLessThanOrEqualTo(
			TextFilter.MaxCacheEntries,
			TextFilter.GlobCacheCount,
			"The glob cache should be bounded, not grow with every pattern ever seen.");
	}

	[TestMethod]
	[DataRow(TextFilterCaseSensitivity.CaseSensitive)]
	[DataRow(TextFilterCaseSensitivity.CaseInsensitive)]
	public void FilterRegexesAreInterpretedNotCompiled(TextFilterCaseSensitivity caseSensitivity)
	{
		// A filter box makes a new pattern on every keystroke and matches it once, so compiling each
		// one to IL costs far more than it saves (#144).
		System.Text.RegularExpressions.Regex regex = TextFilter.CreateFilterRegex(@"Module1\d+/File\w*\.cs", caseSensitivity);

		Assert.AreEqual(
			System.Text.RegularExpressions.RegexOptions.None,
			regex.Options & System.Text.RegularExpressions.RegexOptions.Compiled,
			"A per-keystroke filter pattern should not be compiled to IL.");
		Assert.AreEqual(
			System.Text.RegularExpressions.RegexOptions.CultureInvariant,
			regex.Options & System.Text.RegularExpressions.RegexOptions.CultureInvariant,
			"Case folding must stay culture-invariant.");
		Assert.AreEqual(
			caseSensitivity is TextFilterCaseSensitivity.CaseInsensitive,
			regex.Options.HasFlag(System.Text.RegularExpressions.RegexOptions.IgnoreCase));
		Assert.AreEqual(System.TimeSpan.FromSeconds(1), regex.MatchTimeout, "The match timeout must still apply.");
	}

	[TestMethod]
	public void AnInvalidRegexFilterSharesOneInterpretedMatchAnythingInstance()
	{
		// An invalid pattern, such as "[" while it is still being typed, used to build and compile a
		// new ".*" each time. It now reuses one instance, which is interpreted and bounded by the timeout.
		System.Text.RegularExpressions.Regex first = TextFilter.CreateFilterRegex("[", TextFilterCaseSensitivity.CaseSensitive);
		System.Text.RegularExpressions.Regex second = TextFilter.CreateFilterRegex("(unclosed", TextFilterCaseSensitivity.CaseInsensitive);

		Assert.AreSame(first, second, "Every invalid pattern should fall back to the same cached instance.");
		Assert.AreEqual(System.Text.RegularExpressions.RegexOptions.None, first.Options & System.Text.RegularExpressions.RegexOptions.Compiled);
		Assert.AreEqual(System.TimeSpan.FromSeconds(1), first.MatchTimeout);
		Assert.IsTrue(first.IsMatch("anything at all"), "The fallback should still match anything.");
		Assert.IsTrue(TextFilter.DoesMatchRegex("hello world", "[", TextFilterMatchOptions.ByWordAny));
	}

	[TestMethod]
	public void ACachedPatternStillMatchesAfterTheCacheHasReset()
	{
		// Guards the over-correction: a bound that dropped correctness rather than entries. The same
		// pattern must answer identically before and after enough churn to force a reset.
		const string pattern = "^hello";
		Assert.IsTrue(TextFilter.IsMatch("hello world", pattern, TextFilterType.Regex, TextFilterMatchOptions.ByWholeString));

		for (int i = 0; i < (TextFilter.MaxCacheEntries + 1); i++)
		{
			TextFilter.IsMatch("hello world", $"^r{i}y", TextFilterType.Regex, TextFilterMatchOptions.ByWholeString);
		}

		Assert.IsTrue(
			TextFilter.IsMatch("hello world", pattern, TextFilterType.Regex, TextFilterMatchOptions.ByWholeString),
			"A pattern evicted by the bound should simply be recompiled, not answer differently.");
		Assert.IsFalse(TextFilter.IsMatch("hello world", "^goodbye", TextFilterType.Regex, TextFilterMatchOptions.ByWholeString));
	}

	[TestMethod]
	[DataRow("file[0-")]
	[DataRow("[a-")]
	[DataRow("a[b-")]
	[DataRow("[!a-")]
	[DataRow("*[0-")]
	[DataRow("-file[0-")]
	[DataRow("!file[0-")]
	[DataRow("^file[0-")]
	public void GlobWithAHalfTypedRangeDoesNotThrow(string pattern)
	{
		// DotNet.Glob's tokeniser throws IndexOutOfRangeException on a range left open after the dash,
		// which every type-ahead filter passes through while the user types "file[0-9].txt". An
		// unparseable token is ignored: plain and required tokens match anything, excluded ones exclude nothing.
		foreach (TextFilterCaseSensitivity caseSensitivity in new[] { TextFilterCaseSensitivity.CaseSensitive, TextFilterCaseSensitivity.CaseInsensitive })
		{
			Assert.IsTrue(TextFilter.IsMatch("file1.txt", pattern, TextFilterType.Glob, TextFilterMatchOptions.ByWordAny, caseSensitivity));
			CollectionAssert.AreEqual(
				new List<string> { "file1.txt" },
				TextFilter.Filter(["file1.txt"], pattern, TextFilterType.Glob, TextFilterMatchOptions.ByWordAny, caseSensitivity).ToList());
		}
	}

	[TestMethod]
	[DataRow("[A-z]", "_", true)]
	[DataRow("[A-z]", "[", true)]
	[DataRow("[A-z]", "m", true)]
	[DataRow("[Z-a]", "a", true)]
	[DataRow("[Z-a]", "_", true)]
	[DataRow("[Z-a]", "b", false)]
	[DataRow("[!A-z]", "_", false)]
	[DataRow("[!A-z]", "{", true)]
	[DataRow("[a-Z]", "z", false)]
	[DataRow("[!a-Z]", "z", true)]
	public void GlobRangeWithMixedCaseEndpointsMatchesTheSameUnderBothSensitivities(string pattern, string text, bool expected)
	{
		// Under CaseInsensitive, DotNet.Glob lowercases a range's endpoints, so "A-z" became "a-z" and
		// lost "_" and "[", "Z-a" became the empty "z-a", and the reversed "a-Z" became "a-z".
		foreach (TextFilterCaseSensitivity caseSensitivity in new[] { TextFilterCaseSensitivity.CaseSensitive, TextFilterCaseSensitivity.CaseInsensitive })
		{
			Assert.AreEqual(expected, TextFilter.IsMatch(text, pattern, TextFilterType.Glob, TextFilterMatchOptions.ByWholeString, caseSensitivity), caseSensitivity.ToString());
		}
	}

	[TestMethod]
	public void GlobRangeWithSameCaseEndpointsStillFoldsUnderCaseInsensitive()
	{
		Assert.IsTrue(TextFilter.IsMatch("M", "[a-z]", TextFilterType.Glob, TextFilterMatchOptions.ByWholeString, TextFilterCaseSensitivity.CaseInsensitive));
		Assert.IsFalse(TextFilter.IsMatch("M", "[a-z]", TextFilterType.Glob, TextFilterMatchOptions.ByWholeString, TextFilterCaseSensitivity.CaseSensitive));
		Assert.IsTrue(TextFilter.IsMatch("m", "[A-Z]", TextFilterType.Glob, TextFilterMatchOptions.ByWholeString, TextFilterCaseSensitivity.CaseInsensitive));
	}

	[TestMethod]
	public void CaseInsensitiveGlobClassMatchesEverythingCaseSensitiveDoes()
	{
		string[] patterns = ["[A-z]", "[Z-a]", "[a-Z]", "[a-z]", "[A-Z]", "[0-9]"];
		for (char c = ' '; c <= '~'; c++)
		{
			string text = c.ToString();
			foreach (string pattern in patterns.Where(p => TextFilter.IsMatch(text, p, TextFilterType.Glob, TextFilterMatchOptions.ByWholeString, TextFilterCaseSensitivity.CaseSensitive)))
			{
				Assert.IsTrue(TextFilter.IsMatch(text, pattern, TextFilterType.Glob, TextFilterMatchOptions.ByWholeString, TextFilterCaseSensitivity.CaseInsensitive), $"{pattern} on '{text}'");
			}
		}
	}

	[TestMethod]
	public void GlobClassWithATrailingDashMatchesTheDashLiterally()
	{
		// A "-" just before "]" is a literal dash, so "file[a-]" is a finished pattern matching "filea"
		// and "file-". DotNet.Glob's tokeniser threw on it, and the token was then ignored as if half
		// typed: the filter kept every item and the exclusion removed none.
		List<string> items = ["filea", "file-", "fileZ", "report"];
		foreach (TextFilterCaseSensitivity caseSensitivity in new[] { TextFilterCaseSensitivity.CaseSensitive, TextFilterCaseSensitivity.CaseInsensitive })
		{
			CollectionAssert.AreEqual(
				new List<string> { "filea", "file-" },
				TextFilter.Filter(items, "file[a-]", TextFilterType.Glob, TextFilterMatchOptions.ByWordAny, caseSensitivity).ToList());
			CollectionAssert.AreEqual(
				new List<string> { "fileZ", "report" },
				TextFilter.Filter(items, "-file[a-]", TextFilterType.Glob, TextFilterMatchOptions.ByWordAny, caseSensitivity).ToList());
			CollectionAssert.AreEqual(
				new List<string> { "fileZ" },
				TextFilter.Filter(items, "file[!a-]", TextFilterType.Glob, TextFilterMatchOptions.ByWordAny, caseSensitivity).ToList());
		}

		// A half-typed range is still unparseable and still ignored.
		CollectionAssert.AreEqual(items, TextFilter.Filter(items, "file[0-", TextFilterType.Glob).ToList());
		CollectionAssert.AreEqual(items, TextFilter.Filter(items, "-file[0-", TextFilterType.Glob).ToList());
	}

	[TestMethod]
	public void GlobWithAnUnclosedBracketMatchesTheBracketLiterally()
	{
		// A "[" with no closing "]" is a literal, as in fnmatch and bash. DotNet.Glob read it as a class
		// running to the end of the token, so "a[b" matched "ab" but not "a[b", and "-log[1" hid "log1".
		List<string> items = ["log[", "log[1", "log1", "logb", "a[b", "ab", "readme.md"];
		foreach (TextFilterCaseSensitivity caseSensitivity in new[] { TextFilterCaseSensitivity.CaseSensitive, TextFilterCaseSensitivity.CaseInsensitive })
		{
			Assert.IsTrue(TextFilter.IsMatch("a[b", "a[b", TextFilterType.Glob, TextFilterMatchOptions.ByWordAny, caseSensitivity));
			Assert.IsFalse(TextFilter.IsMatch("ab", "a[b", TextFilterType.Glob, TextFilterMatchOptions.ByWordAny, caseSensitivity));
			CollectionAssert.AreEqual(
				new List<string> { "log[" },
				TextFilter.Filter(items, "log[", TextFilterType.Glob, TextFilterMatchOptions.ByWordAny, caseSensitivity).ToList());
			CollectionAssert.AreEqual(
				new List<string> { "log[1" },
				TextFilter.Filter(items, "log[1", TextFilterType.Glob, TextFilterMatchOptions.ByWordAny, caseSensitivity).ToList());
			CollectionAssert.AreEqual(
				new List<string> { "log[", "log1", "logb", "a[b", "ab", "readme.md" },
				TextFilter.Filter(items, "-log[1", TextFilterType.Glob, TextFilterMatchOptions.ByWordAny, caseSensitivity).ToList());
			CollectionAssert.AreEqual(
				new List<string> { "a[b" },
				TextFilter.Filter(items, "a[[]b", TextFilterType.Glob, TextFilterMatchOptions.ByWordAny, caseSensitivity).ToList());
		}
	}

	[TestMethod]
	[DataRow("file[a-]", "file[-a]")]
	[DataRow("file[!a-]", "file[!-a]")]
	[DataRow("[0-9a-]x[b-]", "[-0123456789a]x[-b]")]
	[DataRow("[0-9a-f]", "[0123456789abcdef]")]
	[DataRow("[!0-9a-f]", "[!0123456789abcdef]")]
	[DataRow("[a-c_]", "[_abc]")]
	[DataRow("[]-]", "[]-]")]
	[DataRow("[]a-]", "[]-a]")]
	[DataRow("[!]a-]", "[!]-a]")]
	[DataRow("[-]", "[-]")]
	[DataRow("[a-z]", "[a-z]")]
	[DataRow("[!0-9]", "[!0-9]")]
	[DataRow("[abc]", "[abc]")]
	[DataRow("[!-#]", "[!-#]")]
	[DataRow("[!A-z]", "[!]ABCDEFGHIJKLMNOPQRSTUVWXYZ[\\^_`abcdefghijklmnopqrstuvwxyz]")]
	[DataRow("[A-Z]", "[A-Z]")]
	[DataRow("[ !-#]", "[ \"#!]")]
	[DataRow("file[0-", "file[0-")]
	[DataRow("a]b", "a]b")]
	[DataRow("[a-]x[0-", "[-a]x[0-")]
	[DataRow("a[b", "a[[]b")]
	[DataRow("log[", "log[[]")]
	[DataRow("a[b[c", "a[[]b[[]c")]
	[DataRow("[ab]x[c", "[ab]x[[]c")]
	[DataRow("a[[]b", "a[[]b")]
	[DataRow("x[^a]", "x[!a]")]
	[DataRow("[^a-]", "[!-a]")]
	[DataRow("[^0-9]", "[!0-9]")]
	[DataRow("[^0-9a-f]", "[!0123456789abcdef]")]
	[DataRow("[^]a]", "[!]a]")]
	[DataRow("x[a^]", "x[a^]")]
	[DataRow("x[^a", "x[[]^a")]
	public void ExpandGlobClassesRewritesOnlyClassesDotNetGlobMisreads(string token, string expected) =>
		CollectionAssert.AreEqual(new[] { expected }, TextFilter.ExpandGlobClasses(token)?.ToArray());

	[TestMethod]
	[DataRow("[#-!]", "[9-0]")]
	[DataRow("x[%-!?-!]", "x[9-0]")]
	[DataRow("[!#-!]", "[!9-0]")]
	public void ExpandGlobClassesWritesAClassWithNoMembersAsAnEmptyNativeRange(string token, string expected) =>
		CollectionAssert.AreEqual(new[] { expected }, TextFilter.ExpandGlobClasses(token)?.ToArray());

	[TestMethod]
	[DataRow(TextFilterCaseSensitivity.CaseSensitive)]
	[DataRow(TextFilterCaseSensitivity.CaseInsensitive)]
	public void GlobClassWithOnlyReversedRangesMatchesNothing(TextFilterCaseSensitivity caseSensitivity)
	{
		// A class whose every range is reversed has no members. It was treated as unparseable, half-typed
		// input and dropped, so the filter showed every item, while the letter or digit form ("[9-0]")
		// showed none (#173).
		string[] items = ["alpha.cs", "beta.txt", "gamma.md", "file%", "file!"];
		foreach (string filter in new[] { "file[%-!]", "file[9-0]", "*[%-!]*" })
		{
			Assert.IsEmpty(TextFilter.Filter(items, filter, TextFilterType.Glob, caseSensitivity: caseSensitivity).ToList(), filter);
		}

		Assert.IsFalse(TextFilter.IsMatch("hello", "x[?-!]", TextFilterType.Glob, TextFilterMatchOptions.ByWholeString, caseSensitivity));
		Assert.IsFalse(TextFilter.IsMatch("x?", "x[?-!]", TextFilterType.Glob, TextFilterMatchOptions.ByWholeString, caseSensitivity));
		Assert.IsFalse(TextFilter.IsMatch("hello", "x[?-!]", TextFilterType.Glob, TextFilterMatchOptions.ByWordAny, caseSensitivity));

		// Negated, it matches any one character, as "[!9-0]" does.
		foreach (string text in new[] { "x?", "xa", "x/", "x\\" })
		{
			Assert.IsTrue(TextFilter.IsMatch(text, "x[!?-!]", TextFilterType.Glob, TextFilterMatchOptions.ByWholeString, caseSensitivity), text);
		}

		Assert.IsFalse(TextFilter.IsMatch("x", "x[!?-!]", TextFilterType.Glob, TextFilterMatchOptions.ByWholeString, caseSensitivity));
		Assert.IsFalse(TextFilter.IsMatch("hello", "x[^A-\uFFFF]y", TextFilterType.Glob, TextFilterMatchOptions.ByWholeString, caseSensitivity));
	}

	[TestMethod]
	[DataRow("[가-힣a-z]*", new[] { "[가-힣]*", "[a-z]*" })]
	[DataRow("x[一-龥0-9_]", new[] { "x[一-龥]", "x[0-9]", "x[_]" })]
	[DataRow("[가-힣a-z][一-龥0-9]", new[] { "[가-힣][一-龥]", "[가-힣][0-9]", "[a-z][一-龥]", "[a-z][0-9]" })]
	[DataRow("[가-힣z-a]", new[] { "[가-힣]" })]
	public void ExpandGlobClassesSplitsAClassTooLargeToListIntoItsRanges(string token, string[] expected) =>
		CollectionAssert.AreEqual(expected, TextFilter.ExpandGlobClasses(token)?.ToArray());

	[TestMethod]
	[DataRow("[\u0001-\uffff_]")]
	[DataRow("[!가-힣a-z]")]
	[DataRow("[A-힣]")]
	public void ExpandGlobClassesListsAClassTooLargeToListThatCannotBeSplit(string token)
	{
		IReadOnlyList<string>? expanded = TextFilter.ExpandGlobClasses(token);
		Assert.IsNotNull(expanded);
		Assert.HasCount(1, expanded);
		Assert.IsGreaterThan(4096, expanded[0].Length);
	}

	[TestMethod]
	[DataRow("README.md", "[가-힣a-z]*", false)]
	[DataRow("README.md", "[一-龥a-z]*", false)]
	[DataRow("README.md", "[一-龥0-9]*", false)]
	// Matching is case-sensitive, so "README.md" is not among the members and is not excluded.
	[DataRow("README.md", "-[一-龥a-z]*", true)]
	[DataRow("README.md", "-[一-龥A-Z]*", false)]
	[DataRow("@", "[A-힣]", false)]
	[DataRow("readme.md", "[가-힣a-z]*", true)]
	[DataRow("한국.md", "[가-힣a-z]*", true)]
	[DataRow("中文", "[一-龥a-z]*", true)]
	[DataRow("7z", "[一-龥0-9]*", true)]
	[DataRow("readme.md", "-[一-龥a-z]*", false)]
	[DataRow("中文", "-[一-龥a-z]*", false)]
	[DataRow("README.md", "+[가-힣a-z]*", false)]
	[DataRow("한국", "+[가-힣a-z]*", true)]
	[DataRow("A", "[A-힣]", true)]
	[DataRow("힣", "[A-힣]", true)]
	[DataRow("a\\b", "a[A-힣]b", true)]
	[DataRow("README.md", "[!가-힣a-z]*", true)]
	[DataRow("readme.md", "[!가-힣a-z]*", false)]
	[DataRow("한국", "[!가-힣a-z]*", false)]
	[DataRow("x_", "x[가-힣a-z_]", true)]
	[DataRow("x-", "x[가-힣a-z_]", false)]
	public void GlobClassTooLargeToListMatchesOnlyItsMembers(string text, string filter, bool expected) =>
		Assert.AreEqual(expected, TextFilter.IsMatch(text, filter, TextFilterType.Glob, TextFilterMatchOptions.ByWholeString));

	[TestMethod]
	public void GlobClassTooLargeToListStillLeavesAHalfTypedTokenIgnored()
	{
		string[] items = ["README.md", "한국.md"];
		string[] korean = ["한국.md"];
		string[] readme = ["README.md"];
		CollectionAssert.AreEqual(korean, TextFilter.Filter(items, "[가-힣a-z]*", TextFilterType.Glob).ToArray());
		CollectionAssert.AreEqual(readme, TextFilter.Filter(items, "-[가-힣a-z]*", TextFilterType.Glob).ToArray());
		CollectionAssert.AreEqual(items, TextFilter.Filter(items, "file[0-", TextFilterType.Glob).ToArray());
		CollectionAssert.AreEqual(korean, TextFilter.Filter(items, "[가-힣a-z]* file[0-", TextFilterType.Glob).ToArray());
	}

	[TestMethod]
	[DataRow("[0-9a-f]", "0 5 9 a c f", "g G - x _")]
	[DataRow("[!0-9a-f]", "g - x _", "0 5 a c f")]
	[DataRow("[a-z_]", "a q z _", "- 5 #")]
	[DataRow("[-0-9]", "- 0 5 9", "a _")]
	[DataRow("[ab-d]", "a b c d", "- e")]
	[DataRow("[a-z-]", "q a z -", "5 _")]
	[DataRow("file[0-9a-]", "file5 filea file-", "fileb file_")]
	[DataRow("[]a-]", "a - ]", "b [")]
	[DataRow("[!]a-]", "b [", "a - ]")]
	[DataRow("[]-a]", "] ^ _ ` a", "- b [")]
	[DataRow("[!]-a]", "- b [", "] ^ _ ` a")]
	[DataRow("[!-#]", "a $ ! \"", "- #")]
	public void GlobClassMatchesEveryMemberOfEveryRange(string pattern, string matching, string notMatching)
	{
		// DotNet.Glob reads a class as one range or one plain list, never both, so a class mixing a range
		// with other members silently dropped some of them (#152), and moving a trailing dash to the front
		// pushed classes it read correctly into list mode (#153).
		ArgumentNullException.ThrowIfNull(matching);
		ArgumentNullException.ThrowIfNull(notMatching);
		foreach (TextFilterCaseSensitivity caseSensitivity in new[] { TextFilterCaseSensitivity.CaseSensitive, TextFilterCaseSensitivity.CaseInsensitive })
		{
			foreach (string text in matching.Split(' '))
			{
				Assert.IsTrue(TextFilter.IsMatch(text, pattern, TextFilterType.Glob, TextFilterMatchOptions.ByWholeString, caseSensitivity), $"{pattern} should match {text} ({caseSensitivity})");
			}

			foreach (string text in notMatching.Split(' '))
			{
				Assert.IsFalse(TextFilter.IsMatch(text, pattern, TextFilterType.Glob, TextFilterMatchOptions.ByWholeString, caseSensitivity), $"{pattern} should not match {text} ({caseSensitivity})");
			}
		}
	}

	[TestMethod]
	[DataRow("x[^a]", "xb xc x! x^", "xa")]
	[DataRow("x[!a]", "xb xc x^", "xa")]
	[DataRow("x[^a-]", "xb x^", "xa x-")]
	[DataRow("x[^0-9a-f]", "xg x_", "x0 x5 xc")]
	[DataRow("x[a^]", "xa x^", "xb")]
	public void GlobClassOpeningWithCaretIsNegated(string pattern, string matching, string notMatching)
	{
		// DotNet.Glob only reads "!" as negation, so "[^a]" used to be the positive class {^, a} and
		// returned exactly the items the user meant to exclude (#158).
		ArgumentNullException.ThrowIfNull(matching);
		ArgumentNullException.ThrowIfNull(notMatching);
		foreach (TextFilterCaseSensitivity caseSensitivity in new[] { TextFilterCaseSensitivity.CaseSensitive, TextFilterCaseSensitivity.CaseInsensitive })
		{
			foreach (string text in matching.Split(' '))
			{
				Assert.IsTrue(TextFilter.IsMatch(text, pattern, TextFilterType.Glob, TextFilterMatchOptions.ByWordAny, caseSensitivity), $"{pattern} should match {text} ({caseSensitivity})");
			}

			foreach (string text in notMatching.Split(' '))
			{
				Assert.IsFalse(TextFilter.IsMatch(text, pattern, TextFilterType.Glob, TextFilterMatchOptions.ByWordAny, caseSensitivity), $"{pattern} should not match {text} ({caseSensitivity})");
			}
		}

		Assert.IsFalse(TextFilter.IsMatch("XA", "x[^a]", TextFilterType.Glob, TextFilterMatchOptions.ByWordAny, TextFilterCaseSensitivity.CaseInsensitive));
	}

	[TestMethod]
	public void GlobClassWithBothLetterCasesMatchesEachCase()
	{
		Assert.IsTrue(TextFilter.IsMatch("Q", "[a-zA-Z]", TextFilterType.Glob, TextFilterMatchOptions.ByWholeString, TextFilterCaseSensitivity.CaseSensitive));
		Assert.IsTrue(TextFilter.IsMatch("q", "[a-zA-Z]", TextFilterType.Glob, TextFilterMatchOptions.ByWholeString, TextFilterCaseSensitivity.CaseSensitive));
		Assert.IsFalse(TextFilter.IsMatch("_", "[a-zA-Z]", TextFilterType.Glob, TextFilterMatchOptions.ByWholeString, TextFilterCaseSensitivity.CaseSensitive));

		// Case folding still applies to the expanded list, in both directions.
		Assert.IsTrue(TextFilter.IsMatch("C", "[0-9a-f]", TextFilterType.Glob, TextFilterMatchOptions.ByWholeString, TextFilterCaseSensitivity.CaseInsensitive));
		Assert.IsFalse(TextFilter.IsMatch("C", "[0-9a-f]", TextFilterType.Glob, TextFilterMatchOptions.ByWholeString, TextFilterCaseSensitivity.CaseSensitive));
		Assert.IsFalse(TextFilter.IsMatch("C", "[!0-9a-f]", TextFilterType.Glob, TextFilterMatchOptions.ByWholeString, TextFilterCaseSensitivity.CaseInsensitive));
	}

	[TestMethod]
	[DataRow("[.-0]", "/ . 0", "a - \\")]
	[DataRow("[!.-0]", "a - \\", "/ . 0")]
	[DataRow("[A-z]", "\\ A _ z", "0 { /")]
	[DataRow("[!A-z]", "0 { /", "\\ A _ z")]
	[DataRow("[*-0]", "/ * 0", "a \\")]
	[DataRow("[a-z]", "a q z", "/ \\ A")]
	public void GlobClassRangeSpanningAPathSeparatorMatchesIt(string pattern, string matching, string notMatching)
	{
		// Path separators are masked to a private-use character in the pattern and the text, so a range
		// left for DotNet.Glob to match natively never contained a masked "/" or "\" (#157). Each
		// separator has its own mask (#132), so a range holding one of them doesn't match the other.
		ArgumentNullException.ThrowIfNull(matching);
		ArgumentNullException.ThrowIfNull(notMatching);
		foreach (string text in matching.Split(' '))
		{
			Assert.IsTrue(TextFilter.IsMatch(text, pattern, TextFilterType.Glob, TextFilterMatchOptions.ByWholeString), $"{pattern} should match {text}");
		}

		foreach (string text in notMatching.Split(' '))
		{
			Assert.IsFalse(TextFilter.IsMatch(text, pattern, TextFilterType.Glob, TextFilterMatchOptions.ByWholeString), $"{pattern} should not match {text}");
		}
	}

	[TestMethod]
	[DataRow("x/", "x[\u30A2-\uFF5A]", false)]
	[DataRow("x/", "x[a-\uFF5A]", false)]
	[DataRow("x\\", "x[a-\uFF5A]", false)]
	[DataRow("x/", "x[!\u30A2-\uFF5A]", true)]
	[DataRow("x/", "x[0-9a-\uFF5A]", false)]
	[DataRow("x/", "x[!0-9a-\uFF5A]", true)]
	[DataRow("x.", "x[\u30A2-\uFF5A]", false)]
	[DataRow("x.", "x[!\u30A2-\uFF5A]", true)]
	[DataRow("x\u30E1", "x[\u30A2-\uFF5A]", true)]
	[DataRow("x\uE002", "x[\u30A2-\uFF5A]", true)]
	[DataRow("x/", "x[!-0]", true)]
	public void GlobClassRangeSpanningTheSeparatorMaskDoesNotMatchSeparators(string text, string pattern, bool expected)
	{
		// "/" and "\" are masked to U+FDD0 and U+FDD1 before DotNet.Glob sees them, so a range that passes over them
		// without containing "/" or "\" must not be read as containing them (#208). A range that does
		// contain "/" still matches it.
		foreach (TextFilterCaseSensitivity caseSensitivity in Enum.GetValues<TextFilterCaseSensitivity>())
		{
			Assert.AreEqual(expected, TextFilter.IsMatch(text, pattern, TextFilterType.Glob, TextFilterMatchOptions.ByWordAny, caseSensitivity), $"{pattern} against {text} ({caseSensitivity})");
		}
	}

	[TestMethod]
	[DataRow("icon\U0001F600.png", "icon?.png", true)]
	[DataRow("icon\U0001F600.png", "icon??.png", false)]
	[DataRow("\U00020BB7\u91CE\u5BB6", "??\u5BB6", true)]
	[DataRow("\U00020BB7\u91CE\u5BB6", "???\u5BB6", false)]
	[DataRow("\u5409\u91CE\u5BB6", "??\u5BB6", true)]
	[DataRow("x\U0001F600", "x[\U0001F600\U0001F389]", true)]
	[DataRow("x\U0001F389", "x[\U0001F600\U0001F389]", true)]
	[DataRow("x\U0001F603", "x[\U0001F600\U0001F389]", false)]
	[DataRow("x\U0001F600", "x[!a]", true)]
	[DataRow("x\U0001F600", "x[!\U0001F600]", false)]
	[DataRow("x\U0001F603", "x[!\U0001F600]", true)]
	[DataRow("x\U0001F600", "x\U0001F600", true)]
	[DataRow("x\U0001F603", "x\U0001F600", false)]
	[DataRow("\U0001F600 party \U0001F389", "\U0001F600*\U0001F389", true)]
	[DataRow("\U0001F600\U0001F600", "?", false)]
	public void GlobCountsASupplementaryCharacterAsOneCharacter(string text, string pattern, bool expected)
	{
		// DotNet.Glob sees UTF-16 code units, so an emoji or CJK Extension B character was two characters
		// to "?" and to a class, and a listed one never matched itself (#176).
		foreach (TextFilterCaseSensitivity caseSensitivity in Enum.GetValues<TextFilterCaseSensitivity>())
		{
			Assert.AreEqual(expected, TextFilter.IsMatch(text, pattern, TextFilterType.Glob, TextFilterMatchOptions.ByWholeString, caseSensitivity), $"{pattern} against {text} ({caseSensitivity})");
		}
	}

	[TestMethod]
	public void GlobFilterKeepsItemsWithSupplementaryCharacters()
	{
		string[] items = ["icon\U0001F600.png", "icon\U0001F389.png", "icona.png", "\U00020BB7\u91CE\u5BB6 menu.txt"];

		CollectionAssert.AreEqual(new List<string> { "icon\U0001F600.png", "icon\U0001F389.png", "icona.png" }, TextFilter.Filter(items, "icon?.png").ToList());
		CollectionAssert.AreEqual(new List<string> { "icon\U0001F600.png", "icon\U0001F389.png" }, TextFilter.Filter(items, "icon[!a].png").ToList());
		CollectionAssert.AreEqual(new List<string> { "icon\U0001F389.png", "icona.png", "\U00020BB7\u91CE\u5BB6 menu.txt" }, TextFilter.Filter(items, "-icon\U0001F600.png").ToList());
		CollectionAssert.AreEqual(new List<string> { "\U00020BB7\u91CE\u5BB6 menu.txt" }, TextFilter.Filter(items, "??\u5BB6 menu.txt", TextFilterType.Glob, TextFilterMatchOptions.ByWholeString).ToList());
	}

	[TestMethod]
	public void GlobFilterWithARangeSpanningTheSeparatorMaskKeepsPathItems()
	{
		string[] items = ["docs/", "src/", "readme.md", "\u30E1\u30E2.txt", "\u30E1\u30E2"];

		List<string> excluded = [.. TextFilter.Filter(items, "-*[\u30A1-\uFF5A]", TextFilterType.Glob, TextFilterMatchOptions.ByWholeString)];
		List<string> included = [.. TextFilter.Filter(items, "*[\u30A1-\uFF5A]", TextFilterType.Glob, TextFilterMatchOptions.ByWholeString)];

		CollectionAssert.AreEqual(new List<string> { "docs/", "src/", "readme.md", "\u30E1\u30E2.txt" }, excluded);
		CollectionAssert.AreEqual(new List<string> { "\u30E1\u30E2" }, included);
	}

	[TestMethod]
	[DataRow("[a]]", "[a][]]")]
	[DataRow("[]]]", "[]][]]")]
	[DataRow("*[[][0-9]]", "*[[][0-9][]]")]
	public void ExpandGlobClassesWritesALiteralBracketAfterAClassAsItsOwnClass(string token, string expected) =>
		CollectionAssert.AreEqual(new[] { expected }, TextFilter.ExpandGlobClasses(token)?.ToArray());

	[TestMethod]
	[DataRow("*[[][0-9]]", "items[3]", "items[3")]
	[DataRow("[a]]", "a]", "a")]
	[DataRow("[ab]]", "b]", "b")]
	[DataRow("[!a]]", "b]", "b")]
	[DataRow("*[[][0-9a-f]]", "h[c]", "h[c")]
	[DataRow("[a]]]", "a]]", "a]")]
	[DataRow("*[[]DEBUG]*", "x[DEBUG]y", "xDEBUGy")]
	public void GlobClassFollowedByALiteralBracketMatchesTheBracket(string pattern, string matching, string notMatching)
	{
		// DotNet.Glob read a "]" straight after a class as one more member of that class, so the pattern
		// needed one character fewer than it was written with (#172).
		foreach (TextFilterCaseSensitivity caseSensitivity in new[] { TextFilterCaseSensitivity.CaseSensitive, TextFilterCaseSensitivity.CaseInsensitive })
		{
			Assert.IsTrue(TextFilter.IsMatch(matching, pattern, TextFilterType.Glob, TextFilterMatchOptions.ByWholeString, caseSensitivity), $"{pattern} should match {matching} ({caseSensitivity})");
			Assert.IsFalse(TextFilter.IsMatch(notMatching, pattern, TextFilterType.Glob, TextFilterMatchOptions.ByWholeString, caseSensitivity), $"{pattern} should not match {notMatching} ({caseSensitivity})");
		}
	}

	[TestMethod]
	[DataRow("int[]", "int[[][]]")]
	[DataRow("a[]b", "a[[][]]b")]
	[DataRow("*[]", "*[[][]]")]
	[DataRow("[]*", "[[][]]*")]
	public void ExpandGlobClassesWritesTheBracketAfterAnUnclosedBracketAsItsOwnClass(string token, string expected) =>
		CollectionAssert.AreEqual(new[] { expected }, TextFilter.ExpandGlobClasses(token)?.ToArray());

	[TestMethod]
	public void GlobWithAnEmptyBracketPairMatchesBothBracketsLiterally()
	{
		// "[]" is an unclosed "[", since a "]" straight after "[" would be a member, followed by a literal
		// "]". The "]" used to be passed through after the "[[]" written for the "[", so DotNet.Glob read it
		// as one more member of that class and "int[]" meant "int" then "[" or "]" (#215).
		foreach (TextFilterCaseSensitivity caseSensitivity in new[] { TextFilterCaseSensitivity.CaseSensitive, TextFilterCaseSensitivity.CaseInsensitive })
		{
			foreach (TextFilterMatchOptions options in new[] { TextFilterMatchOptions.ByWordAny, TextFilterMatchOptions.ByWholeString })
			{
				Assert.IsTrue(TextFilter.IsMatch("int[]", "int[]", TextFilterType.Glob, options, caseSensitivity), $"int[] should match int[] ({options}, {caseSensitivity})");
				Assert.IsFalse(TextFilter.IsMatch("int[", "int[]", TextFilterType.Glob, options, caseSensitivity), $"int[] should not match int[ ({options}, {caseSensitivity})");
				Assert.IsFalse(TextFilter.IsMatch("int]", "int[]", TextFilterType.Glob, options, caseSensitivity), $"int[] should not match int] ({options}, {caseSensitivity})");
			}

			List<string> items = ["a[]b", "a]b", "a[b", "ab"];
			CollectionAssert.AreEqual(
				new List<string> { "a[]b" },
				TextFilter.Filter(items, "a[]b", TextFilterType.Glob, TextFilterMatchOptions.ByWordAny, caseSensitivity).ToList());

			List<string> names = ["x[]", "x]", "x[", "x"];
			CollectionAssert.AreEqual(
				new List<string> { "x]", "x[", "x" },
				TextFilter.Filter(names, "-*[]", TextFilterType.Glob, TextFilterMatchOptions.ByWordAny, caseSensitivity).ToList());
		}

		CollectionAssert.AreEqual(
			new List<string> { "int[]" },
			TextFilter.Filter(["int[]", "int]", "int[", "int"], "int[]").ToList());
	}

	[TestMethod]
	public void FilterWithAClassFollowedByALiteralBracketKeepsAndExcludesTheRightItems()
	{
		List<string> items = ["items[3]", "items[3", "notes.txt"];
		CollectionAssert.AreEqual(new List<string> { "items[3]" }, TextFilter.Filter(items, "*[[][0-9]]").ToList());
		CollectionAssert.AreEqual(new List<string> { "items[3", "notes.txt" }, TextFilter.Filter(items, "-*[[][0-9]]").ToList());
	}

	[TestMethod]
	[DataRow("-readme[a-")]
	[DataRow("!readme[a-")]
	[DataRow("^readme[a-")]
	public void ExcludedGlobWithAHalfTypedRangeExcludesNothing(string pattern)
	{
		// An unparseable excluded token is ignored while the user finishes typing it. Treating it as
		// match-anything, as unprefixed tokens are, would exclude every item on each keystroke.
		List<string> items = ["file1.txt", "file2.txt", "readme.md"];
		foreach (TextFilterCaseSensitivity caseSensitivity in new[] { TextFilterCaseSensitivity.CaseSensitive, TextFilterCaseSensitivity.CaseInsensitive })
		{
			CollectionAssert.AreEqual(
				items,
				TextFilter.Filter(items, pattern, TextFilterType.Glob, TextFilterMatchOptions.ByWordAny, caseSensitivity).ToList());
		}
	}

	[TestMethod]
	[DataRow("", TextFilterType.Regex)]
	[DataRow("   ", TextFilterType.Regex)]
	[DataRow("", TextFilterType.Glob)]
	[DataRow("   ", TextFilterType.Glob)]
	public void ByWordAllDoesNotMatchTextWithNoWords(string text, TextFilterType filterType)
	{
		// Blank text splits into no words, and All over nothing is vacuously true, so the regex path
		// used to match it against every pattern while the glob path did not. Both now agree.
		Assert.IsFalse(TextFilter.IsMatch(text, "zzz", filterType, TextFilterMatchOptions.ByWordAll));
		CollectionAssert.AreEqual(
			new List<string>(),
			TextFilter.Filter([text], "zzz", filterType, TextFilterMatchOptions.ByWordAll).ToList());
	}

	[TestMethod]
	[DataRow("   ", @"\s")]
	[DataRow("   ", @"^\s*$")]
	[DataRow("   ", @"\s+")]
	[DataRow("", "^$")]
	[DataRow("", @"^\s*$")]
	[DataRow(" \t ", @"^\s*$")]
	public void RegexByWordAnyMatchesBlankTextWithAPatternForBlankText(string text, string pattern)
	{
		// Blank text splits into no words, and the no-words guard used to return before the whole-text
		// attempt, so a filter written to find blank entries missed exactly those under the default.
		Assert.IsTrue(TextFilter.IsMatch(text, pattern, TextFilterType.Regex), $"'{pattern}' should match '{text}' under ByWordAny.");
		Assert.IsTrue(TextFilter.IsMatch(text, pattern, TextFilterType.Regex, TextFilterMatchOptions.ByWholeString), $"'{pattern}' should match '{text}' under ByWholeString.");
	}

	[TestMethod]
	[DataRow("   ", @"\s")]
	[DataRow("", "^$")]
	[DataRow("   ", @"^\s*$")]
	public void RegexByWordAllStillMatchesNoBlankText(string text, string pattern)
	{
		Assert.IsFalse(TextFilter.IsMatch(text, pattern, TextFilterType.Regex, TextFilterMatchOptions.ByWordAll));
	}

	[TestMethod]
	[DataRow("")]
	[DataRow("   ")]
	public void RegexByWordAnyDoesNotMatchBlankTextWithAPatternThatNeedsAWord(string text)
	{
		Assert.IsFalse(TextFilter.IsMatch(text, "zzz", TextFilterType.Regex));
		Assert.IsFalse(TextFilter.IsMatch(text, @"\w", TextFilterType.Regex));
	}

	[TestMethod]
	public void RegexByWordAnyFilterKeepsTheBlankEntries()
	{
		CollectionAssert.AreEqual(
			new List<string> { "", "   " },
			TextFilter.Filter(["", "hello", "   ", "a b"], @"^\s*$", TextFilterType.Regex).ToList());
	}

	[TestMethod]
	public void RegexByWordAllFilterDropsBlankEntries()
	{
		CollectionAssert.AreEqual(
			new List<string>(),
			TextFilter.Filter(["", "hello"], "zzz", TextFilterType.Regex, TextFilterMatchOptions.ByWordAll).ToList());
		CollectionAssert.AreEqual(
			new List<string> { "hello" },
			TextFilter.Filter(["", "hello"], "hel", TextFilterType.Regex, TextFilterMatchOptions.ByWordAll).ToList());
	}

	[TestMethod]
	public void GlobStarMatchesAcrossSlash()
	{
		Assert.IsTrue(TextFilter.IsMatch("AC/DC", "AC*", TextFilterType.Glob, TextFilterMatchOptions.ByWordAny));
	}

	[TestMethod]
	public void GlobQuestionMarkMatchesSlash()
	{
		Assert.IsTrue(TextFilter.IsMatch("1/2", "1?2", TextFilterType.Glob, TextFilterMatchOptions.ByWordAny));
	}

	[TestMethod]
	public void GlobStarMatchesPath()
	{
		Assert.IsTrue(TextFilter.IsMatch("src/Foo.cs", "*.cs", TextFilterType.Glob, TextFilterMatchOptions.ByWholeString));
	}

	[TestMethod]
	public void GlobStarMatchesBackslashPath()
	{
		Assert.IsTrue(TextFilter.IsMatch(@"C:\temp\a.txt", "*.txt", TextFilterType.Glob, TextFilterMatchOptions.ByWholeString));
	}

	[TestMethod]
	public void GlobFilterKeepsPathItems()
	{
		List<string> result = [.. TextFilter.Filter(["docs/readme.md", "readme.md"], "*readme*")];

		Assert.AreEqual(2, result.Count);
	}

	[TestMethod]
	public void GlobStarMatchesAcrossSlashCaseInsensitively()
	{
		Assert.IsTrue(TextFilter.IsMatch("docs/README.md", "*readme*", TextFilterType.Glob, TextFilterMatchOptions.ByWordAny, TextFilterCaseSensitivity.CaseInsensitive));
	}

	[TestMethod]
	public void GlobExcludedTokenMatchesAcrossSlash()
	{
		Assert.IsFalse(TextFilter.IsMatch("docs/readme.md", "-*readme*", TextFilterType.Glob, TextFilterMatchOptions.ByWordAny));
	}

	[TestMethod]
	[DataRow("src/a.cs", "src/**/*.cs")]
	[DataRow("src/x/a.cs", "src/**/*.cs")]
	[DataRow("src/x/y/a.cs", "src/**/*.cs")]
	[DataRow("a.cs", "**/*.cs")]
	[DataRow("src/a.cs", "**/*.cs")]
	[DataRow("docs/readme.md", "**/readme.md")]
	[DataRow(@"src\x\a.cs", @"src\**\*.cs")]
	[DataRow("a/b/c/d/e/f.cs", "**/**/**/**/**/f.cs")]
	public void GlobStarSlashMatchesZeroOrMoreSegments(string text, string filter)
	{
		Assert.IsTrue(TextFilter.IsMatch(text, filter, TextFilterType.Glob, TextFilterMatchOptions.ByWholeString));
	}

	[TestMethod]
	[DataRow("docs/a.cs", "src/**/*.cs")]
	[DataRow("src/a.md", "src/**/*.cs")]
	[DataRow("docs/readme.md.bak", "**/readme.md")]
	public void GlobStarSlashStillRejectsNonMatchingPaths(string text, string filter)
	{
		Assert.IsFalse(TextFilter.IsMatch(text, filter, TextFilterType.Glob, TextFilterMatchOptions.ByWholeString));
	}

	[TestMethod]
	[DataRow("foobar", "foo**/bar")]
	[DataRow("ab", "a**/b")]
	[DataRow("buildout", "build**/out")]
	public void GlobStarJoinedToLiteralRequiresSeparator(string text, string filter)
	{
		Assert.IsFalse(TextFilter.IsMatch(text, filter, TextFilterType.Glob, TextFilterMatchOptions.ByWholeString));
		Assert.IsFalse(TextFilter.IsMatch(text, filter));
	}

	[TestMethod]
	[DataRow("foo/bar", "foo**/bar")]
	[DataRow("fooX/bar", "foo**/bar")]
	[DataRow("bar", "**/bar")]
	[DataRow("a/b", "a/**/b")]
	public void GlobStarJoinedToLiteralStillMatchesWithSeparator(string text, string filter)
	{
		Assert.IsTrue(TextFilter.IsMatch(text, filter, TextFilterType.Glob, TextFilterMatchOptions.ByWholeString));
	}

	[TestMethod]
	[DataRow("a/b/c/d/x.cs", "a**/b**/c**/d**/**/x.cs")]
	[DataRow("a/b/c/d/q/x.cs", "a**/b**/c**/d**/**/x.cs")]
	[DataRow("a/b/c/d/e/x.cs", "a**/b**/c**/d**/e**/**/x.cs")]
	public void GlobStarJoinedToLiteralDoesNotUseUpTheZeroSegmentCap(string text, string filter)
	{
		Assert.IsTrue(TextFilter.IsMatch(text, filter, TextFilterType.Glob, TextFilterMatchOptions.ByWholeString));
	}

	[TestMethod]
	[DataRow("x*", "x[!/**/]")]
	[DataRow("x*", "x[!a/**/]")]
	[DataRow("x*", "x[^/**/]")]
	[DataRow("xa", "x[!a/**/]")]
	public void GlobStarInsideNegatedClassStaysExcluded(string text, string filter)
	{
		Assert.IsFalse(TextFilter.IsMatch(text, filter, TextFilterType.Glob, TextFilterMatchOptions.ByWholeString));
	}

	[TestMethod]
	[DataRow("xb", "x[!a/**/]")]
	[DataRow("x*", "x[a/**/]")]
	[DataRow("x/", "x[a/**/]")]
	[DataRow("a/x/b", "[a]/**/b")]
	[DataRow("a/b", "[a]/**/b")]
	public void GlobStarInsideClassDoesNotDisturbOtherMatches(string text, string filter)
	{
		Assert.IsTrue(TextFilter.IsMatch(text, filter, TextFilterType.Glob, TextFilterMatchOptions.ByWholeString));
	}

	[TestMethod]
	public void GlobStarInsideNegatedClassExclusionKeepsExcludedItems()
	{
		List<string> result = [.. TextFilter.Filter(["x*", "xb"], "-x[!/**/]")];

		Assert.AreEqual(1, result.Count);
		Assert.AreEqual("x*", result[0]);
	}

	[TestMethod]
	[DataRow("xfoo", "**foo")]
	[DataRow("foo", "**foo")]
	[DataRow("ab", "a**b")]
	[DataRow("axb", "a**b")]
	[DataRow("a/b", "a**b")]
	[DataRow("foobar", "foo**")]
	[DataRow("foo", "foo**")]
	[DataRow("xfoo", "***foo")]
	[DataRow("src/xfoo", "src/**foo")]
	public void GlobStarJoinedToLiteralMatchesLikeSingleStar(string text, string filter)
	{
		Assert.IsTrue(TextFilter.IsMatch(text, filter, TextFilterType.Glob, TextFilterMatchOptions.ByWholeString));
	}

	[TestMethod]
	[DataRow("xbar", "**foo")]
	[DataRow("ac", "a**b")]
	public void GlobStarJoinedToLiteralStillRequiresTheLiteral(string text, string filter)
	{
		Assert.IsFalse(TextFilter.IsMatch(text, filter, TextFilterType.Glob, TextFilterMatchOptions.ByWholeString));
	}

	[TestMethod]
	public void GlobStarJoinedToLiteralFiltersItems()
	{
		List<string> result = [.. TextFilter.Filter(["xfoo", "foo", "bar"], "**foo")];

		Assert.AreEqual(2, result.Count);
		Assert.AreEqual("xfoo", result[0]);
		Assert.AreEqual("foo", result[1]);
	}

	[TestMethod]
	[DataRow("a/x.cs", "***/x.cs")]
	[DataRow("x.cs", "***/x.cs")]
	[DataRow("a/b", "***/b")]
	[DataRow("a/b", "****/b")]
	[DataRow("a/b", "*****/b")]
	[DataRow("b", "*****/b")]
	[DataRow("a/b/c", "a/***/c")]
	[DataRow("a/c", "a/***/c")]
	[DataRow("a/b/c", "a/*****/c")]
	[DataRow("x.cs", "***x.cs")]
	public void WholeSegmentStarRunMatchesLikeGlobStar(string text, string filter)
	{
		Assert.IsTrue(TextFilter.IsMatch(text, filter, TextFilterType.Glob, TextFilterMatchOptions.ByWholeString));
		Assert.IsTrue(TextFilter.IsMatch(text, filter));
	}

	[TestMethod]
	[DataRow("a/y.cs", "***/x.cs")]
	[DataRow("a/b/d", "a/***/c")]
	public void WholeSegmentStarRunStillRequiresTheLiteral(string text, string filter)
	{
		Assert.IsFalse(TextFilter.IsMatch(text, filter, TextFilterType.Glob, TextFilterMatchOptions.ByWholeString));
	}

	[TestMethod]
	public void WholeSegmentStarRunExclusionExcludesItems()
	{
		List<string> result = [.. TextFilter.Filter(["a/tmp", "a/keep"], "-***/tmp")];

		Assert.AreEqual(1, result.Count);
		Assert.AreEqual("a/keep", result[0]);
	}

	[TestMethod]
	[DataRow("***/x.cs", "**/x.cs")]
	[DataRow("a/*****/c", "a/**/c")]
	[DataRow("***", "**")]
	[DataRow("x[***]", "x[***]")]

	[DataRow("x[!**]", "x[!**]")]
	[DataRow("**/a", "**/a")]
	[DataRow("a/**", "a/**")]
	[DataRow("**", "**")]
	[DataRow("a**b", "a*b")]
	[DataRow("foo**/bar", "foo*/bar")]
	public void CollapseJoinedGlobStarsLeavesWholeSegmentsAndClasses(string token, string expected)
	{
		Assert.AreEqual(expected, TextFilter.CollapseJoinedGlobStars(token));
	}

	[TestMethod]
	public void GlobStarSlashFiltersPathItems()
	{
		List<string> result = [.. TextFilter.Filter(["src/a.cs", "src/x/a.cs", "docs/readme.md"], "src/**/*.cs", TextFilterType.Glob, TextFilterMatchOptions.ByWholeString)];

		Assert.AreEqual(2, result.Count);
		Assert.AreEqual("src/a.cs", result[0]);
		Assert.AreEqual("src/x/a.cs", result[1]);
	}

	[TestMethod]
	[DataRow("src/", "src/**")]
	[DataRow("src/a.cs", "src/**")]
	[DataRow("src/lib/b.cs", "src/**")]
	[DataRow("a/b/", "a/**/b/**")]
	[DataRow("/", "/**")]
	[DataRow("-b/", "*/**")]
	[DataRow("-/", "?/**")]
	[DataRow("b-/", "b-/**")]
	[DataRow(@"src\", @"src\**")]
	public void TrailingGlobStarSegmentMatchesTheEmptyRemainder(string text, string filter)
	{
		Assert.IsTrue(TextFilter.IsMatch(text, filter, TextFilterType.Glob, TextFilterMatchOptions.ByWholeString));
		Assert.IsTrue(TextFilter.IsMatch(text, filter));
	}

	[TestMethod]
	[DataRow("src", "src/**")]
	[DataRow("docs/a.cs", "src/**")]
	[DataRow("fo", "foo**")]
	public void TrailingGlobStarSegmentStillNeedsItsDirectory(string text, string filter)
	{
		Assert.IsFalse(TextFilter.IsMatch(text, filter, TextFilterType.Glob, TextFilterMatchOptions.ByWholeString));
	}

	[TestMethod]
	public void TrailingGlobStarSegmentFiltersLikeASingleStar()
	{
		string[] items = ["src/", "src/a.cs", "src/lib/b.cs", "build/", "build/out.dll", "readme.md"];

		List<string> included = ["src/", "src/a.cs", "src/lib/b.cs"];
		List<string> excluded = ["src/", "src/a.cs", "src/lib/b.cs", "readme.md"];

		CollectionAssert.AreEqual(included, TextFilter.Filter(items, "src/**").ToList());
		CollectionAssert.AreEqual(TextFilter.Filter(items, "src/*").ToList(), TextFilter.Filter(items, "src/**").ToList());
		CollectionAssert.AreEqual(excluded, TextFilter.Filter(items, "-build/**").ToList());
	}

	[TestMethod]
	public void GlobStarSlashMatchesCaseInsensitively()
	{
		Assert.IsTrue(TextFilter.IsMatch("Docs/README.md", "**/readme.md", TextFilterType.Glob, TextFilterMatchOptions.ByWholeString, TextFilterCaseSensitivity.CaseInsensitive));
	}

	[TestMethod]
	[DataRow(TextFilterCaseSensitivity.CaseSensitive)]
	[DataRow(TextFilterCaseSensitivity.CaseInsensitive)]
	public void GlobTellsSlashAndBackslashApart(TextFilterCaseSensitivity caseSensitivity)
	{
		// Both separators used to be masked to the same character, so either one matched the other (#132).
		CollectionAssert.AreEqual(
			new List<string> { "1/2" },
			TextFilter.Filter(["C:\\temp\\x", "1/2", "1\\2"], "1/2", TextFilterType.Glob, caseSensitivity: caseSensitivity).ToList());
		CollectionAssert.AreEqual(
			new List<string> { "1\\2" },
			TextFilter.Filter(["1/2", "1\\2"], "1\\2", TextFilterType.Glob, caseSensitivity: caseSensitivity).ToList());
		Assert.IsFalse(TextFilter.IsMatch("a\\b", "a/b", TextFilterType.Glob, TextFilterMatchOptions.ByWholeString, caseSensitivity));
		Assert.IsFalse(TextFilter.IsMatch("a/b", "a\\b", TextFilterType.Glob, TextFilterMatchOptions.ByWholeString, caseSensitivity));

		// Excluding URLs keeps Windows paths.
		CollectionAssert.AreEqual(
			new List<string> { "C:\\temp", "plain" },
			TextFilter.Filter(["C:\\temp", "http://x", "plain"], "-*/*", TextFilterType.Glob, caseSensitivity: caseSensitivity).ToList());

		// Wildcards still cross either separator (#114).
		Assert.IsTrue(TextFilter.IsMatch("a/b\\c", "a*c", TextFilterType.Glob, TextFilterMatchOptions.ByWholeString, caseSensitivity));
		Assert.IsTrue(TextFilter.IsMatch("a\\b", "a?b", TextFilterType.Glob, TextFilterMatchOptions.ByWholeString, caseSensitivity));
	}

	[TestMethod]
	[DataRow(TextFilterCaseSensitivity.CaseSensitive)]
	[DataRow(TextFilterCaseSensitivity.CaseInsensitive)]
	public void GlobDoesNotReadPrivateUseCharactersAsSeparators(TextFilterCaseSensitivity caseSensitivity)
	{
		// The separators used to be masked to U+E000 and U+E001, which icon fonts use for glyphs, so
		// such a glyph in an item was read as a masked "/" or "\" (#194).
		foreach (char glyph in "\uE000\uE001")
		{
			string glyphText = $"a{glyph}";
			Assert.IsFalse(TextFilter.IsMatch("a", "a/", TextFilterType.Glob, TextFilterMatchOptions.ByWholeString, caseSensitivity));
			Assert.IsFalse(TextFilter.IsMatch(glyphText, "a/", TextFilterType.Glob, TextFilterMatchOptions.ByWholeString, caseSensitivity));
			Assert.IsFalse(TextFilter.IsMatch(glyphText, "a\\", TextFilterType.Glob, TextFilterMatchOptions.ByWholeString, caseSensitivity));
			Assert.IsFalse(TextFilter.IsMatch($"x{glyph}y", "*/*", TextFilterType.Glob, TextFilterMatchOptions.ByWholeString, caseSensitivity));
			Assert.IsFalse(TextFilter.IsMatch($"x{glyph}y", "**/y", TextFilterType.Glob, TextFilterMatchOptions.ByWholeString, caseSensitivity));
			CollectionAssert.AreEqual(
				new List<string> { $"x{glyph}y", "plain" },
				TextFilter.Filter([$"x{glyph}y", "http://x", "plain"], "-*/*", TextFilterType.Glob, caseSensitivity: caseSensitivity).ToList());

			// The glyph still matches itself, ?, * and a class or range that holds it.
			Assert.IsTrue(TextFilter.IsMatch(glyphText, glyphText, TextFilterType.Glob, TextFilterMatchOptions.ByWholeString, caseSensitivity));
			Assert.IsTrue(TextFilter.IsMatch(glyphText, "a?", TextFilterType.Glob, TextFilterMatchOptions.ByWholeString, caseSensitivity));
			Assert.IsTrue(TextFilter.IsMatch($"x{glyph}y", "x*y", TextFilterType.Glob, TextFilterMatchOptions.ByWholeString, caseSensitivity));
			Assert.IsTrue(TextFilter.IsMatch(glyphText, $"a[{glyph}]", TextFilterType.Glob, TextFilterMatchOptions.ByWholeString, caseSensitivity));
			Assert.IsTrue(TextFilter.IsMatch(glyphText, "a[\uE000-\uE00F]", TextFilterType.Glob, TextFilterMatchOptions.ByWholeString, caseSensitivity));
		}

		Assert.IsTrue(TextFilter.IsMatch("a", "a", TextFilterType.Glob, TextFilterMatchOptions.ByWholeString, caseSensitivity));
		Assert.IsFalse(TextFilter.IsMatch("a/", "a\uE000", TextFilterType.Glob, TextFilterMatchOptions.ByWholeString, caseSensitivity));
		Assert.IsFalse(TextFilter.IsMatch("a/", "a[\uE000-\uE00F]", TextFilterType.Glob, TextFilterMatchOptions.ByWholeString, caseSensitivity));
	}

	[TestMethod]
	[DataRow(@"src\x\a.cs", @"src/**/*.cs")]
	[DataRow(@"src/x/a.cs", @"src\**\*.cs")]
	public void GlobStarSegmentEndsAtTheSeparatorThePatternWrote(string text, string filter)
	{
		Assert.IsFalse(TextFilter.IsMatch(text, filter, TextFilterType.Glob, TextFilterMatchOptions.ByWholeString));
	}

	[TestMethod]
	[DataRow("**/")]
	[DataRow("**/**/")]
	public void GlobTokenOfOnlyGlobStarSlashMatchesItemsEndingInSeparator(string filter)
	{
		List<string> result = [.. TextFilter.Filter(["readme.md", "src/a.cs", "docs/", "a b"], filter)];

		Assert.AreEqual(1, result.Count);
		Assert.AreEqual("docs/", result[0]);
	}

	[TestMethod]
	[DataRow("-**/")]
	[DataRow("-**/**/")]
	public void GlobExcludedTokenOfOnlyGlobStarSlashHidesItemsEndingInSeparator(string filter)
	{
		List<string> result = [.. TextFilter.Filter(["readme.md", "src/a.cs", "docs/", "a b"], filter)];

		Assert.AreEqual(3, result.Count);
		Assert.AreEqual("readme.md", result[0]);
		Assert.AreEqual("src/a.cs", result[1]);
		Assert.AreEqual("a b", result[2]);
	}

	[TestMethod]
	public void GlobRequiredTokenOfOnlyGlobStarSlashMatchesOnlyItemsEndingInSeparator()
	{
		List<string> result = [.. TextFilter.Filter(["readme.md", "src/a.cs", "docs/"], "+**/")];

		Assert.AreEqual(1, result.Count);
		Assert.AreEqual("docs/", result[0]);
	}

	[TestMethod]
	public void GlobLiteralSlashInPatternStillMatchesSlashInText()
	{
		Assert.IsTrue(TextFilter.IsMatch("docs/readme.md", "docs/*", TextFilterType.Glob, TextFilterMatchOptions.ByWholeString));
		Assert.IsFalse(TextFilter.IsMatch("docsXreadme.md", "docs/*", TextFilterType.Glob, TextFilterMatchOptions.ByWholeString));
	}

	[TestMethod]
	[DataRow("foo \t")]
	[DataRow("foo \r\n")]
	[DataRow("foo \u00a0")]
	public void GlobWithNonSpaceWhitespaceDoesNotThrow(string filter)
	{
		// Splitting only on ' ' left a chunk of other whitespace that trimmed to an empty token, and
		// the glob tokenizer then read its first character. A pasted trailing tab or newline is enough.
		Assert.IsTrue(TextFilter.IsMatch("foo", filter));
		CollectionAssert.AreEqual(
			new List<string> { "foo" },
			TextFilter.Filter(["foo"], filter).ToList());
	}

	[TestMethod]
	public void RegexByWordAllIgnoresNonSpaceWhitespaceBetweenWords()
	{
		Assert.IsTrue(TextFilter.IsMatch("hello \t world", "o", TextFilterType.Regex, TextFilterMatchOptions.ByWordAll));
		Assert.IsTrue(TextFilter.IsMatch("hello\tworld", "o", TextFilterType.Regex, TextFilterMatchOptions.ByWordAll));
		Assert.IsFalse(TextFilter.IsMatch("hello\tbye", "o", TextFilterType.Regex, TextFilterMatchOptions.ByWordAll));
	}

	[TestMethod]
	[DataRow(" \t ")]
	[DataRow("\r\n")]
	[DataRow("\u00a0")]
	public void RegexByWordAllDoesNotMatchTextOfOnlyNonSpaceWhitespace(string text)
	{
		Assert.IsFalse(TextFilter.IsMatch(text, "a*", TextFilterType.Regex, TextFilterMatchOptions.ByWordAll));
	}

	private static readonly string[] PaddingCandidates = ["hello world", "helium", "help", "yellow", "abcdef"];
	private static readonly string[] HelMatches = ["hello world", "helium", "help"];

	[TestMethod]
	[DataRow("hel ")]
	[DataRow(" hel")]
	[DataRow("  hel\t")]
	public void FuzzyIsMatchIgnoresFilterPadding(string paddedFilter)
	{
		foreach (string text in PaddingCandidates)
		{
			Assert.AreEqual(TextFilter.IsMatch(text, "hel", TextFilterType.Fuzzy), TextFilter.IsMatch(text, paddedFilter, TextFilterType.Fuzzy),
				$"Padding in '{paddedFilter}' should not change whether '{text}' fuzzy-matches.");
		}
	}

	[TestMethod]
	[DataRow("hel ")]
	[DataRow(" hel")]
	public void FuzzyFilterIgnoresFilterPadding(string paddedFilter)
	{
		List<string> strings = ["hello world", "helium", "help", "yellow"];
		List<string> result = [.. TextFilter.Filter(strings, paddedFilter, TextFilterType.Fuzzy)];
		CollectionAssert.AreEquivalent(HelMatches, result,
			$"Padding in '{paddedFilter}' should not hide items that 'hel' matches.");
	}

	private static readonly string[] OpenFileCandidates = ["OpenFile.cs", "open_file.cs", "SaveFile.cs", "open file dialog"];
	private static readonly string[] OpenFileMatches = ["OpenFile.cs", "open_file.cs", "open file dialog"];

	[TestMethod]
	[DataRow("open file")]
	[DataRow("open  file")]
	[DataRow("open\tfile")]
	[DataRow(" open file ")]
	public void FuzzyFilterIgnoresWhitespaceInsideTheFilter(string filter)
	{
		List<string> result = [.. TextFilter.Filter(OpenFileCandidates, filter, TextFilterType.Fuzzy)];
		CollectionAssert.AreEquivalent(OpenFileMatches, result,
			$"Whitespace in '{filter}' should not hide items that 'openfile' matches.");
	}

	[TestMethod]
	[DataRow("open file")]
	[DataRow("open\tfile")]
	public void FuzzyIsMatchTreatsInnerWhitespaceLikeNoWhitespace(string filter)
	{
		foreach (string text in OpenFileCandidates)
		{
			Assert.AreEqual(TextFilter.IsMatch(text, "openfile", TextFilterType.Fuzzy), TextFilter.IsMatch(text, filter, TextFilterType.Fuzzy),
				$"Whitespace in '{filter}' should not change whether '{text}' fuzzy-matches.");
		}
	}

	[TestMethod]
	[DataRow(TextFilterMatchOptions.ByWordAny)]
	[DataRow(TextFilterMatchOptions.ByWordAll)]
	public void HalfTypedSecondOptionalGlobTokenDoesNotMatchEverything(TextFilterMatchOptions matchOptions)
	{
		Assert.IsFalse(TextFilter.IsMatch("readme.md", "*.cs file[0-", TextFilterType.Glob, matchOptions));
		Assert.IsTrue(TextFilter.IsMatch("main.cs", "*.cs file[0-", TextFilterType.Glob, matchOptions));
	}

	[TestMethod]
	public void FilterWhileTypingASecondGlobTokenNeverFlashesEveryItem()
	{
		List<string> items = ["main.cs", "readme.md", "file1.txt", "logo.png"];
		string[] keystrokes = ["*.cs", "*.cs file[", "*.cs file[0", "*.cs file[0-", "*.cs file[0-9"];
		foreach (string filter in keystrokes)
		{
			CollectionAssert.AreEqual(new List<string> { "main.cs" }, TextFilter.Filter(items, filter).ToList(), $"Filter '{filter}'");
		}
	}

	[TestMethod]
	public void OnlyUnparseableOptionalGlobTokenStillMatchesEverything()
	{
		Assert.IsTrue(TextFilter.IsMatch("readme.md", "file[0-", TextFilterType.Glob));
		Assert.IsTrue(TextFilter.IsMatch("readme.md", "file[0- +readme*", TextFilterType.Glob));
		Assert.IsFalse(TextFilter.IsMatch("readme.md", "file[0- -readme*", TextFilterType.Glob));
	}

	[TestMethod]
	[DataRow(TextFilterType.Glob, "*.cs")]
	[DataRow(TextFilterType.Regex, "\\.cs$")]
	public void FilterTakeStopsReadingOnceEnoughGlobOrRegexItemsMatch(TextFilterType filterType, string filter)
	{
		IEnumerable<string> items = Enumerable.Range(0, 10_000).Select(i => $"File{i}.cs");
		int calls = 0;
		string CountingKey(string s)
		{
			calls++;
			return s;
		}

		List<string> page = [.. TextFilter.Filter(items, CountingKey, filter, filterType).Take(10)];

		CollectionAssert.AreEqual(items.Take(10).ToList(), page);
		Assert.AreEqual(10, calls, "Only the items needed for the first page should be matched.");
	}

	[TestMethod]
	public void FilterGlobFirstDoesNotReadPastTheFirstMatch()
	{
		// Stands in for an endless or streaming source: reading past the first page fails the test
		// rather than hanging it.
		static IEnumerable<string> StreamingLines()
		{
			for (int i = 0; i < 1_000; i++)
			{
				yield return i % 3 == 2 ? $"line{i}.log" : $"line{i}.txt";
			}

			throw new InvalidOperationException("Filter read the whole source before yielding its first match.");
		}

		Assert.AreEqual("line2.log", TextFilter.Filter(StreamingLines(), "*.log").First());
	}

	[TestMethod]
	[DataRow(TextFilterType.Glob, "b* a*")]
	[DataRow(TextFilterType.Regex, "^(b|a)")]
	public void FilterGlobOrRegexKeepsInputOrder(TextFilterType filterType, string filter)
	{
		List<string> strings = ["banana", "cherry", "apple", "blueberry", "avocado"];
		List<string> result = [.. TextFilter.Filter(strings, filter, filterType)];
		CollectionAssert.AreEqual(new List<string> { "banana", "apple", "blueberry", "avocado" }, result);
	}

	[TestMethod]
	public void FilterFuzzyStillSortsByDescendingScore()
	{
		List<string> strings = ["hello world", "yellow", "hello", "help"];
		List<string> result = [.. TextFilter.Filter(strings, "hello", TextFilterType.Fuzzy)];
		static int ScoreOf(string s)
		{
			TextFilter.IsMatch(s, "hello", out int score, TextFilterType.Fuzzy);
			return score;
		}

		List<int> scores = [.. result.Select(ScoreOf)];
		CollectionAssert.AreEqual(scores.OrderByDescending(s => s).ToList(), scores);
		Assert.IsNotEmpty(result);
	}

	[TestMethod]
	[DataRow("foo bar", "foo bar")]
	[DataRow("my file.txt", "my file.txt")]
	[DataRow("my file.txt", "  my file.txt  ")]
	[DataRow("my file.txt", "my *.txt")]
	public void GlobByWholeStringMatchesTextContainingASpace(string text, string filter)
	{
		Assert.IsTrue(TextFilter.IsMatch(text, filter, TextFilterType.Glob, TextFilterMatchOptions.ByWholeString));
	}

	[TestMethod]
	public void GlobByWholeStringWithASpaceStillNeedsTheWholeTextToMatch()
	{
		Assert.IsFalse(TextFilter.IsMatch("foo bar baz", "foo bar", TextFilterType.Glob, TextFilterMatchOptions.ByWholeString));
		Assert.IsFalse(TextFilter.IsMatch("foo  bar", "foo bar", TextFilterType.Glob, TextFilterMatchOptions.ByWholeString));
		Assert.IsFalse(TextFilter.IsMatch("Foo bar", "foo bar", TextFilterType.Glob, TextFilterMatchOptions.ByWholeString));
		Assert.IsTrue(TextFilter.IsMatch("Foo Bar", "foo bar", TextFilterType.Glob, TextFilterMatchOptions.ByWholeString, TextFilterCaseSensitivity.CaseInsensitive));
	}

	[TestMethod]
	public void GlobByWholeStringKeepsMultiplePatternsAndPrefixedTokens()
	{
		// #113: each pattern is still tried on its own.
		Assert.IsTrue(TextFilter.IsMatch("a.png", "*.jpg *.png", TextFilterType.Glob, TextFilterMatchOptions.ByWholeString));
		Assert.IsFalse(TextFilter.IsMatch("a.gif", "*.jpg *.png", TextFilterType.Glob, TextFilterMatchOptions.ByWholeString));

		// A filter with an excluded or required token is not tried whole, so those tokens behave as before.
		Assert.IsFalse(TextFilter.IsMatch("a.png", "*.png -a.*", TextFilterType.Glob, TextFilterMatchOptions.ByWholeString));
		Assert.IsTrue(TextFilter.IsMatch("b.png", "*.png -a.*", TextFilterType.Glob, TextFilterMatchOptions.ByWholeString));
		Assert.IsTrue(TextFilter.IsMatch("a.png", "*.png +a.*", TextFilterType.Glob, TextFilterMatchOptions.ByWholeString));
		Assert.IsFalse(TextFilter.IsMatch("b.png", "*.png +a.*", TextFilterType.Glob, TextFilterMatchOptions.ByWholeString));
	}

	// Assemblies compiled against 1.6 or earlier bind to these exact signatures, so each must still
	// exist in the binary even though source callers now resolve to the case-sensitivity overloads.
	[TestMethod]
	[DataRow(nameof(TextFilter.Filter), new[] { typeof(IEnumerable<string>), typeof(string), typeof(TextFilterType), typeof(TextFilterMatchOptions) })]
	[DataRow(nameof(TextFilter.IsMatch), new[] { typeof(string), typeof(string), typeof(TextFilterType), typeof(TextFilterMatchOptions) })]
	[DataRow(nameof(TextFilter.DoesMatchGlob), new[] { typeof(string), typeof(string), typeof(TextFilterMatchOptions) })]
	[DataRow(nameof(TextFilter.DoesMatchRegex), new[] { typeof(string), typeof(string), typeof(TextFilterMatchOptions) })]
	[DataRow(nameof(TextFilter.AnyTokenMatchesGlobFilter), new[] { typeof(string), typeof(HashSet<string>) })]
	[DataRow(nameof(TextFilter.AllTokensMatchGlobFilter), new[] { typeof(string), typeof(HashSet<string>) })]
	public void Pre17SignatureStillExists(string methodName, Type[] parameterTypes)
	{
		Assert.IsNotNull(typeof(TextFilter).GetMethod(methodName, parameterTypes), $"{methodName}({string.Join(", ", parameterTypes.Select(t => t.Name))}) is missing");
	}

	[TestMethod]
	public void Pre17IsMatchWithScoreSignatureStillExists()
	{
		Type[] parameterTypes = [typeof(string), typeof(string), typeof(int).MakeByRefType(), typeof(TextFilterType), typeof(TextFilterMatchOptions)];
		Assert.IsNotNull(typeof(TextFilter).GetMethod(nameof(TextFilter.IsMatch), parameterTypes));
	}

	[TestMethod]
	public void Pre17GenericFilterSignatureStillExists()
	{
		Assert.IsTrue(typeof(TextFilter).GetMethods().Any(m =>
			m.Name == nameof(TextFilter.Filter)
			&& m.IsGenericMethodDefinition
			&& m.GetParameters().Length == 5
			&& m.GetParameters()[4].ParameterType == typeof(TextFilterMatchOptions)));
	}

	[TestMethod]
	public void Pre17SignaturesMatchCaseSensitively()
	{
		object?[] args = ["Hello World", "hello", TextFilterType.Glob, TextFilterMatchOptions.ByWordAny];
		Type[] parameterTypes = [typeof(string), typeof(string), typeof(TextFilterType), typeof(TextFilterMatchOptions)];
		System.Reflection.MethodInfo? isMatch = typeof(TextFilter).GetMethod(nameof(TextFilter.IsMatch), parameterTypes);
		Assert.IsNotNull(isMatch);
		Assert.IsFalse((bool)isMatch.Invoke(null, args)!);
		Assert.IsTrue((bool)isMatch.Invoke(null, ["Hello World", "Hello", TextFilterType.Glob, TextFilterMatchOptions.ByWordAny])!);
	}

	[TestMethod]
	public void SourceCallsWithAllPre17ArgumentsStillCompileAndMatchCaseSensitively()
	{
		Assert.IsFalse(TextFilter.IsMatch("Hello World", "hello", TextFilterType.Glob, TextFilterMatchOptions.ByWordAny));
		Assert.IsTrue(TextFilter.IsMatch("Hello World", "hello", TextFilterType.Glob, TextFilterMatchOptions.ByWordAny, TextFilterCaseSensitivity.CaseInsensitive));
		Assert.IsTrue(TextFilter.AnyTokenMatchesGlobFilter("Hel*", ["Hello"]));
		Assert.IsTrue(TextFilter.AllTokensMatchGlobFilter("hel*", ["Hello"], TextFilterCaseSensitivity.CaseInsensitive));
		Assert.HasCount(1, TextFilter.Filter(["Hello", "hello"], "Hello", TextFilterType.Glob, TextFilterMatchOptions.ByWholeString).ToList());
		Assert.HasCount(1, TextFilter.Filter([(1, "Hello"), (2, "hello")], t => t.Item2, "Hello", TextFilterType.Glob, TextFilterMatchOptions.ByWholeString).ToList());
	}

	// "Café menu.pdf" with the é precomposed (NFC, as a keyboard types it) and decomposed into e plus
	// a combining acute accent (NFD, as macOS stores file names).
	private const string CafeNfc = "Caf\u00E9 menu.pdf";
	private const string CafeNfd = "Cafe\u0301 menu.pdf";

	[TestMethod]
	[DataRow(CafeNfd, "Caf\u00E9*")]
	[DataRow(CafeNfd, "*\u00E9*")]
	[DataRow(CafeNfd, "Caf[\u00E9\u00E8]*")]
	[DataRow(CafeNfd, "Caf?*")]
	[DataRow(CafeNfc, "Cafe\u0301*")]
	[DataRow(CafeNfc, "*e\u0301*")]
	[DataRow(CafeNfc, "Caf[e\u0301e\u0300]*")]
	public void GlobMatchesTextInTheOtherUnicodeNormalForm(string text, string filter)
	{
		Assert.IsTrue(TextFilter.IsMatch(text, filter, TextFilterType.Glob, TextFilterMatchOptions.ByWholeString));
		Assert.IsTrue(TextFilter.IsMatch(text, filter, TextFilterType.Glob, TextFilterMatchOptions.ByWholeString, TextFilterCaseSensitivity.CaseInsensitive));
		Assert.IsTrue(TextFilter.IsMatch(text, filter));
	}

	[TestMethod]
	[DataRow(CafeNfd, "Caf\u00E9", TextFilterCaseSensitivity.CaseSensitive)]
	[DataRow(CafeNfd, "caf\u00E9", TextFilterCaseSensitivity.CaseInsensitive)]
	[DataRow(CafeNfc, "Cafe\u0301", TextFilterCaseSensitivity.CaseSensitive)]
	[DataRow(CafeNfc, "CAFE\u0301", TextFilterCaseSensitivity.CaseInsensitive)]
	[DataRow(CafeNfd, "^Caf[\u00E9\u00E8] menu", TextFilterCaseSensitivity.CaseSensitive)]
	public void RegexMatchesTextInTheOtherUnicodeNormalForm(string text, string filter, TextFilterCaseSensitivity caseSensitivity)
	{
		Assert.IsTrue(TextFilter.IsMatch(text, filter, TextFilterType.Regex, TextFilterMatchOptions.ByWordAny, caseSensitivity));
		Assert.IsTrue(TextFilter.IsMatch(text, filter, TextFilterType.Regex, TextFilterMatchOptions.ByWholeString, caseSensitivity));
	}

	[TestMethod]
	public void GlobFilterOverMixedNormalFormsReturnsWhatFuzzyReturns()
	{
		string[] items = [CafeNfc, CafeNfd];

		CollectionAssert.AreEqual(items, TextFilter.Filter(items, "Caf\u00E9", TextFilterType.Fuzzy).ToArray());
		CollectionAssert.AreEqual(items, TextFilter.Filter(items, "Caf\u00E9*").ToArray());
		CollectionAssert.AreEqual(items, TextFilter.Filter(items, "Caf\u00E9", TextFilterType.Regex).ToArray());
	}

	[TestMethod]
	public void NormalizationReturnsNfcTextAsIs()
	{
		const string ascii = "readme.md";
		Assert.AreSame(ascii, TextFilter.ToNormalizationFormC(ascii));
		Assert.AreSame(CafeNfc, TextFilter.ToNormalizationFormC(CafeNfc));
		Assert.AreEqual(CafeNfc, TextFilter.ToNormalizationFormC(CafeNfd));
	}

	[TestMethod]
	public void TextThatCannotBeNormalizedIsStillMatched()
	{
		const string loneSurrogate = "a\uD800b";
		Assert.AreSame(loneSurrogate, TextFilter.ToNormalizationFormC(loneSurrogate));
		Assert.IsTrue(TextFilter.IsMatch(loneSurrogate, "a*", TextFilterType.Glob, TextFilterMatchOptions.ByWholeString));
		Assert.IsTrue(TextFilter.IsMatch(loneSurrogate, "^a", TextFilterType.Regex));
	}

	private static readonly string[] PrefixedItems = ["+page.svelte", "-draft.md", "!important.txt", "^notes.md", "readme.md"];

	[TestMethod]
	[DataRow(@"\+page.svelte", "+page.svelte")]
	[DataRow(@"\-draft.md", "-draft.md")]
	[DataRow(@"\!important.txt", "!important.txt")]
	[DataRow(@"\^notes.md", "^notes.md")]
	[DataRow(@"\+page*", "+page.svelte")]
	[DataRow(@"[+]page.svelte", "+page.svelte")]
	public void EscapedLeadingPrefixMatchesItLiterally(string filter, string expected)
	{
		CollectionAssert.AreEqual(new[] { expected }, TextFilter.Filter(PrefixedItems, filter).ToArray());
		Assert.IsTrue(TextFilter.IsMatch(expected, filter));
	}

	[TestMethod]
	[DataRow(@"+\+page*", "+page.svelte")]
	[DataRow(@"+\!important*", "!important.txt")]
	public void EscapedPrefixAfterRequiredPrefixIsARequiredLiteral(string filter, string expected)
	{
		CollectionAssert.AreEqual(new[] { expected }, TextFilter.Filter(PrefixedItems, filter).ToArray());
	}

	[TestMethod]
	[DataRow(@"-\-draft*", "-draft.md")]
	[DataRow(@"!\^notes*", "^notes.md")]
	public void EscapedPrefixAfterExcludedPrefixIsAnExcludedLiteral(string filter, string excluded)
	{
		CollectionAssert.AreEqual(PrefixedItems.Where(item => item != excluded).ToArray(), TextFilter.Filter(PrefixedItems, filter).ToArray());
	}

	[TestMethod]
	[DataRow(@"\+my page", "+my page")]
	[DataRow(@"\-my page", "-my page")]
	[DataRow(@"\!my page", "!my page")]
	[DataRow(@"\^my page", "^my page")]
	[DataRow(@"my \+page", "my +page")]
	[DataRow(@"\+my  \-page*", "+my  -page.md")]
	public void EscapedLeadingPrefixMatchesItLiterallyInAWholeStringFilterWithASpace(string filter, string expected)
	{
		// The whole-filter glob tried under ByWholeString kept the backslash, which it read as a
		// separator, so an escaped prefix stopped working once the filter had a space in it (#216).
		foreach (TextFilterCaseSensitivity caseSensitivity in new[] { TextFilterCaseSensitivity.CaseSensitive, TextFilterCaseSensitivity.CaseInsensitive })
		{
			Assert.IsTrue(TextFilter.IsMatch(expected, filter, TextFilterType.Glob, TextFilterMatchOptions.ByWholeString, caseSensitivity), $"{filter} should match {expected} ({caseSensitivity})");
		}

		string[] items = ["+my page", "-my page", "!my page", "^my page", "my +page", "+my  -page.md", "my page"];
		CollectionAssert.AreEqual(new[] { expected }, TextFilter.Filter(items, filter, TextFilterType.Glob, TextFilterMatchOptions.ByWholeString).ToArray());
	}

	[TestMethod]
	public void UnescapedPrefixesInAWholeStringFilterWithASpaceStillMeanRequiredAndExcluded()
	{
		string[] items = ["my page", "my", "page", "+my page"];
		CollectionAssert.AreEqual(new List<string> { "my" }, TextFilter.Filter(items, "+my -page", TextFilterType.Glob, TextFilterMatchOptions.ByWholeString).ToList());
		CollectionAssert.AreEqual(new List<string> { "my page", "my", "+my page" }, TextFilter.Filter(items, "-page", TextFilterType.Glob, TextFilterMatchOptions.ByWholeString).ToList());
	}

	[TestMethod]
	public void UnescapedPrefixesStillMeanRequiredAndExcluded()
	{
		string[] onlyReadme = [.. PrefixedItems.Where(item => item == "readme.md")];
		string[] allButPage = [.. PrefixedItems.Where(item => item != "+page.svelte")];
		string[] allButReadme = [.. PrefixedItems.Where(item => item != "readme.md")];

		CollectionAssert.AreEqual(onlyReadme, TextFilter.Filter(PrefixedItems, "+readme*").ToArray());
		CollectionAssert.AreEqual(allButPage, TextFilter.Filter(PrefixedItems, "-+*").ToArray());
		CollectionAssert.AreEqual(allButReadme, TextFilter.Filter(PrefixedItems, "!readme*").ToArray());
		CollectionAssert.AreEqual(allButReadme, TextFilter.Filter(PrefixedItems, "^readme*").ToArray());
	}

	[TestMethod]
	public void BackslashBeforeAnOrdinaryCharacterIsStillAPathSeparator()
	{
		Assert.IsTrue(TextFilter.IsMatch(@"src\main.cs", @"src\main.cs", TextFilterType.Glob, TextFilterMatchOptions.ByWholeString));
		// Since #175 the backslash is its own separator, so it no longer stands in for a slash.
		Assert.IsFalse(TextFilter.IsMatch("src/main.cs", @"src\main.cs", TextFilterType.Glob, TextFilterMatchOptions.ByWholeString));
		Assert.IsTrue(TextFilter.IsMatch(@"\server", @"\server", TextFilterType.Glob, TextFilterMatchOptions.ByWholeString));
	}
}
