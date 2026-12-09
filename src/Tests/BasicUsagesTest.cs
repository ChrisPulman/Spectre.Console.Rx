// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;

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

    /// <summary>Verifies that the static markup overloads write to the configured console.</summary>
    /// <returns>The asynchronous test task.</returns>
    [Test]
    public async Task Markup_StaticOverloads_RenderToConfiguredConsole()
    {
        const decimal amount = 1.5M;

        using var console = new TestConsole();
        var original = AnsiConsole.Console;
        try
        {
            AnsiConsole.Console = console;
            AnsiConsole.Markup("[blue]Literal[/]");
            AnsiConsole.Markup("[green] {0}[/]", "formatted");
            AnsiConsole.Markup(CultureInfo.GetCultureInfo("fr-FR"), "[yellow] {0}[/]", amount);
        }
        finally
        {
            AnsiConsole.Console = original;
        }

        await Assert.That(console.Output).IsEqualTo("Literal formatted 1,5");
    }

    /// <summary>Verifies that writing a string preserves literal braces.</summary>
    /// <returns>The asynchronous test task.</returns>
    [Test]
    public async Task Write_StringContainingBraces_RendersLiteralText()
    {
        using var console = new TestConsole();
        var original = AnsiConsole.Console;
        try
        {
            AnsiConsole.Console = console;
            AnsiConsole.Write("Use {name} for a placeholder.");
        }
        finally
        {
            AnsiConsole.Console = original;
        }

        await Assert.That(console.Output).IsEqualTo("Use {name} for a placeholder.");
    }

    /// <summary>Whens the json data is passed then render beautified students data json.</summary>
    /// <returns>A Task.</returns>
    [Test]
    public async Task WhenJsonDataIsPassed_ThenRenderBeautifiedStudentsDataJson()
    {
        using var console = new TestConsole().Size(new(ConsoleWidth, ConsoleHeight));
        console.Write(SpectreConsoleBasicUsages.BeautifyStudentsDataJson());

        await ConsoleSnapshot.AssertMatchesAsync<BasicUsagesTest>(console.Output);
    }

    /// <summary>Whens a calendar is created then pretty print calendar.</summary>
    /// <returns>A Task.</returns>
    [Test]
    public async Task WhenACalendarIsCreated_ThenPrettyPrintCalendar()
    {
        using var console = new TestConsole();
        console.Write(SpectreConsoleBasicUsages.PrettyPrintCalendar());

        await ConsoleSnapshot.AssertMatchesAsync<BasicUsagesTest>(console.Output);
    }
}
