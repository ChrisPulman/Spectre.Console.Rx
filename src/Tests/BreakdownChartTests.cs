// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using TUnit.Assertions.Extensions;

namespace Tests;

/// <summary>Verifies breakdown chart tags and item conversion.</summary>
public sealed class BreakdownChartTests
{
    /// <summary>Tags and formatted percentages survive compact and full-size presentation.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Render_WithTags_PreservesItemLabels()
    {
        const int width = 60;
        const int secondValue = 2;
        const int thirdValue = 3;
        const int itemCount = 4;
        using var console = new TestConsole();
        var chart = new BreakdownChart().Width(width).AddItem("First", 1, Color.Red);
        _ = chart.AddItem(new BreakdownChartItem("Second", secondValue, Color.Blue));
        _ = chart.AddItems(new[] { new BreakdownChartItem("Third", thirdValue, Color.Green) });
        _ = chart.AddItems(new List<string> { "Fourth" }, static label => new BreakdownChartItem(label, 1, Color.Yellow));
        _ = chart.ShowTags().ShowTagValues().FullSize().WithValueColor(Color.White).ShowPercentage();
        chart.Culture = CultureInfo.InvariantCulture;
        console.Write(chart);
        await Assert.That(console.Output).Contains("First");
        _ = chart.HideTags().HideTagValues().Compact().Compact(false).ShowTags(true).ShowTagValues(true);
        _ = chart.UseValueFormatter(static (value, culture) => value.ToString("F1", culture));
        console.Write(chart);
        _ = chart.UseValueFormatter(static value => value.ToString(CultureInfo.InvariantCulture));
        chart.Expand = false;
        console.Write(chart);
        await Assert.That(chart.Data.Count).IsEqualTo(itemCount);
        await Assert.That(chart.ValueColor).IsEqualTo(Color.White);
    }
}
