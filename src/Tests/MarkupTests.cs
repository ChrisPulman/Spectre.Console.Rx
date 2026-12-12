// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using TUnit.Assertions.Extensions;

namespace Tests;

/// <summary>Verifies escaped interpolation and markup text metadata.</summary>
public sealed class MarkupTests
{
    /// <summary>Interpolation escapes strings while formatting numeric values with the requested culture.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FromInterpolated_WithBrackets_EscapesLiteralText()
    {
        const decimal value = 12.5M;
        const string literal = "[literal]";
        const int length = 3;
        const int lines = 2;
        using var console = new TestConsole();
        console.Write(Markup.FromInterpolated(CultureInfo.InvariantCulture, $"{literal} {value:F1} {null} {new object()}"));
        console.Write(Markup.FromInterpolated($"{literal}"));
        await Assert.That(console.Output).Contains("[literal] 12.5");
        var markup = new Markup("a\nb") { Justification = Justify.Right, Overflow = Overflow.Ellipsis };
        await Assert.That(markup.Length).IsEqualTo(length);
        await Assert.That(markup.Lines).IsEqualTo(lines);
        await Assert.That(markup.Justification).IsEqualTo(Justify.Right);
        await Assert.That(markup.Overflow).IsEqualTo(Overflow.Ellipsis);
        await Assert.That(Markup.Escape("[x]")).IsEqualTo("[[x]]");
        await Assert.That(Markup.Remove("[red]x[/]")).IsEqualTo("x");
        await Assert.That(static () => Markup.Escape(null!)).Throws<ArgumentNullException>();
        await Assert.That(static () => Markup.Remove(null!)).Throws<ArgumentNullException>();
    }
}
