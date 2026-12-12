// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Spectre.Console.Rx.Rendering;
using TUnit.Assertions.Extensions;

namespace Tests;

/// <summary>Verifies the dimensions of a color spectrum box.</summary>
public sealed class ColorBoxTests
{
    /// <summary>Explicit and adaptive widths create the expected pixel rows.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Render_WithDimensions_ProducesPixelGrid()
    {
        const int width = 12;
        const int height = 10;
        const int availableWidth = 20;
        using var console = new TestConsole();
        var options = RenderOptions.Create(console);
        var box = new ColorBox(width, height);
        var segments = ((IRenderable)box).Render(options, availableWidth);
        var pixelCount = 0;
        foreach (var segment in segments)
        {
            if (!segment.IsLineBreak)
            {
                pixelCount++;
            }
        }

        await Assert.That(pixelCount).IsEqualTo(width * height);
        await Assert.That(((IRenderable)box).Measure(options, availableWidth).Max).IsEqualTo(width);
        var adaptive = new ColorBox(height);
        await Assert.That(((IRenderable)adaptive).Measure(options, availableWidth).Max).IsEqualTo(availableWidth);
    }
}
