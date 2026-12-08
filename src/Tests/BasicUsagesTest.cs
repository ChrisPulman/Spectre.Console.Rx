// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace Tests;

/// <summary>Tests for basic console rendering examples.</summary>
public class BasicUsagesTest
{
    /// <summary>The width used for rendering snapshots.</summary>
    private const int ConsoleWidth = 100;

    /// <summary>The height used for rendering snapshots.</summary>
    private const int ConsoleHeight = 25;

    /// <summary>The sample students used by rendering tests.</summary>
    private static readonly List<Student> Students = StudentsGenerator.GenerateStudents();

    /// <summary>Whens the format character is escaped then render text with square brackets.</summary>
    /// <returns>The asynchronous test task.</returns>
    [Test]
    public async Task WhenFormatCharacterIsEscaped_ThenRenderTextWithSquareBrackets()
    {
        using var console = new TestConsole();
        console.Markup($"[[{Students[3].FirstName}]][blue][[{Students[3].Hostel}]][/]");
        await Assert.That(console.Output).IsEqualTo("[Sabrina][George]");
    }

    /// <summary>Whens the json data is passed then render beautified students data json.</summary>
    /// <returns>A Task.</returns>
    [Test]
    public async Task WhenJsonDataIsPassed_ThenRenderBeautifiedStudentsDataJson()
    {
        var console = new TestConsole().Size(new(ConsoleWidth, ConsoleHeight));
        console.Write(SpectreConsoleBasicUsages.BeautifyStudentsDataJson());

        await Verify(console.Output);
    }

    /// <summary>Whens a calendar is created then pretty print calendar.</summary>
    /// <returns>A Task.</returns>
    [Test]
    public async Task WhenACalendarIsCreated_ThenPrettyPrintCalendar()
    {
        using var console = new TestConsole();
        console.Write(SpectreConsoleBasicUsages.PrettyPrintCalendar());

        await Verify(console.Output);
    }
}
