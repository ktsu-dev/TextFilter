// Copyright (c) 2023-2026 ktsu-dev contributors

namespace ktsu.TextFilter.Test;

using System.Diagnostics;
using System.Text;

using DotNet.Globbing;

/// <summary>
/// Glob matching runs in time proportional to the pattern times the text, so a pattern with many
/// stars that fails near the end cannot freeze the caller (ktsu-dev/TextFilter#131).
/// </summary>
[TestClass]
public class GlobBacktrackingTests
{
	private static readonly string DashLine = new('-', 80);

	[TestMethod]
	[DataRow("*-*-*-*-*-*x")]
	[DataRow("*-*-*-*-*-*-*x")]
	[DataRow("*-*-*-*-*-*-*-*x")]
	public void ManyStarsAgainstADashLineFailFast(string pattern)
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		bool matched = TextFilter.IsMatch(DashLine, pattern, TextFilterType.Glob);
		stopwatch.Stop();

		Assert.IsFalse(matched);
		Assert.IsLessThan(500, stopwatch.ElapsedMilliseconds, $"'{pattern}' took {stopwatch.ElapsedMilliseconds} ms");
	}

	[TestMethod]
	public void ManyStarsAgainstARepeatedLetterFailFast()
	{
		string text = new('a', 40);
		string pattern = string.Concat(Enumerable.Repeat("*a", 12)) + "*b";

		Stopwatch stopwatch = Stopwatch.StartNew();
		bool matched = TextFilter.IsMatch(text, pattern, TextFilterType.Glob);
		stopwatch.Stop();

		Assert.IsFalse(matched);
		Assert.IsLessThan(500, stopwatch.ElapsedMilliseconds, $"took {stopwatch.ElapsedMilliseconds} ms");
	}

	[TestMethod]
	public void ManyStarsStillMatchWhenTheTailIsThere() =>
		Assert.IsTrue(TextFilter.IsMatch(DashLine + "x", "*-*-*-*-*-*-*-*x", TextFilterType.Glob));

	// The linear matcher must agree with DotNet.Glob on everything DotNet.Glob answers quickly, at both
	// case sensitivities: literals, ?, *, character lists, letter and number ranges, and their negations.
	[TestMethod]
	[DataRow(false)]
	[DataRow(true)]
	public void AgreesWithDotNetGlobOnRandomPatterns(bool caseInsensitive)
	{
		GlobOptions options = new() { Evaluation = { CaseInsensitive = caseInsensitive } };
		string[] pieces = ["a", "b", "A", "B", "1", "-", ".", "?", "*", "[ab]", "[!a]", "[a-c]", "[!B-C]", "[0-5]", "[!1-2]", "ab", "Ba"];
		const string textAlphabet = "abAB1-.c3";
		Random random = new(131);
		StringBuilder pattern = new();
		StringBuilder text = new();

		for (int i = 0; i < 20000; i++)
		{
			pattern.Clear();
			int pieceCount = random.Next(1, 7);
			for (int p = 0; p < pieceCount; p++)
			{
				string piece = pieces[random.Next(pieces.Length)];
				// Keep stars single: a doubled star is DotNet.Glob's directory wildcard, which TextFilter
				// never hands to the matcher (CollapseJoinedGlobStars and ExpandGlobStarSegments remove it).
				if (piece == "*" && pattern.Length > 0 && pattern[^1] == '*')
				{
					continue;
				}

				pattern.Append(piece);
			}

			text.Clear();
			int textLength = random.Next(0, 9);
			for (int c = 0; c < textLength; c++)
			{
				text.Append(textAlphabet[random.Next(textAlphabet.Length)]);
			}

			Glob glob = Glob.Parse(pattern.ToString(), options);
			LinearGlobMatcher matcher = LinearGlobMatcher.Create(glob, options, SupplementaryCharacterMap.Empty);
			Assert.AreEqual(glob.IsMatch(text.ToString()), matcher.IsMatch(text.ToString()),
				$"pattern '{pattern}' text '{text}' caseInsensitive={caseInsensitive}");
		}
	}
}
