// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Spectre.Console.Rx.Rendering;
using TUnit.Assertions.Extensions;

namespace Tests;

/// <summary>Exercises transparent, colored, and scaled pixel rendering.</summary>
public sealed class CanvasTests
{
    /// <summary>Both terminal modes render populated and transparent pixels while respecting scaling.</summary>
    /// <param name="unicode">Whether Unicode blocks are supported.</param>
    /// <param name="width">The terminal width.</param>
    /// <param name="maximumWidth">An optional explicit canvas width.</param>
    /// <param name="scale">Whether pixel resampling is enabled.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(true, 20, null, true)]
    [Arguments(false, 20, null, true)]
    [Arguments(true, 2, null, true)]
    [Arguments(false, 4, null, true)]
    [Arguments(true, 20, 2, true)]
    [Arguments(false, 20, 2, true)]
    [Arguments(true, 20, 2, false)]
    [Arguments(false, 20, 2, false)]
    public async Task Render_WithPixels_ProducesSegments(bool unicode, int width, int? maximumWidth, bool scale)
    {
        const int dimension = 4;
        const int lowerOnlyColumn = 2;
        using var console = new TestConsole();
        console.Profile.Capabilities.Unicode = unicode;
        var canvas = new Canvas(dimension, dimension) { MaxWidth = maximumWidth, Scale = scale };
        _ = canvas.SetPixel(0, 0, Color.Red).SetPixel(0, 1, Color.Blue).SetPixel(1, 0, Color.Green).SetPixel(lowerOnlyColumn, 1, Color.Yellow);
        var options = RenderOptions.Create(console);
        var segments = new List<Segment>(((IRenderable)canvas).Render(options, width));
        var measurement = ((IRenderable)canvas).Measure(options, width);
        await Assert.That(segments.Count > 0).IsTrue();
        await Assert.That(measurement.Max <= width).IsTrue();
        await Assert.That(canvas.Width).IsEqualTo(dimension);
        await Assert.That(canvas.Height).IsEqualTo(dimension);
    }

    /// <summary>A canvas that cannot retain a row at the requested width yields no pixels.</summary>
    /// <param name="unicode">Whether Unicode blocks are supported.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(true)]
    [Arguments(false)]
    public async Task Render_WithInsufficientHeight_ReturnsEmpty(bool unicode)
    {
        const int wide = 100;
        using var console = new TestConsole();
        console.Profile.Capabilities.Unicode = unicode;
        var canvas = new Canvas(wide, 1);
        await Assert.That(((IRenderable)canvas).Render(RenderOptions.Create(console), 1)).IsEmpty();
        await Assert.That(static () => new Canvas(0, 1)).Throws<ArgumentException>();
        await Assert.That(static () => new Canvas(1, 0)).Throws<ArgumentException>();
    }
}
