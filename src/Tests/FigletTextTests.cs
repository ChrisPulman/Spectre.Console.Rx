// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Spectre.Console.Rx.Rendering;
using TUnit.Assertions.Extensions;

namespace Tests;

/// <summary>Verifies Figlet layout and horizontal alignment.</summary>
public sealed class FigletTextTests
{
    /// <summary>Width that avoids wrapping the sample glyphs.</summary>
    private const int WideConsole = 80;

    /// <summary>Each Figlet layout produces glyphs for aligned, padded multiline text.</summary>
    /// <param name="alignment">The horizontal alignment.</param>
    /// <param name="mode">The glyph layout mode.</param>
    /// <param name="pad">Whether the right edge is padded.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(Justify.Left, FigletLayoutMode.FullSize, true)]
    [Arguments(Justify.Center, FigletLayoutMode.Fitted, true)]
    [Arguments(Justify.Center, FigletLayoutMode.Smushed, false)]
    [Arguments(Justify.Right, FigletLayoutMode.Smushed, true)]
    public async Task Render_WithLayoutMode_ProducesGlyphs(Justify alignment, FigletLayoutMode mode, bool pad)
    {
        const int width = 80;
        using var console = new TestConsole();
        var text = new FigletText("AV W\nTest").Color(Color.Red).LayoutMode(mode);
        text.Justification = alignment;
        text.Pad = pad;
        var segments = new List<Segment>(((IRenderable)text).Render(RenderOptions.Create(console), width));
        await Assert.That(segments.Count > 0).IsTrue();
        await Assert.That(text.Color).IsEqualTo(Color.Red);
        await Assert.That(text.FullSize().LayoutMode).IsEqualTo(FigletLayoutMode.FullSize);
        await Assert.That(text.Fitted().LayoutMode).IsEqualTo(FigletLayoutMode.Fitted);
        await Assert.That(text.Smushed().LayoutMode).IsEqualTo(FigletLayoutMode.Smushed);
        await Assert.That(static () => new FigletText(null!, "text")).Throws<ArgumentNullException>();
        await Assert.That(static () => new FigletText(null!)).Throws<ArgumentNullException>();
    }

    /// <summary>Smushing applies the selected rule to the touching glyph edges.</summary>
    /// <param name="rules">The horizontal smushing rule flags.</param>
    /// <param name="left">The left glyph edge.</param>
    /// <param name="right">The right glyph edge.</param>
    /// <param name="expected">The resulting first line.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(0, "a", "b", "b")]
    [Arguments(1, "a", "a", "a")]
    [Arguments(1, "a", "b", "ab")]
    [Arguments(2, "_", "|", "|")]
    [Arguments(2, "|", "_", "|")]
    [Arguments(4, "|", "[", "[")]
    [Arguments(4, "{", "/", "{")]
    [Arguments(4, "(", "]", "(")]
    [Arguments(4, "<", ")", "<")]
    [Arguments(4, "a", ">", "a>")]
    [Arguments(8, "[", "]", "|")]
    [Arguments(8, "]", "[", "|")]
    [Arguments(8, "{", "}", "|")]
    [Arguments(8, "}", "{", "|")]
    [Arguments(8, "(", ")", "|")]
    [Arguments(8, ")", "(", "|")]
    [Arguments(16, "/", "\\", "|")]
    [Arguments(16, "\\", "/", "Y")]
    [Arguments(16, ">", "<", "X")]
    [Arguments(16, "a", "b", "ab")]
    [Arguments(33, "$", "$", " ")]
    [Arguments(1, "$", "$", "  ")]
    [Arguments(1, "$", "a", "a")]
    [Arguments(1, "a", "$", "a")]
    [Arguments(1, " ", " ", " ")]
    [Arguments(1, " ", "a", "a")]
    [Arguments(1, "a", " ", "a")]
    public async Task Render_SmushingRules_CombinesGlyphEdges(int rules, string left, string right, string expected)
    {
        var font = FigletFont.Parse($"flf2a$ 2 2 10 0 0 0 {(rules == 0 ? 0 : rules | 1)}\n @@\n @@\n65\n{left}@\nx@@\n66\n{right}@\nx@@");
        using var console = new TestConsole();
        var text = new FigletText(font, "AB").Smushed();
        var segments = new List<Segment>(((IRenderable)text).Render(RenderOptions.Create(console), WideConsole));

        await Assert.That(segments[0].Text).IsEqualTo(expected);
    }

    /// <summary>Words and oversized words wrap onto separate Figlet rows.</summary>
    /// <param name="text">The input text.</param>
    /// <param name="width">The available width.</param>
    /// <param name="expected">The rendered lines including line breaks.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("AB AB", 4, "AB \nAB\n")]
    [Arguments("ABAB", 2, "AB\nAB\n")]
    public async Task Render_NarrowWidth_WrapsWords(string text, int width, string expected)
    {
        var font = FigletFont.Parse("flf2a$ 1 1 10 0 0 0 0\n @@\n65\nA@@\n66\nB@@");
        using var console = new TestConsole();
        var rendered = ((IRenderable)new FigletText(font, text)).Render(RenderOptions.Create(console), width);

        var actual = new System.Text.StringBuilder();
        foreach (var segment in rendered)
        {
            _ = actual.Append(segment.Text);
        }

        await Assert.That(actual.ToString()).IsEqualTo(expected);
    }
}
