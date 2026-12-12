// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Text;
using Spectre.Console.Rx.Rendering;
using TUnit.Assertions.Extensions;

namespace Tests;

/// <summary>Verifies parsing and loading Figlet fonts.</summary>
public sealed class FigletFontTests
{
    /// <summary>Malformed headers report which validation failed.</summary>
    /// <param name="source">The malformed font source.</param>
    /// <param name="message">The expected diagnostic.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(null, "Could not read header line")]
    [Arguments("", "Invalid Figlet font")]
    [Arguments("flf2a$ 1", "Invalid Figlet font header")]
    [Arguments("badxxx 1 1 1 0 0", "Invalid Figlet font header signature")]
    public async Task Parse_InvalidHeader_Throws(string? source, string message)
    {
        var exception = await Assert.That(() => FigletFont.Parse(source!)).Throws<InvalidOperationException>();
        await Assert.That(exception?.Message).IsEqualTo(message);
    }

    /// <summary>Fonts without glyph lines retain the header and contain no characters.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Parse_HeaderOnly_ReturnsEmptyFont()
    {
        var font = FigletFont.Parse("flf2a$ 1 1 10 0 0");

        await Assert.That(font.Count).IsEqualTo(0);
        await Assert.That(font.Height).IsEqualTo(1);
    }

    /// <summary>Layout flags use the full layout when supplied, otherwise the old layout.</summary>
    /// <param name="header">The font header.</param>
    /// <param name="rules">The expected horizontal rules.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("flf2a$ 1 1 10 65 0", 1)]
    [Arguments("flf2a$ 1 1 10 -1 0", 0)]
    [Arguments("flf2a$ 1 1 10 65 0 0 130", 2)]
    [Arguments("flf2a$ 1 1 10 65 0 0 invalid", 1)]
    public async Task Parse_LayoutFields_SelectsRules(string header, int rules)
    {
        var font = FigletFont.Parse(header);
        await Assert.That(font.SmushingRules).IsEqualTo(rules);
    }

    /// <summary>Comments and tagged decimal and hexadecimal glyphs are parsed without consuming untagged trailing text.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Parse_TaggedGlyphs_RendersSelectedCharacters()
    {
        const int width = 80;
        const int expectedCount = 3;
        var font = FigletFont.Parse("flf2a$ 1 1 10 0 1\nfont comment\n @@\n0x41 letter A\nA@@\nignored text\n66 letter B\nB@@");
        using var console = new TestConsole();
        var rendered = ((IRenderable)new FigletText(font, "AB")).Render(RenderOptions.Create(console), width);
        var actual = new StringBuilder();
        foreach (var segment in rendered)
        {
            _ = actual.Append(segment.Text);
        }

        await Assert.That(font.Count).IsEqualTo(expectedCount);
        await Assert.That(actual.ToString()).IsEqualTo("AB\n");
    }

    /// <summary>Loading a stream parses the font and disposes its reader and stream.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Load_Stream_ParsesFont()
    {
        await using var stream = new MemoryStream("flf2a$ 1 1 10 0 0\nX@@"u8.ToArray());
        var font = FigletFont.Load(stream);

        await Assert.That(font.Count).IsEqualTo(1);
        await Assert.That(stream.CanRead).IsFalse();
    }

    /// <summary>Loading a file parses its font content.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Load_File_ParsesFont()
    {
        var path = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        try
        {
            await File.WriteAllTextAsync(path, "flf2a$ 1 1 10 0 0\nX@@");
            var font = FigletFont.Load(path);
            await Assert.That(font.Count).IsEqualTo(1);
        }
        finally
        {
            File.Delete(path);
        }
    }
}
