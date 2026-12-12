// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Spectre.Console.Rx.Rendering;
using TUnit.Assertions.Extensions;

namespace Tests;

/// <summary>Verifies stacked renderable measurement and line endings.</summary>
public sealed class RowsTests
{
    /// <summary>Row measurement follows its widest child unless expansion is requested.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Measure_WithChildren_UsesWidestChild()
    {
        const int width = 40;
        const int textWidth = 6;
        using var console = new TestConsole();
        var options = RenderOptions.Create(console);
        var rows = new Rows(new Text("short"), new Text("longer\n"));
        await Assert.That(((IRenderable)rows).Measure(options, width).Max).IsEqualTo(textWidth);
        rows.Expand = true;
        await Assert.That(((IRenderable)rows).Measure(options, width).Max).IsEqualTo(width);
        console.Write(rows);
        await Assert.That(console.Output).Contains("longer");
        var empty = new Rows((IRenderable[])[]);
        await Assert.That(((IRenderable)empty).Measure(options, width).Max).IsEqualTo(0);
        await Assert.That(((IRenderable)empty).Render(options, width)).IsEmpty();
        await Assert.That(static () => new Rows((IEnumerable<IRenderable>)null!)).Throws<ArgumentNullException>();
    }
}
