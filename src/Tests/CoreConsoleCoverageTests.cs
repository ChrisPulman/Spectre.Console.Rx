// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Text;
using TUnit.Assertions.Extensions;

namespace Tests;

/// <summary>Tests console backend commands and profile validation.</summary>
public sealed class CoreConsoleCoverageTests
{
    /// <summary>ANSI commands use the current output after a profile change.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task AnsiBackend_RebindsWriterAndEmitsCursorCommands()
    {
        await using var original = new StringWriter();
        await using var replacement = new StringWriter();
        var console = AnsiConsole.Create(new AnsiConsoleSettings { Ansi = AnsiSupport.Yes, Out = new AnsiConsoleOutput(original) });
        var backend = new AnsiConsoleBackend(console);
        await Assert.That(backend.Capabilities).IsSameReferenceAs(console.Profile.Capabilities);
        backend.Clear(false);
        var initial = original.ToString();
        console.Profile.Out = new AnsiConsoleOutput(replacement);
        backend.Clear(true);
        backend.Cursor.Show(true);
        backend.Cursor.Show(false);
        foreach (var direction in Enum.GetValues<CursorDirection>())
        {
            backend.Cursor.Move(direction, 1);
        }

        backend.Cursor.Move(CursorDirection.Up, 0);
        backend.Cursor.SetPosition(1, 1);
        backend.Write(new Text("rebound"));
        await Assert.That(original.ToString()).IsEqualTo(initial);
        await Assert.That(replacement.ToString()).Contains("\u001b[1A");
        await Assert.That(replacement.ToString()).Contains("\u001b[1B");
        await Assert.That(replacement.ToString()).Contains("\u001b[1C");
        await Assert.That(replacement.ToString()).Contains("\u001b[1D");
        await Assert.That(replacement.ToString()).Contains("rebound");
        await Assert.That(static () => new AnsiConsoleBackend(null!)).Throws<ArgumentNullException>();
        await Assert.That(static () => new AnsiConsoleCursor(null!)).Throws<ArgumentNullException>();
    }

    /// <summary>Profile changes validate values and propagate encoding.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task Profile_ValidatesMutationsAndTracksEnrichers()
    {
        var profile = new Profile(new AnsiConsoleOutput(TextWriter.Null), new Capabilities(), Encoding.UTF8);
        await Assert.That(string.Join(',', profile.Enrichers)).IsEqualTo("Default");
        profile.AddEnricher("custom");
        profile.AddEnricher("CUSTOM");
        await Assert.That(profile.Enrichers.Count).IsEqualTo(1);
        profile.Encoding = Encoding.ASCII;
        await Assert.That(profile.Encoding).IsSameReferenceAs(Encoding.ASCII);
        profile.Capabilities = new Capabilities { ColorSystem = ColorSystem.Standard };
        await Assert.That(profile.Supports(ColorSystem.Standard)).IsTrue();
        await Assert.That(profile.Supports(ColorSystem.TrueColor)).IsFalse();
        await Assert.That(() => profile.Width = 0).Throws<InvalidOperationException>();
        await Assert.That(() => profile.Height = 0).Throws<InvalidOperationException>();
        await Assert.That(() => profile.Out = null!).Throws<InvalidOperationException>();
        await Assert.That(() => profile.Encoding = null!).Throws<InvalidOperationException>();
        await Assert.That(() => profile.Capabilities = null!).Throws<InvalidOperationException>();
        await Assert.That(() => profile.AddEnricher(null!)).Throws<ArgumentNullException>();
        await Assert.That(static () => new Profile(null!, new Capabilities(), Encoding.UTF8)).Throws<ArgumentNullException>();
        await Assert.That(static () => new Profile(new AnsiConsoleOutput(TextWriter.Null), null!, Encoding.UTF8)).Throws<ArgumentNullException>();
        await Assert.That(static () => new Profile(new AnsiConsoleOutput(TextWriter.Null), new Capabilities(), null!)).Throws<ArgumentNullException>();
    }

    /// <summary>The legacy backend writes plain content and ignores ANSI callbacks.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task LegacyBackend_WritesTextAndIgnoresAnsiCallbacks()
    {
        await using var output = new StringWriter();
        var console = AnsiConsole.Create(new AnsiConsoleSettings { Out = new AnsiConsoleOutput(output), ColorSystem = ColorSystemSupport.NoColors });
        var backend = new LegacyConsoleBackend(console);
        backend.Write(new Text("legacy", new Style(Color.Red, Color.Blue)));
        var called = false;
        backend.Write(_ => called = true);
        await Assert.That(output.ToString()).IsEqualTo("legacy");
        await Assert.That(called).IsFalse();
        backend.Cursor.Move(CursorDirection.Up, 0);
        await Assert.That(static () => new LegacyConsoleBackend(null!)).Throws<ArgumentNullException>();
    }
}
