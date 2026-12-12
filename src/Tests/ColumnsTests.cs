// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Spectre.Console.Rx.Rendering;
using TUnit.Assertions.Extensions;

namespace Tests;

/// <summary>Verifies adaptive column sizing and empty collections.</summary>
public sealed class ColumnsTests
{
    /// <summary>Column collections accommodate narrow terminals and empty inputs.</summary>
    /// <param name="width">The terminal width.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(1)]
    [Arguments(10)]
    [Arguments(40)]
    public async Task Render_WithItems_FitsTerminal(int width)
    {
        using var console = new TestConsole();
        var options = RenderOptions.Create(console);
        var columns = new Columns((IEnumerable<string>)["First", "Second", "Third"]) { Expand = false };
        var segments = new List<Segment>(((IRenderable)columns).Render(options, width));
        await Assert.That(segments.Count > 0).IsTrue();
        await Assert.That(((IRenderable)columns).Measure(options, width).Max <= width).IsTrue();
        var empty = new Columns((IRenderable[])[]);
        await Assert.That(((IRenderable)empty).Render(options, width)).IsEmpty();
        await Assert.That(static () => new Columns((IEnumerable<string>)null!)).Throws<ArgumentNullException>();
        await Assert.That(static () => new Columns((IEnumerable<IRenderable>)null!)).Throws<ArgumentNullException>();
    }
}
