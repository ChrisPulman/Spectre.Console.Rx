// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections;
using Spectre.Console.Rx.Rendering;
using TUnit.Assertions.Extensions;

namespace Tests;

/// <summary>Verifies grid construction and padded row enumeration.</summary>
public sealed class GridTests
{
    /// <summary>Short grid rows receive empty trailing cells and remain enumerable.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AddRow_WithMissingColumns_PadsTrailingCells()
    {
        const int width = 40;
        const int columns = 2;
        using var console = new TestConsole();
        var grid = new Grid().AddColumns(columns).Width(width);
        _ = grid.AddRow("value").AddEmptyRow();
        grid.Expand = true;
        await Assert.That(grid.Expand).IsTrue();
        await Assert.That(grid.Width).IsEqualTo(width);
        await Assert.That(grid.Columns.Count).IsEqualTo(columns);
        await Assert.That(new List<IRenderable>(grid.Rows[0]).Count).IsEqualTo(1);
        await Assert.That(grid.Rows[0][0]).IsNotNull();
        var enumerator = ((IEnumerable)grid.Rows[0]).GetEnumerator();
        await Assert.That(enumerator.MoveNext()).IsTrue();
        console.Write(grid);
        await Assert.That(console.Output).Contains("value");
        await Assert.That(new List<IRenderable>(new GridRow(null!)).Count).IsEqualTo(0);
        await Assert.That(() => grid.AddColumn()).Throws<InvalidOperationException>();
        await Assert.That(static () => new Grid().AddColumn(null!)).Throws<ArgumentNullException>();
        await Assert.That(((IRenderable)grid).Measure(RenderOptions.Create(console), width).Max > 0).IsTrue();
    }
}
