// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Spectre.Console.Rx.Rendering;
using TUnit.Assertions.Extensions;

namespace Tests;

/// <summary>Verifies horizontal and vertical renderable alignment.</summary>
public sealed class AlignTests
{
    /// <summary>All alignment combinations preserve content within an explicit rectangle.</summary>
    /// <param name="horizontal">The horizontal alignment.</param>
    /// <param name="vertical">The vertical alignment.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(HorizontalAlignment.Left, VerticalAlignment.Top)]
    [Arguments(HorizontalAlignment.Center, VerticalAlignment.Middle)]
    [Arguments(HorizontalAlignment.Right, VerticalAlignment.Bottom)]
    public async Task Render_WithDimensions_AlignsContent(HorizontalAlignment horizontal, VerticalAlignment vertical)
    {
        const int width = 20;
        const int height = 5;
        using var console = new TestConsole();
        var align = new Align(new Text("text"), horizontal, vertical).Width(width).Height(height);
        console.Write(align);
        await Assert.That(console.Output).Contains("text");
        await Assert.That(align.Horizontal).IsEqualTo(horizontal);
        await Assert.That(align.Vertical).IsEqualTo(vertical);
        await Assert.That(((IRenderable)align).Measure(RenderOptions.Create(console), width).Max).IsEqualTo(width);
        await Assert.That(Align.Left(Text.Empty).TopAligned().Vertical).IsEqualTo(VerticalAlignment.Top);
        await Assert.That(Align.Center(Text.Empty).MiddleAligned().Vertical).IsEqualTo(VerticalAlignment.Middle);
        await Assert.That(Align.Right(Text.Empty).BottomAligned().Vertical).IsEqualTo(VerticalAlignment.Bottom);
        await Assert.That(align.VerticalAlignment(null).Vertical).IsNull();
        await Assert.That(static () => AlignExtensions.Width(null!, width)).Throws<ArgumentNullException>();
        await Assert.That(static () => AlignExtensions.Height(null!, height)).Throws<ArgumentNullException>();
        await Assert.That(static () => AlignExtensions.VerticalAlignment(null!, null)).Throws<ArgumentNullException>();
    }
}
