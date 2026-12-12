// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Spectre.Console.Rx.Rendering;
using TUnit.Assertions.Extensions;

namespace Tests;

/// <summary>Regressions for upstream layout and renderable parity.</summary>
public sealed class RenderingParityTests
{
    /// <summary>Rounded dashed borders fall back to a solid edge when Unicode is unavailable.</summary>
    /// <param name="unicode">Whether the terminal supports Unicode.</param>
    /// <param name="topEdge">The expected top edge glyph.</param>
    /// <returns>A task that completes after checking the edge glyph.</returns>
    [Test]
    [Arguments(true, '┄')]
    [Arguments(false, '─')]
    public async Task RoundedDashedBorder_RespectsTerminalUnicodeSupport(bool unicode, char topEdge)
    {
        using var console = new TestConsole();
        console.Profile.Capabilities.Unicode = unicode;

        console.Write(new Panel("text").RoundedDashedBorder());

        await Assert.That(console.Output[1]).IsEqualTo(topEdge);
    }

    /// <summary>Removal matches both the description and the date.</summary>
    /// <returns>A task that completes after checking the remaining event.</returns>
    [Test]
    public async Task CalendarRemoval_KeepsOtherEventsOnTheSameDate()
    {
        var date = DateTime.UnixEpoch;
        var calendar = new Calendar(date)
            .AddCalendarEvent("Remove", date)
            .AddCalendarEvent("Keep", date)
            .AddCalendarEvent(date);

        _ = calendar.RemoveCalendarEvent("Remove", date).RemoveCalendarEvent(date);

        await Assert.That(calendar.CalendarEvents.Count).IsEqualTo(1);
        await Assert.That(calendar.CalendarEvents[0].Description).IsEqualTo("Keep");
    }

    /// <summary>There is no line to split when no content cells fit.</summary>
    /// <param name="width">The available width.</param>
    /// <returns>A task that completes after checking the result.</returns>
    [Test]
    [Arguments(0)]
    [Arguments(-1)]
    public async Task SegmentSplitLines_WithNoWidth_ReturnsNoLines(int width)
    {
        var lines = Segment.SplitLines([new Segment("text")], width);
        await Assert.That(lines.Count).IsEqualTo(0);
    }

    /// <summary>Border-only panels render even when their child has no available space.</summary>
    /// <param name="content">The child renderable type.</param>
    /// <returns>A task that completes after checking the output.</returns>
    [Test]
    [Arguments("table")]
    [Arguments("panel")]
    [Arguments("grid")]
    public async Task NestedPanel_WithNoContentWidth_RendersBorders(string content)
    {
        using var console = new TestConsole();
        const int borderWidth = 2;
        console.Profile.Width = borderWidth;
        IRenderable child = content switch
        {
            "table" => new Table().AddColumn("x").AddRow("y"),
            "panel" => new Panel("x"),
            _ => new Grid().AddColumn().AddRow("y"),
        };
        console.Write(new Panel(child));
        await Assert.That(console.Output.Replace("\r\n", "\n")).IsEqualTo("┌┐\n└┘\n");
    }

    /// <summary>Padding can consume all available space without breaking rendering.</summary>
    /// <param name="width">The console width.</param>
    /// <returns>A task that completes after checking rendering.</returns>
    [Test]
    [Arguments(1)]
    [Arguments(2)]
    [Arguments(3)]
    [Arguments(4)]
    public async Task Padder_WithLessWidthThanPadding_RendersWithoutException(int width)
    {
        using var console = new TestConsole();
        console.Profile.Width = width;
        const int padding = 2;
        console.Write(new Panel(new Padder(new Text("Hello"), new Padding(padding))));
        await Assert.That(console.Output).IsNotEmpty();
    }

    /// <summary>Weighted columns take the full available width in a grid.</summary>
    /// <returns>A task that completes after checking the rendered line.</returns>
    [Test]
    public async Task ProportionalGrid_UsesTheAvailableWidth()
    {
        using var console = new TestConsole();
        const int terminalWidth = 9;
        const int secondColumnWeight = 2;
        console.Profile.Width = terminalWidth;
        console.Write(new Grid()
            .AddColumns(new GridColumn().Width(new ProportionalWidth(1)), new GridColumn().Width(new ProportionalWidth(secondColumnWeight)))
            .AddRow(new Text("A"), new Text("B").RightJustified()));
        await Assert.That(console.Output.TrimEnd()).IsEqualTo("A       B");
    }

    /// <summary>An expanded grid fills the specified width and observes subsequent width changes.</summary>
    /// <returns>A task that completes after checking both renders.</returns>
    [Test]
    public async Task ExpandedGrid_WidthChanges_RebuildsAtTheNewWidth()
    {
        const int initialWidth = 16;
        const int resizedWidth = 20;
        const int columnCount = 2;
        using var first = new TestConsole();
        using var second = new TestConsole();
        var grid = new Grid().Expand().Width(initialWidth).AddColumns(columnCount).AddRow(new Text("Left"), new Text("Right").RightJustified());

        first.Write(grid);
        grid.Width = resizedWidth;
        second.Write(grid);

        await Assert.That(first.Output.TrimEnd()).IsEqualTo("Left       Right");
        await Assert.That(second.Output.TrimEnd()).IsEqualTo("Left           Right");
    }

    /// <summary>Each line of a wrapped hyperlink uses the same complete destination.</summary>
    /// <returns>A task that completes after counting the full link destinations.</returns>
    [Test]
    public async Task Grid_WrappedAutoLink_PreservesCompleteDestination()
    {
        const int terminalWidth = 10;
        const string url = "https://example.com/readme.md";
        using var console = new TestConsole().Width(terminalWidth).EmitAnsiSequences();
        console.Write(new Grid().AddColumn().AddRow($"[link]{url}[/]"));

        await Assert.That(console.Output.Split($";{url}\e\\").Length - 1).IsGreaterThan(1);
    }

    /// <summary>Weighted table cells keep their content when a wide fixed column leaves little room.</summary>
    /// <returns>A task that completes after checking the rendered cells.</returns>
    [Test]
    public async Task ProportionalTable_PreservesContentWhenFixedColumnConsumesWidth()
    {
        using var console = new TestConsole();
        const int terminalWidth = 30;
        const int fixedColumnWidth = 26;
        console.Profile.Width = terminalWidth;
        var table = new Table()
            .AddColumn(new TableColumn("Fixed").Width(fixedColumnWidth))
            .AddColumn(new TableColumn("Prop").Width(new ProportionalWidth(1)))
            .AddRow("x", "hello world");
        console.Write(table);
        await Assert.That(console.Output).Contains("Prop");
        await Assert.That(console.Output).Contains("hello");
        await Assert.That(console.Output).Contains("world");
    }

    /// <summary>A constrained table retains a visible cell for wrappable text.</summary>
    /// <returns>A task that completes after checking the folded text.</returns>
    [Test]
    public async Task TableShrink_PreservesOneCellForWrappableContent()
    {
        using var console = new TestConsole();
        const int terminalWidth = 10;
        const int fixedColumnWidth = 21;
        console.Profile.Width = terminalWidth;
        console.Write(new Table()
            .AddColumn(new TableColumn("Name").Width(fixedColumnWidth))
            .AddColumn(new TableColumn("Supercalifragilistic").NoWrap())
            .AddRow("hello", "a"));
        await Assert.That(console.Output).Contains("│ h │");
        await Assert.That(console.Output).Contains("│ o │");
    }

    /// <summary>Column weights must be finite and positive.</summary>
    /// <param name="weight">The invalid weight.</param>
    /// <returns>A task that completes after checking the exception.</returns>
    [Test]
    [Arguments(0.0)]
    [Arguments(-1.0)]
    [Arguments(double.NaN)]
    [Arguments(double.PositiveInfinity)]
    public async Task ProportionalWidth_RejectsNonpositiveOrNonfiniteWeight(double weight) =>
        await Assert.That(() => new ProportionalWidth(weight)).Throws<ArgumentOutOfRangeException>();

    /// <summary>Zero total produces no filled block in a breakdown chart.</summary>
    /// <returns>A task that completes after checking the chart output.</returns>
    [Test]
    public async Task ZeroBreakdownChart_DoesNotRenderBar()
    {
        using var console = new TestConsole();
        console.Write(new BreakdownChart().AddItem("zero", 0, Color.Red));
        await Assert.That(console.Output.Contains('█')).IsFalse();
    }

    /// <summary>The panel accounts for a header that is wider than its contents.</summary>
    /// <returns>A task that completes after checking the header.</returns>
    [Test]
    public async Task PanelHeader_WiderThanContent_IsMeasured()
    {
        using var console = new TestConsole();
        console.Write(new Panel("x").Header("A wider header"));
        await Assert.That(console.Output).Contains("A wider header");
    }

    /// <summary>Folding a wide character in a narrow column makes forward progress.</summary>
    /// <returns>A task that completes after checking the output.</returns>
    [Test]
    public async Task WideClusterFold_NarrowColumn_Completes()
    {
        using var console = new TestConsole();
        console.Profile.Width = 1;
        console.Write(new Text("界").Overflow(Overflow.Fold));
        await Assert.That(console.Output).IsNotEmpty();
    }
}
