// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace Tests;

/// <summary>Exercises prompt retries, editing, masking, and cancellation.</summary>
public sealed class PromptCoverageTests
{
    /// <summary>The RetryMessage fixture value.</summary>
    private const string RetryMessage = "Retry";

    /// <summary>The SecretValue fixture value.</summary>
    private const string SecretValue = "secret";

    /// <summary>Conversion and validation failures retry until an acceptable value arrives.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TextPromptRetriesConversionAndValidation()
    {
        using var console = new TestConsole();
        console.Input.PushTextWithEnter("invalid");
        console.Input.PushTextWithEnter("1");
        console.Input.PushTextWithEnter("2");
        const int minimum = 2;
        var prompt = new TextPrompt<int>("Number?").ValidationErrorMessage("Invalid number")
            .Validate(static value => value >= minimum, "Too small");
        await Assert.That(prompt.Show(console)).IsEqualTo(minimum);
        await Assert.That(console.Output.Contains("Invalid number", StringComparison.Ordinal)).IsTrue();
        await Assert.That(console.Output.Contains("Too small", StringComparison.Ordinal)).IsTrue();
    }

    /// <summary>A validator without an error uses the configured fallback message.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TextPromptUsesFallbackValidationMessage()
    {
        using var console = new TestConsole();
        console.Input.PushTextWithEnter("bad");
        console.Input.PushTextWithEnter("good");
        var prompt = new TextPrompt<string>("Value").ValidationErrorMessage(RetryMessage)
            .Validate(static value => value == "good" ? ValidationResult.Success() : ValidationResult.Error());
        await Assert.That(prompt.Show(console)).IsEqualTo("good");
        await Assert.That(console.Output.Contains(RetryMessage, StringComparison.Ordinal)).IsTrue();
    }

    /// <summary>Unknown choices retry and accepted choices return their original value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TextPromptRetriesInvalidChoice()
    {
        using var console = new TestConsole();
        console.Input.PushTextWithEnter("wrong");
        console.Input.PushTextWithEnter("YES");
        var prompt = new TextPrompt<string>("Choice").AddChoices(["yes", "no"])
            .InvalidChoiceMessage("Unknown choice").ChoicesStyle(Color.Red).DefaultValueStyle(Color.Blue);
        await Assert.That(prompt.Show(console)).IsEqualTo("yes");
        await Assert.That(console.Output.Contains("Unknown choice", StringComparison.Ordinal)).IsTrue();
    }

    /// <summary>Editable defaults enter the buffer and can be changed before submission.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TextPromptEditsDefaultAndClearsAnsiLine()
    {
        using var console = new TestConsole().EmitAnsiSequences();
        console.Input.PushKey(ConsoleKey.Backspace);
        console.Input.PushTextWithEnter("y");
        var prompt = new TextPrompt<string>("Value").DefaultValue("cat").EditableDefaultValue(true).ClearOnFinish();
        await Assert.That(prompt.Show(console)).IsEqualTo("cay");
        await Assert.That(console.Output.Contains("\u001b[2K", StringComparison.Ordinal)).IsTrue();
    }

    /// <summary>Empty input is returned when explicitly permitted.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TextPromptAllowsEmptyWithoutAnsiClear()
    {
        using var console = new TestConsole();
        console.Input.PushKey(ConsoleKey.Enter);
        var prompt = new TextPrompt<string>(string.Empty).AllowEmpty().HideChoices().HideDefaultValue().ClearOnFinish();
        await Assert.That(prompt.Show(console)).IsEqualTo(string.Empty);
    }

    /// <summary>Secret defaults display only the selected mask.</summary>
    /// <param name="mask">The optional mask character.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments('*')]
    [Arguments(null)]
    public async Task TextPromptMasksDefault(char? mask)
    {
        using var console = new TestConsole();
        console.Input.PushKey(ConsoleKey.Enter);
        var prompt = new TextPrompt<string>("Password").DefaultValue(SecretValue).Secret(mask);
        await Assert.That(prompt.Show(console)).IsEqualTo(SecretValue);
        await Assert.That(console.Output.Contains(SecretValue, StringComparison.Ordinal)).IsFalse();
    }

    /// <summary>Single key confirmation accepts either a choice or the configured default.</summary>
    /// <param name="character">The entered character.</param>
    /// <param name="expected">The expected answer.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments('Y', true)]
    [Arguments('n', false)]
    [Arguments(' ', false)]
    public async Task ConfirmationAcceptsSingleKey(char character, bool expected)
    {
        using var console = new TestConsole();
        console.Input.PushCharacter(character);
        var prompt = new ConfirmationPrompt("Continue?") { DefaultValue = false };
        _ = prompt.RequireEnter(false).HideChoices().ShowChoices().HideDefaultValue().ShowDefaultValue()
            .Yes('y').No('n').InvalidChoiceMessage(RetryMessage).ChoicesStyle(Color.Blue).DefaultValueStyle(Color.Green);
        await Assert.That(prompt.Show(console)).IsEqualTo(expected);
    }

    /// <summary>Console convenience methods preserve prompt values and conversion culture.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ConsolePromptConveniencesPreserveValues()
    {
        using var console = new TestConsole();
        const string question = "Value";
        const string value = "answer";
        var culture = System.Globalization.CultureInfo.InvariantCulture;
        console.Input.PushTextWithEnter(value);
        await Assert.That(AskSynchronously(console, question)).IsEqualTo(value);
        console.Input.PushTextWithEnter(value);
        await Assert.That(AskWithCultureSynchronously(console, question, culture)).IsEqualTo(value);
        console.Input.PushTextWithEnter(value);
        await Assert.That(await console.AskAsync<string>(question)).IsEqualTo(value);
        console.Input.PushTextWithEnter(value);
        await Assert.That(await console.AskAsync<string>(question, culture)).IsEqualTo(value);
        console.Input.PushKey(ConsoleKey.Enter);
        await Assert.That(ConfirmSynchronously(console, question)).IsTrue();
        console.Input.PushKey(ConsoleKey.Enter);
        await Assert.That(await console.ConfirmAsync(question, false)).IsFalse();
        console.Input.PushTextWithEnter(value);
        var prompt = new TextPrompt<string>(question).PromptStyle(Color.Red).WithConverter(null)
            .HideChoices().ShowChoices().HideDefaultValue().ShowDefaultValue().Secret().Secret(null);
        await Assert.That(console.Prompt(prompt)).IsEqualTo(value);
        console.Input.PushTextWithEnter(value);
        await Assert.That(await console.PromptAsync(prompt)).IsEqualTo(value);
    }

    /// <summary>Calls the synchronous prompt API from a synchronous context.</summary>
    /// <param name="console">The configured console.</param>
    /// <param name="question">The question to display.</param>
    /// <returns>The entered value.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static string AskSynchronously(IAnsiConsole console, string question) => console.Ask<string>(question);

    /// <summary>Calls the culture-aware synchronous prompt API.</summary>
    /// <param name="console">The configured console.</param>
    /// <param name="question">The question to display.</param>
    /// <param name="culture">The conversion culture.</param>
    /// <returns>The entered value.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static string AskWithCultureSynchronously(IAnsiConsole console, string question, System.Globalization.CultureInfo culture) => console.Ask<string>(question, culture);

    /// <summary>Calls the synchronous confirmation API.</summary>
    /// <param name="console">The configured console.</param>
    /// <param name="question">The question to display.</param>
    /// <returns>The chosen answer.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static bool ConfirmSynchronously(IAnsiConsole console, string question) => console.Confirm(question);
}
