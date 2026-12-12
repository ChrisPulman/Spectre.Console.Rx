// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections;
using System.Globalization;
using System.Reflection;
using System.Runtime.Loader;
using Spectre.Console.Rx.Rendering;
using TUnit.Assertions.Extensions;

namespace Tests;

/// <summary>Exercises plain text and HTML export through instance and global recorders.</summary>
public sealed class ConsoleRecordingTests
{
    /// <summary>The entry written after switching consoles.</summary>
    private const string SecondEntry = "second";

    /// <summary>The complete transcript spanning both consoles.</summary>
    private const string CombinedEntries = "firstsecond";

    /// <summary>The global recorder persists across repeated starts and console replacement.</summary>
    /// <returns>A task that completes after checking exports from isolated static state.</returns>
    [Test]
    public async Task GlobalRecording_UsesIsolatedStateAndPreservesWrites()
    {
        var context = new AssemblyLoadContext(nameof(GlobalRecording_UsesIsolatedStateAndPreservesWrites), isCollectible: true);
        try
        {
            var assembly = context.LoadFromAssemblyPath(typeof(AnsiConsole).Assembly.Location);
            var facade = assembly.GetType(typeof(AnsiConsole).FullName!, throwOnError: true)!;
            var console = facade.GetProperty(nameof(AnsiConsole.Console))!;
            var current = console.GetValue(null);
            var record = facade.GetMethod(nameof(AnsiConsole.Record))!;
            var write = facade.GetMethod(nameof(AnsiConsole.Write), [typeof(string)])!;

            _ = record.Invoke(null, null);
            _ = write.Invoke(null, ["first"]);
            _ = record.Invoke(null, null);
            console.SetValue(null, current);
            _ = write.Invoke(null, [SecondEntry]);

            var text = (string?)facade.GetMethod(nameof(AnsiConsole.ExportText))!.Invoke(null, null);
            var html = (string?)facade.GetMethod(nameof(AnsiConsole.ExportHtml))!.Invoke(null, null);
            var exportCustom = facade.GetMethod(nameof(AnsiConsole.ExportCustom))!;
            var encoderInterface = assembly.GetType(typeof(IAnsiConsoleEncoder).FullName!, throwOnError: true)!;
            var fixtureAssembly = context.LoadFromAssemblyPath(typeof(CountingEncoder).Assembly.Location);
            var proxyType = fixtureAssembly.GetType(typeof(CountingEncoder).FullName!, throwOnError: true)!;
            var encoder = DispatchProxy.Create(encoderInterface, proxyType);
            var custom = (string?)exportCustom.Invoke(null, [encoder]);
            await Assert.That(text).IsEqualTo(CombinedEntries);
            await Assert.That(html).Contains("<span>second</span>");
            await Assert.That(custom).IsEqualTo("2");
            var missingEncoder = await Assert.That(() => exportCustom.Invoke(null, [null])).ThrowsExactly<TargetInvocationException>();
            await Assert.That(missingEncoder?.InnerException).IsTypeOf<ArgumentNullException>();
        }
        finally
        {
            context.Unload();
        }
    }

    /// <summary>A cloned recorder preserves the recording while writing to a new console.</summary>
    /// <returns>A task that completes after checking the exported recording.</returns>
    [Test]
    public async Task Recorder_CloningToAnotherConsole_PreservesRecordedOutput()
    {
        using var first = new TestConsole();
        using var second = new TestConsole();
        using var original = first.CreateRecorder();
        original.Markup("[bold]first[/]");
        using var copy = original.Clone(second);
        copy.Write(SecondEntry);

        await Assert.That(ReferenceEquals(copy.Cursor, second.Cursor)).IsTrue();
        await Assert.That(ReferenceEquals(copy.Profile, second.Profile)).IsTrue();
        await Assert.That(copy.ExportText()).IsEqualTo(CombinedEntries);
        await Assert.That(copy.ExportHtml()).Contains("font-weight: bold");
        await Assert.That(second.Output).IsEqualTo(SecondEntry);
    }

    /// <summary>The global export methods require a recording before returning content.</summary>
    /// <returns>A task that completes after checking the three export entry points.</returns>
    [Test]
    public async Task Export_BeforeStartingGlobalRecording_Throws()
    {
        await Assert.That(static () => AnsiConsole.ExportText()).ThrowsExactly<InvalidOperationException>();
        await Assert.That(static () => AnsiConsole.ExportHtml()).ThrowsExactly<InvalidOperationException>();
        await Assert.That(static () => AnsiConsole.ExportCustom(new TextEncoder())).ThrowsExactly<InvalidOperationException>();
    }

    /// <summary>The recorder forwards console operations and exports decoration as HTML.</summary>
    /// <returns>A task that completes after checking text, style and delegated console state.</returns>
    [Test]
    public async Task Recorder_WritesWithStyle_ExportsTextAndCss()
    {
        using var console = new TestConsole();
        using var recorder = console.CreateRecorder();
        var decorated = new Style(Color.Red, Color.Blue, Decoration.Invert | Decoration.Dim | Decoration.Italic | Decoration.Underline | Decoration.Strikethrough);

        recorder.Clear(home: true);
        recorder.WriteAnsi(static _ => throw new InvalidOperationException("Raw ANSI is ignored by the recorder."));
        recorder.Write(new Text("line", decorated));
        recorder.WriteLine();
        recorder.Write(new Text("plain", new Style(Color.Red, decoration: Decoration.Dim)));
        recorder.WriteLine("another\nline");

        var html = recorder.ExportHtml();
        await Assert.That(html).Contains("background-color: #");
        await Assert.That(html).Contains("font-style: italic");
        await Assert.That(html).Contains("text-decoration: underline");
        await Assert.That(html).Contains("text-decoration: line-through");
        await Assert.That(recorder.ExportText()).Contains("another");
        await Assert.That(ReferenceEquals(recorder.Input, console.Input)).IsTrue();
        await Assert.That(ReferenceEquals(recorder.ExclusivityMode, console.ExclusivityMode)).IsTrue();
        await Assert.That(ReferenceEquals(recorder.Pipeline, console.Pipeline)).IsTrue();
    }

    /// <summary>Structured recording output preserves lines and ignores terminal-only control codes.</summary>
    /// <returns>A task that completes after checking both encoder outputs and capabilities.</returns>
    [Test]
    public async Task Recorder_EncodesSegments_WithoutTerminalControlCodes()
    {
        using var console = new TestConsole();
        using var recorder = new Recorder(console);
        var renderable = new RecordingRenderable();
        recorder.Write(renderable);

        await Assert.That(recorder.ExportText().ReplaceLineEndings("\n").TrimEnd('\n')).IsEqualTo("first\nsecond");
        var html = recorder.ExportHtml().ReplaceLineEndings("\n");
        await Assert.That(html).Contains("<span>first</span>\n<span>second</span>");
        await Assert.That(html).DoesNotContain("terminal-only");

        var capabilities = renderable.Capabilities!;
        await Assert.That(capabilities.ColorSystem).IsEqualTo(ColorSystem.TrueColor);
        await Assert.That(capabilities.Ansi || capabilities.Links || capabilities.Interactive || capabilities.AlternateBuffer)
            .IsFalse();
        await Assert.That(capabilities is EncoderCapabilities { IsTerminal: false, Legacy: false }).IsTrue();
        await Assert.That(capabilities.Unicode).IsTrue();
    }

    /// <summary>Counts entries supplied to the public encoder interface in the isolated load context.</summary>
    public class CountingEncoder : DispatchProxy
    {
        /// <inheritdoc/>
        protected override object? Invoke(MethodInfo? targetMethod, object?[]? args) => ((ICollection)args![1]!).Count.ToString(CultureInfo.InvariantCulture);
    }

    /// <summary>Emits custom segments to exercise encoder processing before terminal rendering.</summary>
    private sealed class RecordingRenderable : Renderable
    {
        /// <summary>Gets the capabilities used by the latest encoder.</summary>
        public IReadOnlyCapabilities? Capabilities { get; private set; }

        /// <inheritdoc/>
        protected override IEnumerable<Segment> Render(RenderOptions options, int maxWidth)
        {
            Capabilities = options.Capabilities;
            return [Segment.Control("terminal-only"), new("first\nsecond"), Segment.LineBreak];
        }
    }
}
