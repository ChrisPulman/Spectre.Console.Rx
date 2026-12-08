// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Spectre.Console.Rx;
using Spectre.Console.Rx.Json;

namespace UsingSpectreDotConsole;

/// <summary>Demonstrates basic console rendering features.</summary>
public static class SpectreConsoleBasicUsages
{
    /// <summary>The CalendarYear value used by the demonstration.</summary>
    private const int CalendarYear = 2023;

    /// <summary>The EventDay value used by the demonstration.</summary>
    private const int EventDay = 19;

    /// <summary>The CalendarMonth value used by the demonstration.</summary>
    private const int CalendarMonth = 11;

    /// <summary>Students rendered by the examples.</summary>
    private static readonly List<Student> Students = StudentsGenerator.GenerateStudents();

    /// <summary>Sets the color of the text.</summary>
    public static void SetTextColor()
    {
        AnsiConsole.Markup($"[bold blue]Hello[/] [italic green]{Students[1].FirstName}[/]!");
        AnsiConsole.Write(new Markup($"[underline #800080]{Students[2].FirstName}[/]"));
        AnsiConsole.MarkupLine($"[rgb(128,0,0)]{Students[3].FirstName}[/]");
    }

    /// <summary>Sets the color of the background.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void SetBackgroundColor() =>
        AnsiConsole.MarkupLine($"[red on yellow] Hello, {Students[4].LastName}![/]");

    /// <summary>Escapes the format characters.</summary>
    public static void EscapeFormatCharacters()
    {
        AnsiConsole.Markup($"[[{Students[3].FirstName}]]");
        AnsiConsole.MarkupLine($"[blue][[{Students[3].Hostel}]][/]");
        AnsiConsole.MarkupLine($"[{Students[3].Age}]".EscapeMarkup());
    }

    /// <summary>Beautifies the students data json.</summary>
    /// <returns>A Panel.</returns>
    public static Panel BeautifyStudentsDataJson()
    {
        var json = new JsonText(StudentsGenerator.ConvertStudentsToJson(Students));
        var panel = new Panel(json)
                .Header("Students")
                .HeaderAlignment(Justify.Center)
                .SquareBorder()
                .Collapse()
                .BorderColor(Color.LightSkyBlue1);

        AnsiConsole.Write(panel);

        return panel;
    }

    /// <summary>Pretties the print calendar.</summary>
    /// <returns>A Calendar.</returns>
    public static Calendar PrettyPrintCalendar()
    {
        var calendar = new Calendar(CalendarYear, CalendarMonth)
            .AddCalendarEvent(CalendarYear, CalendarMonth, EventDay)
            .HighlightStyle(Style.Parse("magenta bold"))
            .HeaderStyle(Style.Parse("purple"));

        AnsiConsole.Write(calendar);

        return calendar;
    }
}
