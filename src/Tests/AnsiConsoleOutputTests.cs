// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using TUnit.Assertions.Extensions;

namespace Tests;

/// <summary>Verifies the formatting and state of the shared ANSI console.</summary>
public sealed class AnsiConsoleOutputTests
{
    /// <summary>Exclusive execution returns the result of the supplied synchronous operation.</summary>
    /// <returns>A task that completes after checking the operation result.</returns>
    [Test]
    public async Task RunExclusive_SynchronousCallback_ReturnsItsValue()
    {
        using var console = new TestConsole();
        const string expected = "exclusive result";

        await Assert.That(console.RunExclusive(static () => expected)).IsEqualTo(expected);
    }

    /// <summary>The global console forwards exceptions through both formatting overloads.</summary>
    /// <returns>A task that completes after checking the two exception messages.</returns>
    [Test]
    public async Task WriteException_GlobalOverloads_UseSharedConsole()
    {
        using var console = new TestConsole();
        var original = AnsiConsole.Console;
        try
        {
            AnsiConsole.Console = console;
            AnsiConsole.WriteException(new InvalidOperationException("flags"), ExceptionFormats.ShortenEverything);
            AnsiConsole.WriteException(new InvalidOperationException("settings"), new ExceptionSettings());

            await Assert.That(AnsiConsole.Cursor).IsSameReferenceAs(console.Cursor);
            await Assert.That(console.Output).Contains("flags");
            await Assert.That(console.Output).Contains("settings");
        }
        finally
        {
            AnsiConsole.Console = original;
        }
    }

    /// <summary>ANSI controls are written only when enabled, and renderables can be encoded separately.</summary>
    /// <param name="ansi">Whether ANSI sequences are supported.</param>
    /// <returns>A task that completes after checking both output paths.</returns>
    [Test]
    [Arguments(true)]
    [Arguments(false)]
    public async Task WriteAnsi_TerminalCapabilities_ControlEscapeOutput(bool ansi)
    {
        using var console = new TestConsole().EmitAnsiSequences();
        console.Profile.Capabilities.Ansi = ansi;
        const string cursorHome = "\e[H";
        const string content = "styled";

        console.WriteAnsi(cursorHome);
        var encoded = console.ToAnsi(new Text(content, Color.Red));
        var empty = console.ToAnsi(null!);

        await Assert.That(console.Output).IsEqualTo(ansi ? cursorHome : string.Empty);
        await Assert.That(encoded).Contains(content);
        await Assert.That(encoded.Contains('\e')).IsEqualTo(ansi);
        await Assert.That(empty).IsEmpty();
    }

    /// <summary>Primitive and composite overloads write the same formatted text with the requested culture.</summary>
    /// <param name="explicitCulture">Whether to pass the culture to the overload.</param>
    /// <returns>A task that completes after checking the console output.</returns>
    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task Write_PrimitiveOverloads_UseExpectedFormatting(bool explicitCulture)
    {
        using var console = new TestConsole();
        var originalConsole = AnsiConsole.Console;
        var originalCulture = CultureInfo.CurrentCulture;
        var culture = CultureInfo.GetCultureInfo("fr-FR");
        AnsiConsole.Console = console;
        CultureInfo.CurrentCulture = culture;

        try
        {
            WriteValues(explicitCulture ? culture : null);
            WriteComposite(explicitCulture ? culture : null);

            AnsiConsole.Write(new Text("renderable"));
            AnsiConsole.Write("/");
            AnsiConsole.WriteLine("plain");
            AnsiConsole.WriteLine();

            await Assert.That(console.Lines.SequenceEqual([
                "11", "22", "33", "44", "1,51,5", "2,52,5", "3,53,5", "TrueTrue", "xx", "yzyz", "<2,5><3,5>", "renderable/plain",
            ])).IsTrue();
            await Assert.That(console.Output.ReplaceLineEndings("\n").EndsWith("\n\n", StringComparison.Ordinal)).IsTrue();
        }
        finally
        {
            CultureInfo.CurrentCulture = originalCulture;
            AnsiConsole.Console = originalConsole;
        }
    }

    /// <summary>Markup formatting respects the culture and preserves interpolated brackets.</summary>
    /// <returns>A task that completes after checking both markup output paths.</returns>
    [Test]
    public async Task Markup_FormattingOverloads_RenderLiteralInterpolation()
    {
        using var console = new TestConsole();
        var original = AnsiConsole.Console;
        var provider = CultureInfo.InvariantCulture;
        const string literal = "[tag]";
        const string markupFormat = "[red]{0}[/]";
        AnsiConsole.Console = console;

        try
        {
            AnsiConsole.Markup("[green]plain[/]");
            AnsiConsole.Markup(markupFormat, "format");
            AnsiConsole.Markup(provider, markupFormat, "provider");
            AnsiConsole.MarkupInterpolated($"{literal}");
            AnsiConsole.MarkupInterpolated(provider, $"{literal}");
            AnsiConsole.MarkupLine("[green]line[/]");
            AnsiConsole.MarkupLine(markupFormat, "composite");
            AnsiConsole.MarkupLine(provider, markupFormat, "explicit");
            AnsiConsole.MarkupLineInterpolated($"{literal}");
            AnsiConsole.MarkupLineInterpolated(provider, $"{literal}");

            await Assert.That(console.Lines.SequenceEqual(["plainformatprovider[tag][tag]line", "composite", "explicit", literal, literal])).IsTrue();
        }
        finally
        {
            AnsiConsole.Console = original;
        }
    }

    /// <summary>Console color and decoration settings can be set and reset through the public API.</summary>
    /// <returns>A task that completes after checking the styled and reset states.</returns>
    [Test]
    public async Task Style_SetAndReset_UpdatesPublicState()
    {
        var original = AnsiConsole.CurrentStyle;
        try
        {
            AnsiConsole.Foreground = Color.Red;
            AnsiConsole.Background = Color.Blue;
            AnsiConsole.Decoration = Decoration.Bold;
            await Assert.That(AnsiConsole.Foreground).IsEqualTo(Color.Red);
            await Assert.That(AnsiConsole.Background).IsEqualTo(Color.Blue);
            await Assert.That(AnsiConsole.Decoration).IsEqualTo(Decoration.Bold);

            AnsiConsole.ResetDecoration();
            await Assert.That(AnsiConsole.Decoration).IsEqualTo(Decoration.None);
            await Assert.That(AnsiConsole.Foreground).IsEqualTo(Color.Red);
            AnsiConsole.ResetColors();
            await Assert.That(AnsiConsole.CurrentStyle).IsEqualTo(Style.Plain);
            AnsiConsole.Decoration = Decoration.Italic;
            AnsiConsole.Reset();
            await Assert.That(AnsiConsole.CurrentStyle).IsEqualTo(Style.Plain);
        }
        finally
        {
            AnsiConsole.Foreground = original.Foreground;
            AnsiConsole.Background = original.Background;
            AnsiConsole.Decoration = original.Decoration;
        }
    }

    /// <summary>Writes each primitive type through the selected formatting overloads.</summary>
    /// <param name="culture">The explicit culture, or null to use the current culture.</param>
    private static void WriteValues(IFormatProvider? culture)
    {
        const int integer = 1;
        const uint unsignedInteger = 2U;
        const long longInteger = 3L;
        const ulong unsignedLong = 4UL;
        const float single = 1.5F;
        const double number = 2.5;
        const decimal money = 3.5M;
        const bool boolean = true;
        const char character = 'x';
        char[] letters = ['y', 'z'];

        if (culture is not null)
        {
            AnsiConsole.Write(culture, integer);
            AnsiConsole.WriteLine(culture, integer);
            AnsiConsole.Write(culture, unsignedInteger);
            AnsiConsole.WriteLine(culture, unsignedInteger);
            AnsiConsole.Write(culture, longInteger);
            AnsiConsole.WriteLine(culture, longInteger);
            AnsiConsole.Write(culture, unsignedLong);
            AnsiConsole.WriteLine(culture, unsignedLong);
            AnsiConsole.Write(culture, single);
            AnsiConsole.WriteLine(culture, single);
            AnsiConsole.Write(culture, number);
            AnsiConsole.WriteLine(culture, number);
            AnsiConsole.Write(culture, money);
            AnsiConsole.WriteLine(culture, money);
            AnsiConsole.Write(culture, boolean);
            AnsiConsole.WriteLine(culture, boolean);
            AnsiConsole.Write(culture, character);
            AnsiConsole.WriteLine(culture, character);
            AnsiConsole.Write(culture, letters);
            AnsiConsole.WriteLine(culture, letters);
        }
        else
        {
            AnsiConsole.Write(integer);
            AnsiConsole.WriteLine(integer);
            AnsiConsole.Write(unsignedInteger);
            AnsiConsole.WriteLine(unsignedInteger);
            AnsiConsole.Write(longInteger);
            AnsiConsole.WriteLine(longInteger);
            AnsiConsole.Write(unsignedLong);
            AnsiConsole.WriteLine(unsignedLong);
            AnsiConsole.Write(single);
            AnsiConsole.WriteLine(single);
            AnsiConsole.Write(number);
            AnsiConsole.WriteLine(number);
            AnsiConsole.Write(money);
            AnsiConsole.WriteLine(money);
            AnsiConsole.Write(boolean);
            AnsiConsole.WriteLine(boolean);
            AnsiConsole.Write(character);
            AnsiConsole.WriteLine(character);
            AnsiConsole.Write(letters);
            AnsiConsole.WriteLine(letters);
        }
    }

    /// <summary>Writes composite formats through the default or explicit culture.</summary>
    /// <param name="culture">The explicit culture, or null to use the current culture.</param>
    private static void WriteComposite(IFormatProvider? culture)
    {
        const string format = "<{0:F1}>";
        const double number = 2.5;
        const decimal money = 3.5M;
        if (culture is not null)
        {
            AnsiConsole.Write(culture, format, number);
            AnsiConsole.WriteLine(culture, format, money);
        }
        else
        {
            AnsiConsole.Write(format, number);
            AnsiConsole.WriteLine(format, money);
        }
    }
}
