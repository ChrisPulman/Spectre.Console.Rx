// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections;
using Spectre.Console.Rx.Rendering;
using TUnit.Assertions.Extensions;

namespace Tests;

/// <summary>Verifies widget edge cases and fluent state contracts.</summary>
public sealed class WidgetResidualCoverageTests
{
    /// <summary>Incomplete column rows preserve every item after column count reduction.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task Columns_KeepIncompleteRows()
    {
        const int width = 30;
        using var console = new TestConsole();
        var columns = new Columns(new Text("aaaaa"), new Text("bbbbb"), new Text("ccccc"), new Text("ddddd"), new Text("eeeee"), new Text("fffff"), new Text("ggggg"));
        var rendered = new List<Segment>(((IRenderable)columns).Render(RenderOptions.Create(console), width));
        var text = string.Concat(rendered.ConvertAll(static segment => segment.Text));
        await Assert.That(text).Contains("ggggg");
        await Assert.That(text).Contains("aaaaa");
    }

    /// <summary>Padding updates preserve the other sides and overflow helpers select their strategy.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task FluentHelpers_PreservePaddingAndSelectOverflow()
    {
        const int top = 2;
        const int bottom = 3;
        var panel = new Panel("content").Padding(1, 0, 1, 0);
        await Assert.That(panel.PadTop(top)).IsSameReferenceAs(panel);
        await Assert.That(panel.PadBottom(bottom)).IsSameReferenceAs(panel);
        await Assert.That(panel.Padding!.Value.Top).IsEqualTo(top);
        await Assert.That(panel.Padding.Value.Bottom).IsEqualTo(bottom);
        await Assert.That(panel.Padding.Value.Left).IsEqualTo(1);
        var paragraph = new Paragraph("content");
        await Assert.That(paragraph.Fold()).IsSameReferenceAs(paragraph);
        await Assert.That(paragraph.Overflow).IsEqualTo(Overflow.Fold);
        _ = paragraph.Crop();
        await Assert.That(paragraph.Overflow).IsEqualTo(Overflow.Crop);
        _ = paragraph.Ellipsis();
        await Assert.That(paragraph.Overflow).IsEqualTo(Overflow.Ellipsis);
        await Assert.That(static () => PaddableExtensions.PadTop<Panel>(null!, top)).Throws<ArgumentNullException>();
        await Assert.That(static () => PaddableExtensions.PadBottom<Panel>(null!, bottom)).Throws<ArgumentNullException>();
        await Assert.That(static () => OverflowableExtensions.Fold<Paragraph>(null!)).Throws<ArgumentNullException>();
        await Assert.That(static () => OverflowableExtensions.Crop<Paragraph>(null!)).Throws<ArgumentNullException>();
        await Assert.That(static () => OverflowableExtensions.Ellipsis<Paragraph>(null!)).Throws<ArgumentNullException>();
    }

    /// <summary>Segments already fitting their width keep their identity.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task FittingSegments_AreRetained()
    {
        var segment = new Segment("fit", new Style(Color.Red));
        await Assert.That(Segment.SplitOverflow(segment, Overflow.Crop, segment.Text.Length)[0]).IsSameReferenceAs(segment);
        await Assert.That(Segment.Truncate(segment, segment.Text.Length)).IsSameReferenceAs(segment);
    }

    /// <summary>Headers accept style calls without changing their immutable text.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task PanelHeaders_KeepTextAndCreateAlignment()
    {
        var panel = new Panel(" ");
        _ = panel.HeaderAlignment(Justify.Right);
        await Assert.That(panel.Header!.Text).IsEmpty();
        await Assert.That(panel.Header.Justification).IsEqualTo(Justify.Right);
        await Assert.That(typeof(PanelHeader).GetMethod("SetStyle", [typeof(Style?)])!.Invoke(panel.Header, [null])).IsSameReferenceAs(panel.Header);
        await Assert.That(typeof(PanelHeader).GetMethod("SetStyle", [typeof(string)])!.Invoke(panel.Header, ["red"])).IsSameReferenceAs(panel.Header);
        using var console = new TestConsole();
        console.Write(panel);
        await Assert.That(console.Output.Contains(' ')).IsTrue();
    }

    /// <summary>Invalid vertical alignment rejects rendering and control codes have zero width.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task AlignmentAndControlCode_EnforceContracts()
    {
        const int width = 10;
        const int height = 3;
        using var console = new TestConsole();
        var options = RenderOptions.Create(console);
        IRenderable align = Align.Left(new Text("x"), (VerticalAlignment)int.MaxValue).Height(height);
        await Assert.That(() => new List<Segment>(align.Render(options, width))).Throws<NotSupportedException>();
        IRenderable control = new ControlCode("\u001b[0m");
        await Assert.That(control.Measure(options, width).Min).IsEqualTo(0);
        await Assert.That(control.Measure(options, width).Max).IsEqualTo(0);
    }

    /// <summary>Internal table guards yield a visible fallback for impossible geometry.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task TableGeometry_RejectsImpossibleWidths()
    {
        const int width = 10;
        using var console = new TestConsole();
        var options = RenderOptions.Create(console);
        var table = new Table().AddColumn("header");
        var context = new TableRendererContext(table, options, [], 0, width);
        await Assert.That(TableRenderer.Render(context, [1])[0].Text).IsEqualTo("…");
        var row = new TableRow([new Text("cell")]);
        var enumerator = ((IEnumerable)row).GetEnumerator();
        await Assert.That(enumerator.MoveNext()).IsTrue();
        await Assert.That(enumerator.Current).IsSameReferenceAs(row[0]);
        using var divisions = LayoutSplitter.Null.Divide(new(0, 0, width, width), [new Layout()]).GetEnumerator();
        await Assert.That(divisions.MoveNext()).IsFalse();
    }

    /// <summary>Chart tags can omit numeric values while preserving literal markup characters.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task BreakdownTags_OmitValues()
    {
        const int width = 40;
        using var console = new TestConsole();
        var tags = new BreakdownTags([new BreakdownChartItem("[label]", 1, Color.Red)]) { ShowTagValues = false };
        console.Write(tags);
        await Assert.That(console.Output).Contains("[label]");
        await Assert.That(console.Output).DoesNotContain("1");
        await Assert.That(((IRenderable)tags).Measure(RenderOptions.Create(console), width).Max).IsEqualTo(width);
    }
}
