// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections;
using Spectre.Console.Rx.Rendering;
using TUnit.Assertions.Extensions;

namespace Tests;

/// <summary>Verifies table mutation and span-aware row validation.</summary>
public sealed class TableRowCollectionTests
{
    /// <summary>The first table column heading.</summary>
    private const string FirstHeader = "First";

    /// <summary>Inserted and updated rows remain visible through snapshot enumerators.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task InsertAndUpdate_WithRows_PreservesCellOrder()
    {
        const int columnCount = 2;
        var table = new Table().AddColumns(FirstHeader, "Second");
        _ = table.AddRow("a", "b").InsertRow(0, "c", "d").InsertRow(0, new Text("e"), new Text("f"));
        _ = table.InsertRow(0, (IEnumerable<IRenderable>)[new Text("g"), new Text("h")]);
        _ = table.UpdateCell(0, 0, "updated").UpdateCell(0, 1, new Text("value"));
        await Assert.That(((IReadOnlyList<TableRow>)table.Rows)[0].Count).IsEqualTo(columnCount);
        using var snapshot = table.Rows.GetEnumerator();
        _ = table.RemoveRow(0);
        await Assert.That(snapshot.MoveNext()).IsTrue();
        await Assert.That(snapshot.Current.Count).IsEqualTo(columnCount);
        snapshot.Reset();
        await Assert.That(snapshot.MoveNext()).IsTrue();
        var nongeneric = ((IEnumerable)table.Rows).GetEnumerator();
        await Assert.That(nongeneric.MoveNext()).IsTrue();
        await Assert.That(nongeneric.Current).IsTypeOf<TableRow>();
        using var console = new TestConsole();
        console.Write(table);
        await Assert.That(console.Output).Contains(FirstHeader);
        table.Rows.Clear();
        _ = table.AddEmptyRow();
        await Assert.That(table.Rows.Count).IsEqualTo(1);
        await Assert.That(() => table.Rows.Update(-1, 0, Text.Empty)).Throws<IndexOutOfRangeException>();
        await Assert.That(() => table.Rows.Update(1, 0, Text.Empty)).Throws<IndexOutOfRangeException>();
        await Assert.That(() => table.Rows.Update(0, -1, Text.Empty)).Throws<IndexOutOfRangeException>();
        await Assert.That(() => table.Rows.Update(0, columnCount, Text.Empty)).Throws<IndexOutOfRangeException>();
        await Assert.That(() => table.Rows.RemoveAt(-1)).Throws<IndexOutOfRangeException>();
        await Assert.That(() => table.Rows.RemoveAt(1)).Throws<IndexOutOfRangeException>();
    }

    /// <summary>Spanning cells render their contents and reject invalid span widths.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Add_WithSpanningCell_ValidatesSpan()
    {
        const int span = 2;
        const int width = 40;
        var table = new Table().AddColumns(FirstHeader, "Second");
        TableCell cell = "wide cell";
        _ = cell.Span(span);
        _ = table.AddRow(cell).AddRow(new TableCell((string)null!));
        using var console = new TestConsole();
        console.Write(table);
        await Assert.That(console.Output).Contains("wide cell");
        await Assert.That(cell.Content).IsNotNull();
        await Assert.That(((IRenderable)cell).Measure(RenderOptions.Create(console), width).Max > 0).IsTrue();
        await Assert.That(() => cell.Span(0)).Throws<ArgumentException>();
        await Assert.That(static () => new TableCell((IRenderable)null!)).Throws<ArgumentNullException>();
        await Assert.That(() => table.AddRow(new TableCell("too wide").Span(width))).Throws<InvalidOperationException>();
        await Assert.That(() => table.AddColumn("late")).Throws<InvalidOperationException>();
    }
}
