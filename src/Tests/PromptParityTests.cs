// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace Tests;

/// <summary>Regression coverage for upstream prompt behavior.</summary>
public sealed class PromptParityTests
{
    /// <summary>Values in prompt details render as literal text.</summary>
    /// <returns>A task that completes after checking the displayed values.</returns>
    [Test]
    public async Task TextPromptEscapesDefaultAndChoices()
    {
        using var console = new TestConsole();
        console.Input.PushKey(ConsoleKey.Enter);
        const string literalValue = "[red]literal[/]";
        var prompt = new TextPrompt<string>("Value")
            .AddChoice(literalValue)
            .DefaultValue(literalValue);

        var result = prompt.Show(console);

        await Assert.That(result).IsEqualTo(literalValue);
        await Assert.That(console.Output.Contains("[[red]literal[/]]", StringComparison.Ordinal)).IsTrue();
        await Assert.That(console.Output.Contains("([red]literal[/])", StringComparison.Ordinal)).IsTrue();
    }

    /// <summary>Rejected whitespace clears the number of echoed display cells.</summary>
    /// <param name="whitespace">The rejected input.</param>
    /// <param name="secret">Whether input is hidden or masked.</param>
    /// <param name="mask">The display character for secret input.</param>
    /// <param name="erasedCells">The expected number of erased cells.</param>
    /// <returns>A task that completes after checking the retry.</returns>
    [Test]
    [Arguments("  ", false, '*', 2)]
    [Arguments("\u3000", false, '*', 2)]
    [Arguments("\u3000", true, '*', 1)]
    [Arguments("  ", true, null, 0)]
    public async Task TextPromptClearsRejectedWhitespace(string whitespace, bool secret, char? mask, int erasedCells)
    {
        using var console = new TestConsole();
        console.Input.PushTextWithEnter(whitespace);
        console.Input.PushTextWithEnter("value");
        var result = new TextPrompt<string>("Value") { IsSecret = secret, Mask = mask }.Show(console);

        await Assert.That(result).IsEqualTo("value");
        await Assert.That(console.Output.Split("\b \b").Length - 1).IsEqualTo(erasedCells);
    }

    /// <summary>An implicit default value for value types must not override the first choice.</summary>
    /// <param name="setDefault">Whether to explicitly select zero as the default.</param>
    /// <param name="expected">The expected value.</param>
    /// <returns>A task that completes after checking the chosen value.</returns>
    [Test]
    [Arguments(false, 1)]
    [Arguments(true, 0)]
    public async Task SelectionUsesOnlyExplicitDefault(bool setDefault, int expected)
    {
        using var console = new TestConsole();
        console.Profile.Capabilities.Interactive = true;
        console.Input.PushKey(ConsoleKey.Enter);
        var prompt = new SelectionPrompt<int>().AddChoices(1, 0);
        if (setDefault)
        {
            prompt.DefaultValue = 0;
        }

        await Assert.That(prompt.Show(console)).IsEqualTo(expected);
    }

    /// <summary>Multi selection also distinguishes unset and explicitly set value type defaults.</summary>
    /// <param name="setDefault">Whether to move the initial highlight to zero.</param>
    /// <param name="expected">The expected selected value.</param>
    /// <returns>A task that completes after checking the selection.</returns>
    [Test]
    [Arguments(false, 1)]
    [Arguments(true, 0)]
    public async Task MultiSelectionUsesOnlyExplicitDefault(bool setDefault, int expected)
    {
        using var console = new TestConsole();
        console.Profile.Capabilities.Interactive = true;
        console.Input.PushKey(ConsoleKey.Spacebar);
        console.Input.PushKey(ConsoleKey.Enter);
        var prompt = new MultiSelectionPrompt<int>().AddChoices(1, 0);
        if (setDefault)
        {
            prompt.DefaultValue = 0;
        }

        var result = prompt.Show(console);

        await Assert.That(result.Count).IsEqualTo(1);
        await Assert.That(result[0]).IsEqualTo(expected);
    }

    /// <summary>Tab cycles through matching choices and wraps back to the first.</summary>
    /// <param name="tabs">The number of Tab presses after entering the search text.</param>
    /// <param name="expected">The expected highlighted choice.</param>
    /// <returns>A task that completes after checking the chosen match.</returns>
    [Test]
    [Arguments(1, "Apricot")]
    [Arguments(2, "Apple")]
    public async Task SelectionCyclesSearchMatches(int tabs, string expected)
    {
        using var console = new TestConsole();
        console.Profile.Capabilities.Interactive = true;
        console.Input.PushCharacter('a');
        for (var index = 0; index < tabs; index++)
        {
            console.Input.PushKey(ConsoleKey.Tab);
        }

        console.Input.PushKey(ConsoleKey.Enter);
        var prompt = new SelectionPrompt<string> { SearchEnabled = true }.AddChoices("Apple", "Apricot", "Berry");

        await Assert.That(prompt.Show(console)).IsEqualTo(expected);
    }

    /// <summary>Cancellation restores cursor visibility after the prompt has hidden it.</summary>
    /// <returns>A task that completes after checking the cursor commands.</returns>
    [Test]
    public async Task SelectionCancellationRestoresCursor()
    {
        using var console = new TestConsole().EmitAnsiSequences();
        console.Profile.Capabilities.Interactive = true;
        using var cancellation = new CancellationTokenSource();
        await cancellation.CancelAsync();
        var cancelled = false;
        try
        {
            await new SelectionPrompt<string>().AddChoices("one", "two").ShowAsync(console, cancellation.Token);
        }
        catch (OperationCanceledException)
        {
            cancelled = true;
        }

        await Assert.That(cancelled).IsTrue();
        await Assert.That(console.Output.Contains("\u001b[?25l", StringComparison.Ordinal)).IsTrue();
        await Assert.That(console.Output.Contains("\u001b[?25h", StringComparison.Ordinal)).IsTrue();
    }
}
