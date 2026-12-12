// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Text;
using Spectre.Console.Rx.Rendering;
using TUnit.Assertions.Extensions;

namespace Tests;

/// <summary>Checks widget state changes and progress rendering across terminal capabilities.</summary>
public sealed class WidgetStateCoverageTests
{
    /// <summary>Animated progress preserves its width and terminal glyph contract.</summary>
    /// <param name="colorSystem">The terminal color capability.</param>
    /// <param name="unicode">Whether Unicode bars are available.</param>
    /// <returns>A task representing the assertions.</returns>
    [Test]
    [Arguments(ColorSystem.NoColors, false)]
    [Arguments(ColorSystem.Legacy, true)]
    [Arguments(ColorSystem.TrueColor, true)]
    public async Task IndeterminateProgress_UsesTerminalCapabilities(ColorSystem colorSystem, bool unicode)
    {
        const int width = 40;
        using var console = new TestConsole();
        console.Profile.Capabilities.ColorSystem = colorSystem;
        console.Profile.Capabilities.Unicode = unicode;
        var bar = new ProgressBar { IsIndeterminate = true, Width = width };
        var options = RenderOptions.Create(console);
        var segments = new List<Segment>(((IRenderable)bar).Render(options, width));
        var totalWidth = 0;
        var colors = new HashSet<Color>();
        foreach (var segment in segments)
        {
            totalWidth += segment.CellCount();
            _ = colors.Add(segment.Style.Foreground);
        }

        await Assert.That(totalWidth).IsEqualTo(width);
        await Assert.That(GetText(segments).Contains(unicode ? '━' : '-')).IsTrue();
        await Assert.That(((IRenderable)bar).Measure(options, width).Max).IsEqualTo(width);
        if (colorSystem == ColorSystem.TrueColor)
        {
            await Assert.That(colors.Count > 1).IsTrue();
        }
        else
        {
            await Assert.That(GetText(segments).Contains(' ')).IsTrue();
        }
    }

    /// <summary>Formatting and completed state determine the value text and bar style.</summary>
    /// <returns>A task representing the assertions.</returns>
    [Test]
    public async Task ProgressValue_ClampsAndFormatsUsingCulture()
    {
        const int width = 10;
        const double maximum = 100;
        using var console = new TestConsole();
        var bar = new ProgressBar
        {
            Value = maximum + 1,
            MaxValue = maximum,
            ShowValue = true,
            Culture = CultureInfo.GetCultureInfo("fr-FR"),
            ValueFormatter = static (value, culture) => value.ToString("F1", culture),
        };
        var options = RenderOptions.Create(console);
        var finished = new List<Segment>(((IRenderable)bar).Render(options, width));
        await Assert.That(GetText(finished)).IsEqualTo("━━━━ 100,0");
        await Assert.That(finished[0].Style).IsEqualTo(bar.FinishedStyle);
        bar.Value = 0;
        var empty = new List<Segment>(((IRenderable)bar).Render(options, 1));
        await Assert.That(GetText(empty)).IsEqualTo("0,0");
        await Assert.That(empty[0].Style).IsEqualTo(bar.CompletedStyle);
    }

    /// <summary>Calendar property updates invalidate a previously rendered month.</summary>
    /// <returns>A task representing the assertions.</returns>
    [Test]
    public async Task CalendarChanges_RebuildRenderedMonth()
    {
        const int year = 2026;
        const int december = 12;
        const int day = 12;
        using var console = new TestConsole();
        var calendar = new Spectre.Console.Rx.Calendar(year, 1);
        console.Write(calendar);
        var initialLength = console.Output.Length;
        calendar.Year = year;
        calendar.Month = december;
        calendar.Day = day;
        calendar.Culture = CultureInfo.InvariantCulture;
        calendar.Border = TableBorder.Rounded;
        calendar.UseSafeBorder = false;
        calendar.BorderStyle = new Style(Color.Red);
        _ = calendar.HeaderStyle(null).HighlightStyle(null).HideHeader();
        console.Write(calendar);
        await Assert.That(console.Output[initialLength..].Contains("December", StringComparison.Ordinal)).IsFalse();
        await Assert.That(calendar.Border).IsSameReferenceAs(TableBorder.Rounded);
        await Assert.That(calendar.UseSafeBorder).IsFalse();
        await Assert.That(calendar.BorderStyle!.Value.Foreground).IsEqualTo(Color.Red);
        _ = calendar.ShowHeader().AddCalendarEvent(year, december, day);
        calendar.CalendarEvents.Add(new(year, december, day + 1));
        console.Write(calendar);
        await Assert.That(console.Output).Contains("December");
        await Assert.That(console.Output).Contains("12*");
        await Assert.That(calendar.HeaderStyle).IsEqualTo(Style.Plain);
        await Assert.That(calendar.HighlightStyle).IsEqualTo(Style.Plain);
        _ = calendar.RemoveCalendarEvent(year, december, day);
        await Assert.That(calendar.CalendarEvents.Count).IsEqualTo(1);
    }

    /// <summary>Paragraph wrapping retains styled text when a long word begins after existing content.</summary>
    /// <returns>A task representing the assertions.</returns>
    [Test]
    public async Task ParagraphWrap_PreservesLongWordsAndExplicitLines()
    {
        const int width = 4;
        using var console = new TestConsole();
        var options = RenderOptions.Create(console);
        var paragraph = new Paragraph("a ").Append("abcdefgh", new Style(Color.Red)).Append("\nz");
        var rendered = GetText(((IRenderable)paragraph).Render(options, width));
        await Assert.That(rendered.Replace("\n", string.Empty, StringComparison.Ordinal)).IsEqualTo("a abcdefghz");
        await Assert.That(GetText(((IRenderable)paragraph).Render(options, 0))).IsEmpty();
        await Assert.That(GetText(((IRenderable)paragraph).Render(options with { SingleLine = true }, width))).IsEqualTo("a abcdefgh");
    }

    /// <summary>Grids reject oversized rows and rows retain items appended internally.</summary>
    /// <returns>A task representing the assertions.</returns>
    [Test]
    public async Task GridRows_ValidateAndPreserveCells()
    {
        var grid = new Grid().AddColumn();
        await Assert.That(() => grid.AddRow(new Text("a"), new Text("b"))).Throws<InvalidOperationException>();
        var row = new GridRow([]);
        var text = new Text("cell");
        row.Add(text);
        await Assert.That(row[0]).IsSameReferenceAs(text);
        await Assert.That(() => row.Add(null!)).Throws<ArgumentNullException>();
    }

    /// <summary>Empty and narrow columns measure within the available console space.</summary>
    /// <returns>A task representing the assertions.</returns>
    [Test]
    public async Task ColumnsMeasure_HandlesNoAvailableColumns()
    {
        using var console = new TestConsole();
        var options = RenderOptions.Create(console);
        await Assert.That(((IRenderable)new Columns((IRenderable[])[])).Measure(options, 0).Max).IsEqualTo(0);
        const int width = 8;
        IRenderable columns = new Columns(new Text("aa"), new Text("bb"), new Text("cc"), new Text("dd"), new Text("ee"));
        await Assert.That(columns.Measure(options, width).Max <= width).IsTrue();
        await Assert.That(GetText(columns.Render(options, width))).Contains("ee");
    }

    /// <summary>Table headers and footers reject spanning cells while body rows accept them.</summary>
    /// <returns>A task representing the assertions.</returns>
    [Test]
    public async Task TableRows_RejectHeaderAndFooterSpans()
    {
        const int span = 2;
        const string content = "table cell";
        TableCell cell = content;
        _ = cell.Span(span);
        await Assert.That(() => TableRow.Header([cell])).Throws<InvalidOperationException>();
        await Assert.That(() => TableRow.Footer([cell])).Throws<InvalidOperationException>();
        var row = new TableRow([]);
        row.Add(cell);
        await Assert.That(row[0]).IsSameReferenceAs(cell);
        using var console = new TestConsole();
        var options = RenderOptions.Create(console);
        const int width = 20;
        await Assert.That(((IRenderable)cell).Measure(options, width).Max).IsEqualTo(content.Length);
        await Assert.That(GetText(((IRenderable)cell).Render(options, width))).IsEqualTo(content);
    }

    /// <summary>Custom chart items are copied into the chart's own data model.</summary>
    /// <returns>A task representing the assertions.</returns>
    [Test]
    public async Task Charts_CopyCustomItemContracts()
    {
        const int width = 20;
        var item = new CustomChartItem();
        var bar = new BarChart().Width(width).AddItem(item);
        var breakdown = new BreakdownChart().Width(width).AddItem(item);
        await Assert.That(bar.Data[0].Label).IsEqualTo(item.Label);
        await Assert.That(bar.Data[0].Value).IsEqualTo(item.Value);
        await Assert.That(bar.Data[0].Color).IsEqualTo(item.Color);
        await Assert.That(breakdown.Data[0].Label).IsEqualTo(item.Label);
        await Assert.That(breakdown.Data[0].Value).IsEqualTo(item.Value);
        await Assert.That(breakdown.Data[0].Color).IsEqualTo(item.Color);
        using var console = new TestConsole();
        var options = RenderOptions.Create(console);
        await Assert.That(((IRenderable)bar).Measure(options, width).Max).IsEqualTo(width);
        await Assert.That(((IRenderable)breakdown).Measure(options, width).Max).IsEqualTo(width);
    }

    /// <summary>Collects the visible text of rendered segments.</summary>
    /// <param name="segments">The rendered segments.</param>
    /// <returns>The concatenated segment text.</returns>
    private static string GetText(IEnumerable<Segment> segments)
    {
        var result = new StringBuilder();
        foreach (var segment in segments)
        {
            _ = result.Append(segment.Text);
        }

        return result.ToString();
    }

    /// <summary>An application-owned item shared by both chart contracts.</summary>
    private sealed class CustomChartItem : IBarChartItem, IBreakdownChartItem
    {
        /// <inheritdoc/>
        public string Label => "custom";

        /// <inheritdoc/>
        public double Value => 1;

        /// <inheritdoc/>
        public Color Color => Color.Red;

        /// <inheritdoc/>
        Color? IBarChartItem.Color => Color;
    }
}
