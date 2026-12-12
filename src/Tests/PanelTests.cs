// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Spectre.Console.Rx.Rendering;
using TUnit.Assertions.Extensions;

namespace Tests;

/// <summary>Verifies panel dimensions and header alignment.</summary>
public sealed class PanelTests
{
    /// <summary>Explicit dimensions and borderless headers remain renderable.</summary>
    /// <param name="border">Whether the panel has a visible border.</param>
    /// <param name="expand">Whether the panel expands.</param>
    /// <param name="alignment">The header alignment.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(true, true, Justify.Left)]
    [Arguments(true, false, Justify.Center)]
    [Arguments(false, true, Justify.Right)]
    public async Task Render_WithHeader_RespectsDimensions(bool border, bool expand, Justify alignment)
    {
        const int width = 30;
        const int height = 8;
        using var console = new TestConsole();
        var header = new PanelHeader("Title\ncontinued").SetAlignment(alignment);
        var panel = new Panel("content") { Header = header, Width = width, Height = height, Expand = expand, Border = border ? BoxBorder.Square : BoxBorder.None };
        var options = RenderOptions.Create(console);
        await Assert.That(((IRenderable)panel).Measure(options, width).Max).IsEqualTo(width);
        console.Write(panel);
        await Assert.That(console.Output).Contains("Title continued");
        await Assert.That(console.Output).Contains("content");
        panel.Width = null;
        panel.Height = null;
        console.Write(panel);
        await Assert.That(header.Justification).IsEqualTo(alignment);
        await Assert.That(static () => new Panel((IRenderable)null!)).Throws<ArgumentNullException>();
        await Assert.That(static () => new PanelHeader(null!)).Throws<ArgumentNullException>();
    }
}
