using System.IO;

namespace Spectre.Console.Rx.Ansi.Tests;

public sealed class AnsiCoverageTests
{
    [Test]
    public async Task Palette_Maps_Exact_And_Nearby_Colors()
    {
        foreach (var system in new[] { ColorSystem.Legacy, ColorSystem.Standard, ColorSystem.EightBit })
        {
            await Assert.That(Color.Black.ExactOrClosest(system)).IsEqualTo(Color.Black);
            await Assert.That(new Color(1, 1, 1).ExactOrClosest(system)).IsEqualTo(Color.Black);
        }

        var custom = new Color(12, 34, 56);
        await Assert.That(custom.ExactOrClosest(ColorSystem.TrueColor)).IsEqualTo(custom);
        await Assert.That(() => custom.ExactOrClosest((ColorSystem)999)).Throws<NotSupportedException>();
        await Assert.That(Color.Black.Blend(Color.White, 0.5f)).IsEqualTo(new Color(127, 127, 127));
        await Assert.That(custom.ToHex()).IsEqualTo("0C2238");
        await Assert.That((ConsoleColor)custom).IsEqualTo(Color.ToConsoleColor(custom));
        await Assert.That((Color)ConsoleColor.Red).IsEqualTo(Color.Red);
        await Assert.That((Color)9).IsEqualTo(Color.Red);
        await Assert.That(Color.Default.ToMarkup()).IsEqualTo("default");
        await Assert.That(Color.Default.ToString()).IsEqualTo("default");
        await Assert.That(custom.ToMarkup()).IsEqualTo("#0C2238");
        await Assert.That(custom.ToString()).IsEqualTo("#0C2238 (RGB=12,34,56)");
    }

    [Test]
    public async Task Links_Use_Identity_And_Stable_Hashes()
    {
        var link = new Link("https://example.org");
        await Assert.That(link.Equals(link)).IsTrue();
        await Assert.That(link.Equals((object)link)).IsTrue();
        await Assert.That(link.Equals(new object())).IsFalse();
        await Assert.That(link.Equals((object)new Link("https://other.example"))).IsFalse();
        await Assert.That(link.GetHashCode()).IsEqualTo(link.GetHashCode());
        await Assert.That(link.Equals((Link?)null)).IsFalse();
    }

    [Test]
    public async Task Style_Extensions_Preserve_Unchanged_Components()
    {
        var original = new Style(Color.Red, Color.Blue, Decoration.Bold);
        await Assert.That(original.Foreground(Color.Green)).IsEqualTo(new Style(Color.Green, Color.Blue, Decoration.Bold));
        await Assert.That(original.Background(Color.Green)).IsEqualTo(new Style(Color.Red, Color.Green, Decoration.Bold));
        await Assert.That(original.Decoration(Decoration.Italic)).IsEqualTo(new Style(Color.Red, Color.Blue, Decoration.Italic));
        Style converted = "red on blue bold";
        await Assert.That(converted).IsEqualTo(original);
        await Assert.That(Style.TryParse("invalid-color-name", out var failed)).IsFalse();
        await Assert.That(failed).IsEqualTo(Style.Plain);
        await Assert.That(Style.TryParse("red", out var parsed)).IsTrue();
        await Assert.That(parsed.Foreground).IsEqualTo(Color.Red);
        await Assert.That(parsed.GetHashCode()).IsEqualTo(new Style(Color.Red).GetHashCode());
        await Assert.That(((Style?)null).Combine([original, new Style(background: Color.Green)])).IsEqualTo(new Style(Color.Red, Color.Green, Decoration.Bold));
    }

    [Test]
    [NotInParallel]
    public async Task Environment_Detection_And_Console_Extensions_Use_Current_Settings()
    {
        var noColor = Environment.GetEnvironmentVariable("NO_COLOR");
        var conEmu = Environment.GetEnvironmentVariable("ConEmuANSI");
        try
        {
            Environment.SetEnvironmentVariable("NO_COLOR", "1");
            await Assert.That(ColorSystemDetector.Detect(true)).IsEqualTo(ColorSystem.NoColors);
            Environment.SetEnvironmentVariable("NO_COLOR", null);
            var withoutAnsi = ColorSystemDetector.Detect(false);
            await Assert.That(withoutAnsi is ColorSystem.EightBit or ColorSystem.TrueColor).IsTrue();
            var withAnsi = ColorSystemDetector.Detect(true);
            await Assert.That(withAnsi is ColorSystem.EightBit or ColorSystem.TrueColor).IsTrue();
            Environment.SetEnvironmentVariable("ConEmuANSI", "On");
            var detected = AnsiDetector.Detect(System.Console.Out, AnsiSupport.Yes);
            await Assert.That(detected.Ansi).IsTrue();
            var automatic = AnsiDetector.Detect(TextWriter.Null, AnsiSupport.Detect);
            if (OperatingSystem.IsWindows())
            {
                await Assert.That(automatic.Ansi).IsTrue();
            }

            var called = false;
            System.Console.Ansi(_ => called = true);
            System.Console.Markup(string.Empty);
            System.Console.MarkupLine(string.Empty);
            await Assert.That(called).IsTrue();
        }
        finally
        {
            Environment.SetEnvironmentVariable("NO_COLOR", noColor);
            Environment.SetEnvironmentVariable("ConEmuANSI", conEmu);
        }
    }

    [Test]
    public async Task Malformed_Markup_Is_Rejected_And_Empty_Removal_Is_Safe()
    {
        await Assert.That(() => AnsiMarkup.Parse("bad]text")).Throws<InvalidOperationException>();
        await Assert.That(() => Style.Parse("link=one link=two")).Throws<InvalidOperationException>();
        await Assert.That(AnsiMarkup.Remove(null)).IsEqualTo(string.Empty);
        await Assert.That(AnsiMarkup.Remove("   ")).IsEqualTo(string.Empty);
        await Assert.That(Color.ToConsoleColor(Color.Default)).IsEqualTo((ConsoleColor)(-1));
        await Assert.That(Color.FromName("missing-color")).IsNull();
        await Assert.That(Color.FromInt32(42).ToMarkup().Length > 0).IsTrue();
        await Assert.That(Color.FromInt32(42).ToString().Length > 0).IsTrue();
        await Assert.That(Color.FromConsoleColor((ConsoleColor)999)).IsEqualTo(Color.Default);
        using var output = new StringWriter();
        var writer = new AnsiWriter(output, new AnsiCapabilities { Ansi = true, ColorSystem = (ColorSystem)999 });
        await Assert.That(() => writer.Foreground(Color.Red)).Throws<InvalidOperationException>();
    }

    [Test]
    public async Task Buffers_And_Markup_Extensions_Handle_Empty_And_Escaped_Text()
    {
        using var buffer = new StringBuffer("x");
        await Assert.That(buffer.Peek()).IsEqualTo('x');
        await Assert.That(buffer.Read()).IsEqualTo('x');
        await Assert.That(buffer.Peek()).IsEqualTo('\0');
        await Assert.That(buffer.Read()).IsEqualTo('\0');
        await Assert.That(buffer.Position).IsEqualTo(1);
        await Assert.That(((string?)null).EscapeMarkup()).IsEqualTo(string.Empty);
        await Assert.That("[red]x[/]".RemoveMarkup()).IsEqualTo("x");
        await Assert.That("aBc".ContainsExact("b")).IsFalse();
        await Assert.That(TextWriter.Null.IsStandardOut()).IsFalse();
        await Assert.That(TextWriter.Null.IsStandardError()).IsFalse();
        await Assert.That(System.Console.Out.IsStandardOut()).IsTrue();
        await Assert.That(System.Console.Error.IsStandardError()).IsTrue();
    }

    [Test]
    public async Task Writer_Emits_All_Decorations_And_Palette_Fallbacks()
    {
        using var output = new StringWriter();
        var writer = new AnsiWriter(output, new AnsiCapabilities { Ansi = true, Links = true, ColorSystem = ColorSystem.Standard });
        writer.Decoration(Decoration.Bold | Decoration.Dim | Decoration.Italic | Decoration.Underline | Decoration.SlowBlink | Decoration.RapidBlink | Decoration.Invert | Decoration.Conceal | Decoration.Strikethrough);
        await Assert.That(output.ToString()).IsEqualTo("\e[1;2;3;4;5;6;7;8;9m");
        foreach (var system in new[] { ColorSystem.Legacy, ColorSystem.Standard, ColorSystem.EightBit, ColorSystem.TrueColor, ColorSystem.NoColors })
        {
            writer.Capabilities = new AnsiCapabilities { Ansi = true, ColorSystem = system };
            writer.Foreground(new Color(1, 1, 1)).Background(new Color(1, 1, 1));
            writer.Foreground(Color.White).Background(Color.White);
        }

        writer.Capabilities = new AnsiCapabilities { Ansi = false };
        output.GetStringBuilder().Clear();
        writer.Write(42).WriteLine().WriteLine("plain").WriteLine("styled", Style.Plain).Style(Style.Plain).ResetStyle();
        await Assert.That(output.ToString()).IsEqualTo($"42{Environment.NewLine}plain{Environment.NewLine}styled{Environment.NewLine}");
        writer.Capabilities = new AnsiCapabilities { Ansi = true, Links = true, ColorSystem = ColorSystem.EightBit };
        writer.Style(new Style(Color.Red, Color.Blue, Decoration.Bold), new Link("https://example.org")).ResetStyle();
        writer.Background(Color.Red);
        await Assert.That(output.ToString().Contains("\e[48;5;9m", StringComparison.Ordinal)).IsTrue();
    }

    [Test]
    public async Task Capabilities_Respect_Explicit_Settings()
    {
        var settings = new AnsiWriterSettings { Ansi = AnsiSupport.Yes, ColorSystem = ColorSystemSupport.TrueColor };
        var capabilities = AnsiCapabilities.Create(TextWriter.Null, settings);
        await Assert.That(capabilities.Ansi).IsTrue();
        await Assert.That(capabilities.Links).IsTrue();
        await Assert.That(capabilities.AlternateBuffer).IsTrue();
        await Assert.That(capabilities.ColorSystem).IsEqualTo(ColorSystem.TrueColor);
        settings = new AnsiWriterSettings { Ansi = AnsiSupport.No };
        await Assert.That(AnsiCapabilities.Create(TextWriter.Null, settings).Ansi).IsFalse();
        await Assert.That(AnsiDetector.Detect(System.Console.Out, AnsiSupport.Detect, true, false).Ansi).IsFalse();
        await Assert.That(AnsiDetector.Detect(System.Console.Error, AnsiSupport.Detect, false, true).Ansi).IsFalse();
        await Assert.That(new AnsiWriter(TextWriter.Null).Capabilities).IsNotNull();
    }

    [Test]
    public async Task Markup_Writes_Lines_And_Highlights_Across_Style_Boundaries()
    {
        using var output = new StringWriter();
        var markup = new AnsiMarkup(new AnsiWriter(output, new AnsiCapabilities()));
        markup.WriteLine("[red]hello[/]");
        await Assert.That(output.ToString()).IsEqualTo($"hello{Environment.NewLine}");
        var source = "[red]before[/][blue]abc[/][green]def[/][yellow]ghi[/][red]after[/]";
        var highlighted = AnsiMarkup.Highlight(source, "bcdefg", new Style(decoration: Decoration.Bold));
        await Assert.That(AnsiMarkup.Remove(highlighted)).IsEqualTo("beforeabcdefghiafter");
        await Assert.That(AnsiMarkup.Parse(highlighted).Any(segment => segment.Text == "bcdefg" && segment.Style.Decoration == Decoration.Bold)).IsTrue();
    }
}
