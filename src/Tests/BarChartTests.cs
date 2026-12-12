// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using TUnit.Assertions.Extensions;

namespace Tests;

/// <summary>Verifies bar chart item conversion and formatting controls.</summary>
public sealed class BarChartTests
{
    /// <summary>Converted items and formatter overloads render their labels.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Render_WithConvertedItems_PreservesLabels()
    {
        const int width = 60;
        const int secondValue = 2;
        const int thirdValue = 3;
        const int itemCount = 4;
        const double maximum = 10;
        using var console = new TestConsole();
        var chart = new BarChart().Width(width).Label("Heading").LeftAlignLabel().WithMaxValue(maximum);
        _ = chart.AddItem("First", 1, Color.Red).AddItem(new BarChartItem("Second", secondValue, Color.Blue));
        _ = chart.AddItems(new[] { new BarChartItem("Third", thirdValue, Color.Green) });
        _ = chart.AddItems(new List<string> { "Fourth" }, static label => new BarChartItem(label, 1, Color.Yellow));
        _ = chart.UseValueFormatter(static (value, culture) => value.ToString("F1", culture)).ShowValues();
        chart.Culture = CultureInfo.InvariantCulture;
        console.Write(chart);
        await Assert.That(console.Output).Contains("First");
        await Assert.That(console.Output).Contains("Heading");
        _ = chart.CenterLabel().RightAlignLabel().HideValues().ShowValues(true).UseValueFormatter(static value => value.ToString(CultureInfo.InvariantCulture));
        console.Write(chart);
        await Assert.That(chart.Data.Count).IsEqualTo(itemCount);
        await Assert.That(chart.LabelAlignment).IsEqualTo(Justify.Right);
    }
}
