// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Spectre.Console.Rx.Rendering;
using TUnit.Assertions.Extensions;

namespace Tests;

/// <summary>Verifies horizontal rule title alignment and fitting.</summary>
public sealed class RuleTests
{
    /// <summary>Rules retain their width for all title alignments and terminal capabilities.</summary>
    /// <param name="alignment">The title alignment.</param>
    /// <param name="width">The available width.</param>
    /// <param name="unicode">Whether Unicode borders are available.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(Justify.Left, 40, true)]
    [Arguments(Justify.Center, 40, false)]
    [Arguments(Justify.Right, 40, true)]
    [Arguments(Justify.Left, 8, true)]
    [Arguments(Justify.Center, 2, false)]
    public async Task Render_WithTitle_RespectsWidth(Justify alignment, int width, bool unicode)
    {
        using var console = new TestConsole();
        console.Profile.Capabilities.Unicode = unicode;
        var rule = new Rule().RuleTitle("A title\nwith many words").RuleStyle(Color.Red);
        rule.Justification = alignment;
        var segments = new List<Segment>(((IRenderable)rule).Render(RenderOptions.Create(console), width));
        await Assert.That(segments.RemoveAll(static segment => segment.IsLineBreak)).IsEqualTo(1);
        await Assert.That(Segment.CellCount(segments)).IsEqualTo(width);
        await Assert.That(static () => new Rule(null!)).Throws<ArgumentNullException>();
        await Assert.That(static () => RuleExtensions.RuleTitle(null!, "title")).Throws<ArgumentNullException>();
        await Assert.That(static () => RuleExtensions.RuleStyle(null!, Style.Plain)).Throws<ArgumentNullException>();
    }

    /// <summary>Unsupported alignments fail explicitly.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Render_WithInvalidAlignment_ThrowsNotSupportedException()
    {
        const int width = 40;
        const Justify invalid = (Justify)99;
        using var console = new TestConsole();
        var rule = new Rule("title") { Justification = invalid };
        await Assert.That(() => ((IRenderable)rule).Render(RenderOptions.Create(console), width)).Throws<NotSupportedException>();
    }
}
