// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Text;
using Spectre.Console.Rx.Rendering;
using TUnit.Assertions.Extensions;

namespace Tests;

/// <summary>Verifies legacy rendering against composed terminal operations.</summary>
public sealed class TerminalBackendCoverageTests
{
    /// <summary>Cursor moves preserve coordinates and skip redirected output.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task Cursor_MovesAndVisibility_UseTerminalCoordinates()
    {
        var terminal = new TerminalState();
        var cursor = new LegacyConsoleCursor(terminal.Operations);
        cursor.Show(true);
        await Assert.That(terminal.Visible).IsTrue();
        cursor.Show(false);
        await Assert.That(terminal.Visible).IsFalse();
        const int startLeft = 10;
        const int startTop = 20;
        const int up = 3;
        const int left = 4;
        const int right = 2;
        const CursorDirection unknownDirection = (CursorDirection)100;
        cursor.SetPosition(startLeft, startTop);
        cursor.Move(CursorDirection.Up, up);
        cursor.Move(CursorDirection.Down, 1);
        cursor.Move(CursorDirection.Left, left);
        cursor.Move(CursorDirection.Right, right);
        cursor.Move(CursorDirection.Up, 0);
        cursor.Move(unknownDirection, 1);
        const int expectedLeft = 8;
        const int expectedTop = 18;
        await Assert.That(terminal.Left).IsEqualTo(expectedLeft);
        await Assert.That(terminal.Top).IsEqualTo(expectedTop);
        terminal.Redirected = true;
        cursor.SetPosition(1, 1);
        cursor.Show(true);
        await Assert.That(terminal.Left).IsEqualTo(expectedLeft);
        await Assert.That(terminal.Visible).IsFalse();
    }

    /// <summary>Known terminal failures leave rendering usable.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task Cursor_KnownTerminalFailures_AreIgnored()
    {
        Exception[] failures = [new IOException(), new InvalidOperationException(), new ArgumentOutOfRangeException()];
        foreach (var failure in failures)
        {
            var terminal = new TerminalOperations { IsOutputRedirected = static () => false, SetCursorVisible = _ => throw failure };
            var cursor = new LegacyConsoleCursor(terminal);
            cursor.Show(true);
        }

        var unexpected = new LegacyConsoleCursor(new TerminalOperations { IsOutputRedirected = static () => false, SetCursorVisible = static _ => throw new NotSupportedException() });
        await Assert.That(() => unexpected.Show(true)).Throws<NotSupportedException>();
    }

    /// <summary>Clearing and styles use terminal operations while control codes remain hidden.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task LegacyBackend_ClearAndRender_PreservePositionAndStyles()
    {
        using var console = new TestConsole();
        console.Profile.Capabilities.ColorSystem = ColorSystem.Standard;
        var terminal = new TerminalState();
        var backend = new LegacyConsoleBackend(console, terminal.Operations);
        backend.Clear(false);
        const int initialLeft = 10;
        const int initialTop = 20;
        await Assert.That(terminal.Left).IsEqualTo(initialLeft);
        await Assert.That(terminal.Top).IsEqualTo(initialTop);
        backend.Clear(true);
        await Assert.That(terminal.Left).IsEqualTo(0);
        await Assert.That(terminal.Top).IsEqualTo(0);
        backend.Write(new SegmentsRenderable());
        await Assert.That(console.Output).IsEqualTo($"ab{Environment.NewLine}plain");
        await Assert.That(terminal.Foreground).IsEqualTo(ConsoleColor.Red);
        await Assert.That(terminal.Background).IsEqualTo(ConsoleColor.Blue);
        const int expectedResets = 2;
        await Assert.That(terminal.Resets).IsEqualTo(expectedResets);
        var called = false;
        backend.Write(_ => called = true);
        await Assert.That(called).IsFalse();
        backend.Cursor.Show(true);
        await Assert.That(terminal.Visible).IsTrue();
        console.Profile.Capabilities.ColorSystem = ColorSystem.NoColors;
        backend.Write(new Text("uncolored", new Style(Color.Green)));
        await Assert.That(terminal.Resets).IsEqualTo(expectedResets);
        await Assert.That(static () => new LegacyConsoleBackend(null!)).Throws<ArgumentNullException>();
    }

    /// <summary>Recoverable legacy failures are ignored and unexpected failures propagate.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task LegacyBackend_KnownTerminalFailures_AreIgnored()
    {
        using var console = new TestConsole();
        Exception[] failures = [new IOException(), new InvalidOperationException(), new UnauthorizedAccessException()];
        foreach (var failure in failures)
        {
            var backend = new LegacyConsoleBackend(console, new TerminalOperations { GetCursorLeft = () => throw failure });
            backend.Clear(true);
        }

        var unexpected = new LegacyConsoleBackend(console, new TerminalOperations { GetCursorLeft = static () => throw new NotSupportedException() });
        await Assert.That(() => unexpected.Clear(true)).Throws<NotSupportedException>();
    }

    /// <summary>Terminal dimensions fall back only for invalid values and IO failures.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task Dimensions_InvalidOrUnavailable_UseFallbacks()
    {
        const int fallback = 41;
        const int measured = 120;
        await Assert.That(ConsoleHelper.GetSafeWidth(static () => measured, fallback)).IsEqualTo(measured);
        await Assert.That(ConsoleHelper.GetSafeHeight(static () => measured, fallback)).IsEqualTo(measured);
        await Assert.That(ConsoleHelper.GetSafeWidth(static () => 0, fallback)).IsEqualTo(fallback);
        await Assert.That(ConsoleHelper.GetSafeHeight(static () => -1, fallback)).IsEqualTo(fallback);
        await Assert.That(ConsoleHelper.GetSafeWidth(static () => throw new IOException(), fallback)).IsEqualTo(fallback);
        await Assert.That(ConsoleHelper.GetSafeHeight(static () => throw new IOException(), fallback)).IsEqualTo(fallback);
        await Assert.That(static () => ConsoleHelper.GetSafeWidth(static () => throw new NotSupportedException(), fallback)).Throws<NotSupportedException>();
        await Assert.That(static () => ConsoleHelper.GetSafeHeight(static () => throw new NotSupportedException(), fallback)).Throws<NotSupportedException>();
    }

    /// <summary>Standard streams reflect their real redirection and support encoding.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task Output_StandardStreams_ReflectTerminalProperties()
    {
        var standardOut = new AnsiConsoleOutput(System.Console.Out);
        var standardError = new AnsiConsoleOutput(System.Console.Error);
        await Assert.That(standardOut.IsTerminal).IsEqualTo(!System.Console.IsOutputRedirected);
        await Assert.That(standardError.IsTerminal).IsEqualTo(!System.Console.IsErrorRedirected);
        var original = System.Console.OutputEncoding;
        try
        {
            standardOut.SetEncoding(Encoding.UTF8);
            new AnsiConsoleOutput(System.Console.Error).SetEncoding(Encoding.UTF8);
            await Assert.That(System.Console.OutputEncoding.CodePage).IsEqualTo(Encoding.UTF8.CodePage);
        }
        finally
        {
            System.Console.OutputEncoding = original;
        }
    }

    /// <summary>The native adapter preserves live terminal state when a terminal is attached.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task NativeAdapter_PreservesAttachedTerminalState()
    {
        var terminal = TerminalOperations.System;
        await Assert.That(terminal.IsOutputRedirected()).IsEqualTo(System.Console.IsOutputRedirected);
        if (terminal.IsOutputRedirected())
        {
            return;
        }

        await Assert.That(terminal.GetBufferWidth()).IsEqualTo(System.Console.BufferWidth);
        await Assert.That(terminal.GetWindowHeight()).IsEqualTo(System.Console.WindowHeight);
        var left = System.Console.CursorLeft;
        var top = System.Console.CursorTop;
        var foreground = System.Console.ForegroundColor;
        var background = System.Console.BackgroundColor;
        terminal.SetCursorLeft(left);
        terminal.SetCursorTop(top);
        terminal.SetCursorPosition(left, top);
        await Assert.That(terminal.GetCursorLeft()).IsEqualTo(left);
        await Assert.That(terminal.GetCursorTop()).IsEqualTo(top);
        terminal.SetForegroundColor(foreground);
        terminal.SetBackgroundColor(background);
        await Assert.That(System.Console.ForegroundColor).IsEqualTo(foreground);
        await Assert.That(System.Console.BackgroundColor).IsEqualTo(background);
        if (!OperatingSystem.IsWindows())
        {
            return;
        }

        var visible = System.Console.CursorVisible;
        terminal.SetCursorVisible(visible);
        await Assert.That(System.Console.CursorVisible).IsEqualTo(visible);
    }

    /// <summary>Produces control codes and adjacent styled text.</summary>
    private sealed class SegmentsRenderable : IRenderable
    {
        /// <inheritdoc/>
        public Measurement Measure(RenderOptions options, int maxWidth) => new(1, 1);

        /// <inheritdoc/>
        public IEnumerable<Segment> Render(RenderOptions options, int maxWidth) =>
        [
            Segment.Control("hidden"),
            new Segment("a", new Style(Color.Red, Color.Blue)),
            new Segment("b\n", new Style(Color.Red, Color.Blue)),
            new Segment("plain", Style.Plain),
        ];
    }

    /// <summary>Tracks operations on an in-memory terminal.</summary>
    private sealed class TerminalState
    {
        /// <summary>The initial horizontal coordinate.</summary>
        private const int InitialLeft = 10;

        /// <summary>The initial vertical coordinate.</summary>
        private const int InitialTop = 20;

        /// <summary>Initializes a new instance of the <see cref="TerminalState"/> class.</summary>
        public TerminalState() => Operations = new TerminalOperations
            {
                GetCursorLeft = () => Left,
                GetCursorTop = () => Top,
                SetCursorLeft = value => Left = value,
                SetCursorTop = value => Top = value,
                SetCursorPosition = (left, top) =>
                {
                    Left = left;
                    Top = top;
                },
                SetCursorVisible = value => Visible = value,
                IsOutputRedirected = () => Redirected,
                Clear = () =>
                {
                    Left = 0;
                    Top = 0;
                },
                ResetColor = () => Resets++,
                SetForegroundColor = value => Foreground = value,
                SetBackgroundColor = value => Background = value,
            };

        /// <summary>Gets the composed operations.</summary>
        public TerminalOperations Operations { get; }

        /// <summary>Gets or sets the horizontal position.</summary>
        public int Left { get; set; } = InitialLeft;

        /// <summary>Gets or sets the vertical position.</summary>
        public int Top { get; set; } = InitialTop;

        /// <summary>Gets or sets a value indicating whether the cursor is visible.</summary>
        public bool Visible { get; set; }

        /// <summary>Gets or sets a value indicating whether output is redirected.</summary>
        public bool Redirected { get; set; }

        /// <summary>Gets or sets the number of color resets.</summary>
        public int Resets { get; set; }

        /// <summary>Gets or sets the foreground color.</summary>
        public ConsoleColor Foreground { get; set; }

        /// <summary>Gets or sets the background color.</summary>
        public ConsoleColor Background { get; set; }
    }
}
