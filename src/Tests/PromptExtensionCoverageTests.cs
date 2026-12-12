// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace Tests;

/// <summary>Exercises fluent configuration through observable prompt behavior.</summary>
public sealed class PromptExtensionCoverageTests
{
    /// <summary>A choice absent from the configured tree.</summary>
    private const string Missing = "missing";

    /// <summary>The Group fixture value.</summary>
    private const string Group = "group";

    /// <summary>The Third fixture value.</summary>
    private const string Third = "three";

    /// <summary>The Cancelled fixture value.</summary>
    private const string Cancelled = "cancelled";

    /// <summary>Selection cancellation returns a configured value after navigation.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SelectionConfigurationAndCancellation()
    {
        using var console = new TestConsole();
        console.Profile.Capabilities.Interactive = true;
        console.Input.PushKey(ConsoleKey.DownArrow);
        console.Input.PushKey(ConsoleKey.UpArrow);
        console.Input.PushKey(ConsoleKey.PageDown);
        console.Input.PushKey(ConsoleKey.PageUp);
        console.Input.PushKey(ConsoleKey.End);
        console.Input.PushKey(ConsoleKey.Home);
        console.Input.PushKey(ConsoleKey.Escape);
        const int pageSize = 3;
        var prompt = new SelectionPrompt<string>().Title("Pick").PageSize(pageSize).WrapAround()
            .HighlightStyle(Color.Red).MoreChoicesText("More").UseConverter(static value => value)
            .Mode(SelectionMode.Leaf).AddChoices((IEnumerable<string>)["one", "two"])
            .AddChoiceGroup(Group, Third, "four").AddChoiceGroup("other", (IEnumerable<string>)["five"])
            .DefaultValue("two").EnableSearch().DisableSearch().SearchPlaceholderText("Search").AddCancelResult(Cancelled);
        await Assert.That(prompt.Show(console)).IsEqualTo(Cancelled);
        await Assert.That(prompt.DefaultValue).IsEqualTo("two");
    }

    /// <summary>Search edits and wraps among matching choices before confirmation.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SelectionSearchEditsAndClears()
    {
        using var console = new TestConsole();
        console.Profile.Capabilities.Interactive = true;
        console.Input.PushText("zz");
        console.Input.PushKey(ConsoleKey.Backspace);
        console.Input.PushKey(ConsoleKey.Backspace);
        console.Input.PushCharacter('t');
        console.Input.PushKey(ConsoleKey.DownArrow);
        console.Input.PushKey(ConsoleKey.Enter);
        var prompt = new SelectionPrompt<string>().AddChoices("one", "two", Third).EnableSearch().WrapAround();
        await Assert.That(prompt.Show(console)).IsEqualTo(Third);
    }

    /// <summary>Preselection and group configuration preserve parent relationships.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MultiSelectionGroupsPreserveParents()
    {
        using var console = new TestConsole();
        console.Profile.Capabilities.Interactive = true;
        console.Input.PushKey(ConsoleKey.Enter);
        const int pageSize = 3;
        var prompt = new MultiSelectionPrompt<string>().Title("Pick").PageSize(pageSize).WrapAround()
            .HighlightStyle(Color.Red).MoreChoicesText("More").InstructionsText("Choose")
            .Mode(SelectionMode.Leaf).UseConverter(static value => value).NotRequired().Required()
            .AddChoices((IEnumerable<string>)["one", "two"]).AddChoices(Third, static item => item.Select())
            .AddChoiceGroup(Group, "four").AddChoiceGroup("other", (IEnumerable<string>)["five"])
            .Select("four").Select(Missing).DefaultValue(Third);
        var result = prompt.Show(console);
        await Assert.That(result.Contains(Third)).IsTrue();
        await Assert.That(result.Contains("four")).IsTrue();
        await Assert.That(prompt.GetParent("four")).IsEqualTo(Group);
        await Assert.That(new List<string>(prompt.GetParents("four"))[0]).IsEqualTo(Group);
        await Assert.That(prompt.GetParent("one")).IsNull();
        await Assert.That(() => new List<string>(prompt.GetParents(Missing))).Throws<ArgumentOutOfRangeException>();
    }

    /// <summary>All cancellation overloads return the requested replacement selection.</summary>
    /// <param name="overload">The cancellation configuration overload.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(0)]
    [Arguments(1)]
    [Arguments(2)]
    [Arguments(3)]
    public async Task MultiSelectionCancellationOverloads(int overload)
    {
        using var console = new TestConsole();
        console.Profile.Capabilities.Interactive = true;
        console.Input.PushKey(ConsoleKey.Escape);
        var prompt = new MultiSelectionPrompt<string>().AddChoices("one", "two");
        const int listOverload = 2;
        switch (overload)
        {
            case 0:
            {
                _ = prompt.AddCancelResult();
                break;
            }

            case 1:
            {
                _ = prompt.AddCancelResult(Cancelled);
                break;
            }

            case listOverload:
            {
                _ = prompt.AddCancelResult([Cancelled]);
                break;
            }

            default:
            {
                _ = prompt.AddCancelResult(static () => [Cancelled]);
                break;
            }
        }

        var result = prompt.Show(console);
        await Assert.That(result.Count).IsEqualTo(overload == 0 ? 0 : 1);
    }

    /// <summary>Page size configuration rejects unusably short pages.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SelectionRejectsSmallPages()
    {
        const int invalidPageSize = 2;
        await Assert.That(static () => new SelectionPrompt<string>().PageSize(invalidPageSize)).Throws<ArgumentException>();
        await Assert.That(static () => new MultiSelectionPrompt<string>().PageSize(invalidPageSize)).Throws<ArgumentException>();
    }

    /// <summary>Selecting a group toggles descendants and updates its ancestor state.</summary>
    /// <param name="mode">The selection mode.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(SelectionMode.Leaf)]
    [Arguments(SelectionMode.Independent)]
    public async Task MultiSelectionTogglesGroups(SelectionMode mode)
    {
        using var console = new TestConsole();
        console.Profile.Capabilities.Interactive = true;
        console.Input.PushKey(ConsoleKey.Enter);
        console.Input.PushKey(ConsoleKey.Spacebar);
        console.Input.PushKey(ConsoleKey.Spacebar);
        console.Input.PushKey(ConsoleKey.DownArrow);
        console.Input.PushKey(ConsoleKey.Spacebar);
        console.Input.PushKey(ConsoleKey.Enter);
        var prompt = new MultiSelectionPrompt<string>().AddChoiceGroup(Group, "child").Mode(mode);
        var result = prompt.Show(console);
        await Assert.That(result.Count).IsEqualTo(1);
        await Assert.That(result[0]).IsEqualTo("child");
    }

    /// <summary>List prompts explain unsupported console configurations and missing choices.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SelectionRejectsUnsupportedConsolesAndEmptyChoices()
    {
        using var console = new TestConsole();
        console.Profile.Capabilities.Interactive = false;
        var prompt = new SelectionPrompt<string>().AddChoices("one");
        await Assert.That(() => prompt.Show(console)).Throws<NotSupportedException>();
        console.Profile.Capabilities.Interactive = true;
        console.Profile.Capabilities.Ansi = false;
        await Assert.That(() => prompt.Show(console)).Throws<NotSupportedException>();
        console.Profile.Capabilities.Ansi = true;
        await Assert.That(() => new SelectionPrompt<string>().Show(console)).Throws<InvalidOperationException>();
    }

    /// <summary>Independent selections navigate all items and fit a short terminal.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IndependentSelectionFitsTerminalAndWraps()
    {
        using var console = new TestConsole();
        console.Profile.Capabilities.Interactive = true;
        const int height = 6;
        console.Profile.Height = height;
        console.Input.PushKey(ConsoleKey.UpArrow);
        console.Input.PushKey(ConsoleKey.DownArrow);
        console.Input.PushKey(ConsoleKey.PageDown);
        console.Input.PushKey(ConsoleKey.PageUp);
        console.Input.PushKey(ConsoleKey.End);
        console.Input.PushKey(ConsoleKey.Home);
        console.Input.PushKey(ConsoleKey.Enter);
        var prompt = new SelectionPrompt<string>().AddChoices("one", "two", Third, "four", "five")
            .Mode(SelectionMode.Independent).Title("Pick").WrapAround().DefaultValue(Missing);
        await Assert.That(prompt.Show(console)).IsEqualTo("one");
    }

    /// <summary>Optional multi selection returns an empty result after scrolling in a short terminal.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OptionalMultiSelectionFitsTerminal()
    {
        using var console = new TestConsole();
        console.Profile.Capabilities.Interactive = true;
        const int height = 6;
        console.Profile.Height = height;
        console.Input.PushKey(ConsoleKey.End);
        console.Input.PushKey(ConsoleKey.Enter);
        var prompt = new MultiSelectionPrompt<string>().AddChoices("one", "two", Third, "four", "five")
            .NotRequired().Title("Pick").DefaultValue(Missing);
        await Assert.That(prompt.Show(console).Count).IsEqualTo(0);
    }
}
