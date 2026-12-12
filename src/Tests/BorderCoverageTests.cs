// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Spectre.Console.Rx.Rendering;
using TUnit.Assertions.Extensions;

namespace Tests;

/// <summary>Verifies the complete built-in border catalog and its fluent configuration.</summary>
public sealed class BorderCoverageTests
{
    /// <summary>All box styles supply one terminal cell for every border position.</summary>
    /// <returns>A task representing the assertions.</returns>
    [Test]
    public async Task BoxCatalog_ProvidesEveryPartAndSafeFallback()
    {
        var panel = new Panel("content");
        await VerifyBox(panel.NoBorder(), BoxBorder.None);
        await VerifyBox(panel.AsciiBorder(), BoxBorder.Ascii);
        await VerifyBox(panel.DoubleBorder(), BoxBorder.Double);
        await VerifyBox(panel.HeavyBorder(), BoxBorder.Heavy);
        await VerifyBox(panel.RoundedBorder(), BoxBorder.Rounded);
        await VerifyBox(panel.SquareBorder(), BoxBorder.Square);
        await VerifyBox(panel.HeavyHorizontalBorder(), BoxBorder.HeavyHorizontal);
        await VerifyBox(panel.HeavyVerticalBorder(), BoxBorder.HeavyVertical);
        await VerifyBox(panel.DoubleHorizontalBorder(), BoxBorder.DoubleHorizontal);
        await VerifyBox(panel.DoubleVerticalBorder(), BoxBorder.DoubleVertical);
        await VerifyBox(panel.DashedBorder(), BoxBorder.Dashed);
        await VerifyBox(panel.RoundedDashedBorder(), BoxBorder.RoundedDashed);
        await VerifyBox(panel.HeavyDashedBorder(), BoxBorder.HeavyDashed);
        await VerifyBox(panel.DottedBorder(), BoxBorder.Dotted);
        await VerifyBox(panel.RoundedDottedBorder(), BoxBorder.RoundedDotted);
        await VerifyBox(panel.HeavyDottedBorder(), BoxBorder.HeavyDotted);
        await VerifyBox(panel.DashedWideBorder(), BoxBorder.DashedWide);
        await VerifyBox(panel.RoundedDashedWideBorder(), BoxBorder.RoundedDashedWide);
        await VerifyBox(panel.HeavyDashedWideBorder(), BoxBorder.HeavyDashedWide);
        await VerifyBox(panel.NearBorder(), BoxBorder.Near);
        await VerifyBox(panel.BeveledBorder(), BoxBorder.Beveled);
        await VerifyBox(panel.McGuganHorizontalBorder(), BoxBorder.McGuganHorizontal);
        await VerifyBox(panel.McGuganVerticalBorder(), BoxBorder.McGuganVertical);
    }

    /// <summary>All table styles supply every border position and support their row construction policy.</summary>
    /// <returns>A task representing the assertions.</returns>
    [Test]
    public async Task TableCatalog_ProvidesEveryPartAndSafeFallback()
    {
        var table = new Table();
        await VerifyTable(table.NoBorder(), TableBorder.None);
        await VerifyTable(table.AsciiBorder(), TableBorder.Ascii);
        await VerifyTable(table.Ascii2Border(), TableBorder.Ascii2);
        await VerifyTable(table.AsciiDoubleHeadBorder(), TableBorder.AsciiDoubleHead);
        await VerifyTable(table.SquareBorder(), TableBorder.Square);
        await VerifyTable(table.RoundedBorder(), TableBorder.Rounded);
        await VerifyTable(table.MinimalBorder(), TableBorder.Minimal);
        await VerifyTable(table.MinimalHeavyHeadBorder(), TableBorder.MinimalHeavyHead);
        await VerifyTable(table.MinimalDoubleHeadBorder(), TableBorder.MinimalDoubleHead);
        await VerifyTable(table.SimpleBorder(), TableBorder.Simple);
        await VerifyTable(table.SimpleHeavyBorder(), TableBorder.SimpleHeavy);
        await VerifyTable(table.HorizontalBorder(), TableBorder.Horizontal);
        await VerifyTable(table.HeavyBorder(), TableBorder.Heavy);
        await VerifyTable(table.HeavyEdgeBorder(), TableBorder.HeavyEdge);
        await VerifyTable(table.HeavyHeadBorder(), TableBorder.HeavyHead);
        await VerifyTable(table.DoubleBorder(), TableBorder.Double);
        await VerifyTable(table.DoubleEdgeBorder(), TableBorder.DoubleEdge);
        await VerifyTable(table.MinimalistBorder(), TableBorder.Minimalist);
        await VerifyTable(table.MarkdownBorder(), TableBorder.Markdown);
    }

    /// <summary>Markdown header rules encode each column alignment.</summary>
    /// <returns>A task representing the assertions.</returns>
    [Test]
    public async Task MarkdownHeader_EncodesAlignment()
    {
        const int columnWidth = 3;
        IColumn[] columns = [new TableColumn("a"), new TableColumn("b").LeftAligned(), new TableColumn("c").Centered(), new TableColumn("d").RightAligned()];
        await Assert.That(TableBorder.Markdown.GetColumnRow(TablePart.HeaderSeparator, [columnWidth, columnWidth, columnWidth, columnWidth], columns)).IsEqualTo("| --- | :-- | :-: | --: |");
    }

    /// <summary>Checks the parts and fallback of a box border.</summary>
    /// <param name="panel">The panel whose border was configured.</param>
    /// <param name="border">The expected border.</param>
    /// <returns>A task representing the assertions.</returns>
    private static async Task VerifyBox(Panel panel, BoxBorder border)
    {
        await Assert.That(ReferenceEquals(panel.Border, border)).IsTrue();
        foreach (var part in Enum.GetValues<BoxBorderPart>())
        {
            await Assert.That(new Segment(border.GetPart(part)).CellCount()).IsEqualTo(1);
        }

        await Assert.That(ReferenceEquals(border.GetSafeBorder(false), border)).IsTrue();
        await Assert.That(ReferenceEquals(border.GetSafeBorder(true), border.SafeBorder ?? border)).IsTrue();
        if (border != BoxBorder.None)
        {
            await Assert.That(() => border.GetPart((BoxBorderPart)int.MaxValue)).Throws<InvalidOperationException>();
        }
    }

    /// <summary>Checks the parts, fallback, and rows of a table border.</summary>
    /// <param name="table">The table whose border was configured.</param>
    /// <param name="border">The expected border.</param>
    /// <returns>A task representing the assertions.</returns>
    private static async Task VerifyTable(Table table, TableBorder border)
    {
        const int columnWidth = 3;
        await Assert.That(ReferenceEquals(table.Border, border)).IsTrue();
        foreach (var part in Enum.GetValues<TableBorderPart>())
        {
            await Assert.That(new Segment(border.GetPart(part)).CellCount()).IsLessThanOrEqualTo(1);
        }

        await Assert.That(ReferenceEquals(border.GetSafeBorder(false), border)).IsTrue();
        await Assert.That(ReferenceEquals(border.GetSafeBorder(true), border.SafeBorder ?? border)).IsTrue();
        await Assert.That(border.Visible).IsEqualTo(border != TableBorder.None);
        _ = border.SupportsRowSeparator;
        _ = border.UsePadding;
        if (border != TableBorder.None)
        {
            await Assert.That(() => border.GetPart((TableBorderPart)int.MaxValue)).Throws<InvalidOperationException>();
        }

        IColumn[] columns = [new TableColumn("first"), new TableColumn("second")];
        foreach (var part in Enum.GetValues<TablePart>())
        {
            var row = border.GetColumnRow(part, [columnWidth, columnWidth], columns);
            await Assert.That(row.Contains('\n')).IsFalse();
        }

        await Assert.That(() => border.GetColumnRow((TablePart)int.MaxValue, [columnWidth, columnWidth], columns)).Throws<NotSupportedException>();
    }
}
