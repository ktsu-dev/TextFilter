// Copyright (c) 2023-2026 ktsu-dev contributors

namespace ktsu.TextFilter.Test;

using System;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// A glob <see cref="TextFilter.Filter(IEnumerable{string}, string, TextFilterType, TextFilterMatchOptions, TextFilterCaseSensitivity)"/>
/// parses its filter once per call, not once per item (#190).
/// </summary>
[TestClass]
public sealed class GlobFilterAllocationTests
{
	private const int ItemCount = 20_000;

	// Before #190 a glob Filter re-parsed the filter for every item and allocated about 2.4 KB per item for
	// "*.cs"; splitting and masking the item's own words takes about 300 B. The bound sits between the two,
	// so it fails on a per-item filter parse while leaving room for runtime differences.
	private const double MaxBytesPerItem = 1_000;

	private static readonly string[] Items = [.. Enumerable.Range(0, ItemCount).Select(i => $"src/Module{i % 10}/File{i}.cs some description text")];

	[TestMethod]
	[DataRow("*.cs")]
	[DataRow("*.cs -*Test* +src*")]
	public void GlobFilterDoesNotReparseTheFilterForEveryItem(string filter)
	{
		// Warm up: JIT, the glob cache and any lazily built statics are paid once, outside the measurement.
		_ = TextFilter.Filter(Items.Take(100), filter).Count();

		long before = GC.GetAllocatedBytesForCurrentThread();
		int matched = TextFilter.Filter(Items, filter).Count();
		long allocated = GC.GetAllocatedBytesForCurrentThread() - before;

		Assert.AreEqual(ItemCount, matched);
		double perItem = (double)allocated / ItemCount;
		Assert.IsLessThan(MaxBytesPerItem, perItem, $"A glob Filter allocated {perItem:F0} B per item for \"{filter}\".");
	}

	[TestMethod]
	[DataRow(TextFilterMatchOptions.ByWordAny)]
	[DataRow(TextFilterMatchOptions.ByWordAll)]
	[DataRow(TextFilterMatchOptions.ByWholeString)]
	public void GlobFilterSelectsWhatDoesMatchGlobSelects(TextFilterMatchOptions options)
	{
		string[] items = ["src/a.cs", "src/a.cs notes", "lib/b.txt", "+page.svelte", "my file.txt", "Test.cs", "", "a/b/c.cs"];
		string[] filters = ["*.cs", "*.cs *.txt", "+src* *.cs", "-*.txt", "\\+page*", "my file*", "file[0-", "*.cs file[0-", "+file[0-", "-file[0-", "**/c.cs", "*.CS"];

		foreach (TextFilterCaseSensitivity sensitivity in new[] { TextFilterCaseSensitivity.CaseSensitive, TextFilterCaseSensitivity.CaseInsensitive })
		{
			foreach (string filter in filters)
			{
				string[] expected = [.. items.Where(item => TextFilter.DoesMatchGlob(item, filter, options, sensitivity))];
				string[] actual = [.. TextFilter.Filter(items, filter, TextFilterType.Glob, options, sensitivity)];
				Assert.AreSequenceEqual(expected, actual, $"filter \"{filter}\", {options}, {sensitivity}");
			}
		}
	}
}
