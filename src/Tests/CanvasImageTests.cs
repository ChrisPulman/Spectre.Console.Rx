// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Spectre.Console.Rx.Rendering;
using TUnit.Assertions;
using TUnit.Assertions.Extensions;

namespace Tests;

/// <summary>Tests console rendering from decoded images.</summary>
public sealed class CanvasImageTests
{
    /// <summary>The width of the source PNG in pixels.</summary>
    private const int SourceWidth = 2;

    /// <summary>The height of the source PNG in pixels.</summary>
    private const int SourceHeight = 2;

    /// <summary>A PNG with red and blue pixels in the first column and a transparent second column.</summary>
    private const string Png = "iVBORw0KGgoAAAANSUhEUgAAAAIAAAACCAYAAABytg0kAAAAHUlEQVR4AQESAO3/AP"
        + "8AAP8AAAAAAAAA//8AAAAAKegD/RzeF3wAAAAASUVORK5CYII=";

    /// <summary>Checks that decoded colors and transparency reach the console canvas.</summary>
    /// <returns>A task representing the test.</returns>
    [Test]
    public async Task Render_FromPngBytes_PreservesColorsAndTransparency()
    {
        using var image = new CanvasImage(Convert.FromBase64String(Png));
        using var console = new TestConsole();
        IRenderable renderable = image;
        Segment[] segments = [.. renderable.Render(RenderOptions.Create(console), SourceWidth)];

        await Assert.That(image.Width).IsEqualTo(SourceWidth);
        await Assert.That(image.Height).IsEqualTo(SourceHeight);
        await Assert.That(segments[0].Style.Foreground).IsEqualTo(Color.Red);
        await Assert.That(segments[0].Style.Background).IsEqualTo(Color.Blue);
        await Assert.That(segments[1].Text).IsEqualTo(" ");
    }

    /// <summary>Checks that resizing the render does not change the decoded image.</summary>
    /// <returns>A task representing the test.</returns>
    [Test]
    public async Task Render_FromPngStream_ResizesWithoutChangingSource()
    {
        await using var stream = new MemoryStream(Convert.FromBase64String(Png));
        using var image = new CanvasImage(stream).NearestNeighborResampler();
        using var console = new TestConsole();
        IRenderable renderable = image;
        Segment[] resized = [.. renderable.Render(RenderOptions.Create(console), maxWidth: 1)];
        const int pixelAndLineBreak = 2;

        await Assert.That(resized.Length).IsEqualTo(pixelAndLineBreak);
        await Assert.That(image.Width).IsEqualTo(SourceWidth);
        await Assert.That(image.Height).IsEqualTo(SourceHeight);
    }
}
