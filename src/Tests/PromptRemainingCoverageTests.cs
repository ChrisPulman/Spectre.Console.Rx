// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Spectre.Console.Rx.Rendering;

namespace Tests;

/// <summary>Exercises prompt facade forwarding, editing, and composed validation.</summary>
public sealed class PromptRemainingCoverageTests
{
    /// <summary>The question used by the prompts.</summary>
    private const string Question = "Value?";

    /// <summary>The value returned by text prompts.</summary>
    private const string Answer = "answer";

    /// <summary>Static convenience APIs use the configured console and preserve defaults.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task StaticPromptFacadeUsesConfiguredConsole()
    {
        using var console = new TestConsole();
        var original = AnsiConsole.Console;
        try
        {
            AnsiConsole.Console = console;
            await Assert.That(SynchronousFacade(console)).IsTrue();
            console.Input.PushTextWithEnter(Answer);
            await Assert.That(await AnsiConsole.PromptAsync(new TextPrompt<string>(Question))).IsEqualTo(Answer);
            console.Input.PushTextWithEnter(Answer);
            await Assert.That(await AnsiConsole.AskAsync<string>(Question)).IsEqualTo(Answer);
            console.Input.PushKey(ConsoleKey.Enter);
            await Assert.That(await AnsiConsole.AskAsync(Question, Answer)).IsEqualTo(Answer);
            console.Input.PushKey(ConsoleKey.Enter);
            await Assert.That(await AnsiConsole.ConfirmAsync(Question, false)).IsFalse();
            await Assert.That(static () => AnsiConsole.Prompt<string>(null!)).Throws<ArgumentNullException>();
            await Assert.That(static () => AnsiConsole.PromptAsync<string>(null!)).Throws<ArgumentNullException>();
        }
        finally
        {
            AnsiConsole.Console = original;
        }
    }

    /// <summary>Autocomplete cycles in either direction and returns the completed input.</summary>
    /// <param name="backwards">Whether to cycle backwards.</param>
    /// <returns>The assertion task.</returns>
    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task AutocompleteCyclesAndWraps(bool backwards)
    {
        using var console = new TestConsole();
        console.Input.PushText("al");
        var tab = new ConsoleKeyInfo('\t', ConsoleKey.Tab, backwards, false, false);
        console.Input.PushKey(tab);
        console.Input.PushKey(tab);
        console.Input.PushKey(tab);
        console.Input.PushKey(ConsoleKey.Enter);
        await Assert.That(await console.ReadLine(null, false, null, ["alpha", "alpine"])).IsEqualTo("alpha");
        await Assert.That(console.Output.Contains("alpine", StringComparison.Ordinal)).IsTrue();
    }

    /// <summary>Unmatched autocomplete leaves text intact and ignores control characters.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task AutocompleteWithoutMatchPreservesInput()
    {
        using var console = new TestConsole();
        console.Input.PushText("z");
        console.Input.PushKey(ConsoleKey.Tab);
        console.Input.PushKey(ConsoleKey.Enter);
        await Assert.That(await console.ReadLine(null, false, null, [Answer])).IsEqualTo("z");
    }

    /// <summary>Deleting wide characters erases both cells when masking is enabled.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task MaskedInputErasesWideCharacters()
    {
        using var console = new TestConsole().EmitAnsiSequences();
        console.Input.PushText("界");
        console.Input.PushKey(ConsoleKey.Backspace);
        console.Input.PushKey(ConsoleKey.Enter);
        await Assert.That(await console.ReadLine(null, true, '*')).IsEqualTo(string.Empty);
        await Assert.That(console.Output.Contains("\b \b\b \b", StringComparison.Ordinal)).IsTrue();
    }

    /// <summary>Validators stop at the first error and invoke later checks after success.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task ValidatorsComposeInRegistrationOrder()
    {
        const string firstError = "first";
        const string secondError = "second";
        var predicate = new TextPrompt<string>(Question)
            .Validate(static value => value != firstError, firstError)
            .Validate(static value => value != secondError, secondError);
        await Assert.That(predicate.Validator!(firstError).Message).IsEqualTo(firstError);
        await Assert.That(predicate.Validator!(secondError).Message).IsEqualTo(secondError);
        await Assert.That(predicate.Validator!(Answer).Successful).IsTrue();
        var result = new TextPrompt<string>(Question)
            .Validate(static value => value == firstError ? ValidationResult.Error(firstError) : ValidationResult.Success())
            .Validate(static value => value == secondError ? ValidationResult.Error(secondError) : ValidationResult.Success());
        await Assert.That(result.Validator!(firstError).Message).IsEqualTo(firstError);
        await Assert.That(result.Validator!(secondError).Message).IsEqualTo(secondError);
        await Assert.That(result.Validator!(Answer).Successful).IsTrue();
    }

    /// <summary>Leaf navigation wraps across group headings and search can recover after navigation.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task LeafNavigationAndSearchRecoverMatchingItem()
    {
        const string groupName = "group";
        const string second = "beta";
        const int pageSize = 3;
        const int firstLeaf = 1;
        const int secondLeaf = 2;
        var group = new ListPromptItem<string>(groupName);
        _ = group.AddChild(Answer);
        _ = group.AddChild(second);
        ListPromptItem<string>[] items = [group, .. group.Children];
        var state = new ListPromptState<string>(items, static value => value, pageSize, true, SelectionMode.Leaf, true, true, firstLeaf);
        _ = state.Update(new('\0', ConsoleKey.UpArrow, false, false, false));
        await Assert.That(state.Index).IsEqualTo(secondLeaf);
        _ = state.Update(new('\0', ConsoleKey.UpArrow, false, false, false));
        await Assert.That(state.Index).IsEqualTo(firstLeaf);
        _ = state.Update(new('\0', ConsoleKey.DownArrow, false, false, false));
        await Assert.That(state.Index).IsEqualTo(secondLeaf);
        _ = state.Update(new('\0', ConsoleKey.DownArrow, false, false, false));
        await Assert.That(state.Index).IsEqualTo(firstLeaf);
        _ = state.Update(new('a', ConsoleKey.A, false, false, false));
        _ = state.Update(new('\0', ConsoleKey.Home, false, false, false));
        _ = state.Update(new('\t', ConsoleKey.Tab, false, false, false));
        await Assert.That(state.Index).IsEqualTo(secondLeaf);
        var search = new ListPromptState<string>(items, static value => value, pageSize, false, SelectionMode.Independent, false, true, 0);
        _ = search.Update(new('b', ConsoleKey.B, false, false, false));
        _ = search.Update(new('\0', ConsoleKey.Home, false, false, false));
        _ = search.Update(new('\t', ConsoleKey.Tab, false, false, false));
        await Assert.That(search.Current.Data).IsEqualTo(second);
    }

    /// <summary>Default input rejects noninteractive reads and honours already cancelled reads.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task DefaultInputGuardsAndCancellation()
    {
        using var console = new TestConsole();
        console.Profile.Capabilities.Interactive = false;
        var input = new DefaultInput(console.Profile);
        await Assert.That(static () => new DefaultInput(null!)).Throws<ArgumentNullException>();
        await Assert.That(() => input.IsKeyAvailable()).Throws<InvalidOperationException>();
        await Assert.That(() => input.ReadKey(true)).Throws<InvalidOperationException>();
        await Assert.That(() => input.ReadKeyAsync(true, CancellationToken.None)).Throws<InvalidOperationException>();
        console.Profile.Capabilities.Interactive = true;
        using var cancellation = new CancellationTokenSource();
        await cancellation.CancelAsync();
        await Assert.That(await input.ReadKeyAsync(true, cancellation.Token)).IsNull();
        if (!System.Console.IsInputRedirected)
        {
            return;
        }

        await Assert.That(() => input.IsKeyAvailable()).Throws<InvalidOperationException>();
        await Assert.That(() => input.ReadKey(true)).Throws<InvalidOperationException>();
        await Assert.That(() => input.ReadKeyAsync(true, CancellationToken.None)).Throws<InvalidOperationException>();
    }

    /// <summary>A transient missing key is retried by text and selection prompts.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task PromptsRetryTransientMissingKeys()
    {
        using var output = new TestConsole();
        output.Profile.Capabilities.Interactive = true;
        var console = new TransientInputConsole(output);
        output.Input.PushTextWithEnter(Answer);
        await Assert.That(await console.ReadLine(null, false, null)).IsEqualTo(Answer);
        console.InputImpl.ReturnMissingKey = true;
        output.Input.PushKey(ConsoleKey.Enter);
        await Assert.That(await new SelectionPrompt<string>().AddChoices(Answer).ShowAsync(console, CancellationToken.None)).IsEqualTo(Answer);
    }

    /// <summary>A group heading is not submitted by the leaf-only strategy.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task LeafStrategyRejectsGroupSubmission()
    {
        const int pageSize = 3;
        var group = new ListPromptItem<string>(Question);
        _ = group.AddChild(Answer);
        var state = new ListPromptState<string>([group, .. group.Children], static value => value, pageSize, false, SelectionMode.Leaf, false, false, 0);
        IListPromptStrategy<string> strategy = new SelectionPrompt<string>().Mode(SelectionMode.Leaf);
        await Assert.That(strategy.HandleInput(new('\r', ConsoleKey.Enter, false, false, false), state)).IsEqualTo(ListPromptInputResult.None);
    }

    /// <summary>Clearing a completed prompt on a non-ANSI console emits no cursor controls.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task ClearOnFinishWithoutAnsiPreservesPlainOutput()
    {
        using var console = new TestConsole();
        console.Profile.Capabilities.Ansi = false;
        console.Input.PushTextWithEnter(Answer);
        await Assert.That(await new TextPrompt<string>(Question).ClearOnFinish().ShowAsync(console, CancellationToken.None)).IsEqualTo(Answer);
        await Assert.That(console.Output.Contains(Answer, StringComparison.Ordinal)).IsTrue();
        await Assert.That(console.Output.Contains('\u001b')).IsFalse();
    }

    /// <summary>Exercises synchronous static prompt APIs with queued input.</summary>
    /// <param name="console">The input console.</param>
    /// <returns>Whether each prompt returned the expected value.</returns>
    private static bool SynchronousFacade(TestConsole console)
    {
        console.Input.PushTextWithEnter(Answer);
        var prompted = AnsiConsole.Prompt(new TextPrompt<string>(Question));
        console.Input.PushTextWithEnter(Answer);
        var asked = AnsiConsole.Ask<string>(Question);
        console.Input.PushKey(ConsoleKey.Enter);
        var defaulted = AnsiConsole.Ask(Question, Answer);
        console.Input.PushKey(ConsoleKey.Enter);
        return prompted == Answer && asked == Answer && defaulted == Answer && AnsiConsole.Confirm(Question);
    }

    /// <summary>Composes a test output console with nullable key input.</summary>
    /// <param name="output">The console receiving output.</param>
    private sealed class TransientInputConsole(TestConsole output) : IAnsiConsole
    {
        /// <summary>Gets the input with a single missing key.</summary>
        public TransientInput InputImpl { get; } = new(output.Input);

        /// <inheritdoc/>
        public Profile Profile => output.Profile;

        /// <inheritdoc/>
        public IAnsiConsoleCursor Cursor => output.Cursor;

        /// <inheritdoc/>
        public IAnsiConsoleInput Input => InputImpl;

        /// <inheritdoc/>
        public IExclusivityMode ExclusivityMode => output.ExclusivityMode;

        /// <inheritdoc/>
        public RenderPipeline Pipeline => output.Pipeline;

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Clear(bool home) => output.Clear(home);

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Write(IRenderable renderable) => output.Write(renderable);

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteAnsi(Action<AnsiWriter> action) => output.WriteAnsi(action);
    }

    /// <summary>Returns one missing key before consuming the queued keys.</summary>
    /// <param name="input">The queued input.</param>
    private sealed class TransientInput(TestConsoleInput input) : IAnsiConsoleInput
    {
        /// <summary>Gets or sets a value indicating whether the next key is absent.</summary>
        public bool ReturnMissingKey { get; set; } = true;

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool IsKeyAvailable() => input.IsKeyAvailable();

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public ConsoleKeyInfo? ReadKey(bool intercept) => input.ReadKey(intercept);

        /// <inheritdoc/>
        public Task<ConsoleKeyInfo?> ReadKeyAsync(bool intercept, CancellationToken cancellationToken)
        {
            if (ReturnMissingKey)
            {
                ReturnMissingKey = false;
                return Task.FromResult<ConsoleKeyInfo?>(null);
            }

            return input.ReadKeyAsync(intercept, cancellationToken);
        }
    }
}
