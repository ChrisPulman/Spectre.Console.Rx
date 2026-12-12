// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using TUnit.Assertions.Extensions;

namespace Tests;

/// <summary>Tests for console input, output and dimensions.</summary>
public sealed class AnsiConsoleSettingsTests
{
    /// <summary>Rebinding a terminal output resumes automatic size detection.</summary>
    /// <returns>A task that completes after checking the replacement output dimensions.</returns>
    [Test]
    public async Task Out_ReplaceWithTerminal_PicksUpItsDimensions()
    {
        const int overriddenWidth = 100;
        const int overriddenHeight = 50;
        const int terminalWidth = 72;
        const int terminalHeight = 28;
        var profile = AnsiConsole.Create(new()).Profile;
        profile.Width = overriddenWidth;
        profile.Height = overriddenHeight;

        profile.Out = new SizedOutput(terminalWidth, terminalHeight) { IsTerminal = true };

        await Assert.That(profile.Width).IsEqualTo(terminalWidth);
        await Assert.That(profile.Height).IsEqualTo(terminalHeight);
    }

    /// <summary>A custom output must supply a writer.</summary>
    /// <returns>A task that completes after checking validation of the output contract.</returns>
    [Test]
    public async Task Create_MissingCustomWriter_ThrowsInvalidOperation()
    {
        var settings = new AnsiConsoleSettings { Out = new SizedOutput(1, 1) { Writer = null! } };

        await Assert.That(() => AnsiConsole.Create(settings)).ThrowsExactly<InvalidOperationException>();
    }

    /// <summary>A custom input source drives both kinds of prompts.</summary>
    /// <returns>A task that completes after both prompts have been checked.</returns>
    [Test]
    public async Task Create_CustomInput_UsesItForPrompts()
    {
        await using var output = new StringWriter();
        var input = new TestConsoleInput();
        input.PushTextWithEnter("Ada");
        input.PushTextWithEnter("Grace");
        var console = AnsiConsole.Create(new AnsiConsoleSettings
        {
            Ansi = AnsiSupport.No,
            ColorSystem = ColorSystemSupport.NoColors,
            Interactive = InteractionSupport.Yes,
            In = input,
            Out = new AnsiConsoleOutput(output),
        });

        var prompt = new TextPrompt<string>("Name?");
        await Assert.That(console.Input).IsSameReferenceAs(input);
        await Assert.That(prompt.Show(console)).IsEqualTo("Ada");
        await Assert.That(await console.PromptAsync(prompt)).IsEqualTo("Grace");
    }

    /// <summary>Clearing overrides uses the latest output dimensions.</summary>
    /// <returns>A task that completes after the dimensions have been checked.</returns>
    [Test]
    public async Task Profile_ResetSize_UsesCurrentOutputDimensions()
    {
        const int originalWidth = 65;
        const int originalHeight = 25;
        const int overrideWidth = 100;
        const int overrideHeight = 50;
        const int resizedWidth = 71;
        const int resizedHeight = 31;
        var output = new SizedOutput(originalWidth, originalHeight);
        var profile = AnsiConsole.Create(new AnsiConsoleSettings { Out = output }).Profile;
        profile.Width = overrideWidth;
        profile.Height = overrideHeight;
        output.Width = resizedWidth;
        output.Height = resizedHeight;

        await Assert.That((profile.Width, profile.Height)).IsEqualTo((overrideWidth, overrideHeight));

        profile.ResetSize();

        await Assert.That((profile.Width, profile.Height)).IsEqualTo((resizedWidth, resizedHeight));
    }

    /// <summary>Unavailable dimensions fall back to the normal terminal size.</summary>
    /// <returns>A task that completes after the defaults have been checked.</returns>
    [Test]
    public async Task Profile_NonPositiveOutputSize_UsesDefaultDimensions()
    {
        var profile = AnsiConsole.Create(new AnsiConsoleSettings { Out = new SizedOutput(0, -1) }).Profile;

        await Assert.That((profile.Width, profile.Height)).IsEqualTo((Constants.DefaultTerminalWidth, Constants.DefaultTerminalHeight));
    }

    /// <summary>Navigation and function keys have no text representation.</summary>
    /// <param name="key">The key to simulate.</param>
    /// <returns>A task that completes after reading and checking the key.</returns>
    [Test]
    [Arguments(ConsoleKey.UpArrow)]
    [Arguments(ConsoleKey.Delete)]
    [Arguments(ConsoleKey.F12)]
    public async Task PushKey_NonTextKey_ProducesNoCharacter(ConsoleKey key)
    {
        var input = new TestConsoleInput();
        input.PushKey(key);

        await Assert.That(await input.ReadKeyAsync(intercept: true, CancellationToken.None))
            .IsEqualTo(new ConsoleKeyInfo('\0', key, false, false, false));
    }

    /// <summary>A console output that reports configurable dimensions.</summary>
    /// <param name="width">The initial width.</param>
    /// <param name="height">The initial height.</param>
    private sealed class SizedOutput(int width, int height) : IAnsiConsoleOutput
    {
        /// <inheritdoc/>
        public TextWriter Writer { get; set; } = TextWriter.Null;

        /// <inheritdoc/>
        public bool IsTerminal { get; set; }

        /// <inheritdoc/>
        public int Width { get; set; } = width;

        /// <inheritdoc/>
        public int Height { get; set; } = height;

        /// <inheritdoc/>
        public void SetEncoding(System.Text.Encoding encoding)
        {
        }
    }
}
