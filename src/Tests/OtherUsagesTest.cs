// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace Tests;

/// <summary>Tests for additional console rendering examples.</summary>
public class OtherUsagesTest
{
    /// <summary>The width used for the figlet snapshot.</summary>
    private const int ConsoleWidth = 100;

    /// <summary>Whens the student data is passed then render students table.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test.</returns>
    [Test]
    public async Task WhenStudentDataIsPassed_ThenRenderStudentsTable()
    {
        using var console = new TestConsole();
        console.Write(SpectreConsoleOtherUsages.CreateStudentTable());

        await ConsoleSnapshot.AssertMatchesAsync<OtherUsagesTest>(console.Output);
    }

    /// <summary>Whens the prompting student for age then return error if validation fails.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test.</returns>
    [Test]
    public async Task WhenPromptingStudentForAge_ThenReturnErrorIfValidationFails()
    {
        using var console = new TestConsole();
        console.Input.PushTextWithEnter("102");
        console.Input.PushTextWithEnter("ABC");
        console.Input.PushTextWithEnter("99");
        console.Input.PushTextWithEnter("22");

        _ = console.Prompt(SpectreConsoleOtherUsages.GetAgeTextPrompt());

        await ConsoleSnapshot.AssertMatchesAsync<OtherUsagesTest>(console.Output);
    }

    /// <summary>Whens the prompting student for hostel then display hotel selection prompt.</summary>
    /// <returns>The asynchronous test task.</returns>
    [Test]
    public async Task WhenPromptingStudentForHostel_ThenDisplayHotelSelectionPrompt()
    {
        using var console = new TestConsole();
        console.Profile.Capabilities.Interactive = true;
        console.Input.PushKey(ConsoleKey.Enter);

        var prompt = SpectreConsoleOtherUsages.GetHostelSelectionPrompt();
        _ = prompt.Show(console);

        await Assert.That(console.Output).Contains("Choose a hostel");
        await Assert.That(console.Output).Contains("Lincoln");
        await Assert.That(console.Output).Contains("Louisa");
        await Assert.That(console.Output).Contains("Laurent");
        await Assert.That(console.Output).Contains("George");
        await Assert.That(console.Output).Contains("Kennedy");
    }

    /// <summary>Whens the students data is passed then display bar chart.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test.</returns>
    [Test]
    public async Task WhenStudentsDataIsPassed_ThenDisplayBarChart()
    {
        using var console = new TestConsole();
        console.Write(SpectreConsoleOtherUsages.CreateHostelBarChart());

        await ConsoleSnapshot.AssertMatchesAsync<OtherUsagesTest>(console.Output);
    }

    /// <summary>Whens the display fig let is invoked then display figlet.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test.</returns>
    [Test]
    public async Task WhenDisplayFigLetIsInvoked_ThenDisplayFiglet()
    {
        using var console = new TestConsole().Width(ConsoleWidth);
        console.Write(SpectreConsoleOtherUsages.DisplayFiglet());

        await ConsoleSnapshot.AssertMatchesAsync<OtherUsagesTest>(console.Output);
    }
}
