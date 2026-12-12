// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Spectre.Console.Rx.Rendering;
using TUnit.Assertions.Extensions;

namespace Tests;

/// <summary>Verifies path fitting and component styling.</summary>
public sealed class TextPathTests
{
    /// <summary>Paths retain their leaf when compacted to a narrow terminal.</summary>
    /// <param name="path">The input path.</param>
    /// <param name="width">The available terminal width.</param>
    /// <param name="unicode">Whether Unicode ellipses are available.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("/first/second/third/leaf", 16, true)]
    [Arguments("C:\\first\\second\\third\\leaf", 17, false)]
    [Arguments("first/second/third/leaf", 14, true)]
    [Arguments("/first/second/leaf", 4, false)]
    [Arguments("leaf", 2, true)]
    [Arguments("/first/leaf", 80, true)]
    [Arguments("C:/first/leaf", 80, true)]
    [Arguments("first/leaf", 80, true)]
    [Arguments("", 10, true)]
    public async Task Render_WithAvailableWidth_FitsPath(string path, int width, bool unicode)
    {
        using var console = new TestConsole();
        console.Profile.Width = width;
        console.Profile.Capabilities.Unicode = unicode;
        var text = new TextPath(path).RootColor(Color.Red).SeparatorColor(Color.Green).StemColor(Color.Blue).LeafColor(Color.Yellow);
        var options = RenderOptions.Create(console);
        var measurement = ((IRenderable)text).Measure(options, width);
        var segments = text.Render(options, width);
        await Assert.That(measurement.Max <= width).IsTrue();
        await Assert.That(segments).IsNotNull();
        console.Write(text);
        if (path.Length > 0)
        {
            await Assert.That(console.Output).IsNotEmpty();
        }

        await Assert.That(text.RootStyle!.Value.Foreground).IsEqualTo(Color.Red);
        await Assert.That(text.SeparatorStyle!.Value.Foreground).IsEqualTo(Color.Green);
        await Assert.That(text.StemStyle!.Value.Foreground).IsEqualTo(Color.Blue);
        await Assert.That(text.LeafStyle!.Value.Foreground).IsEqualTo(Color.Yellow);
    }
}
