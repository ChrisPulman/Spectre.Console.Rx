// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using ReactiveUI.Primitives;
using Spectre.Console.Rx;

namespace UsingSpectreDotConsole;

/// <summary>Demonstrates interactive console rendering features.</summary>
public static class SpectreConsoleOtherUsages
{
    /// <summary>The ChartWidth value used by the demonstration.</summary>
    private const int ChartWidth = 60;

    /// <summary>The MinimumAgeExclusive value used by the demonstration.</summary>
    private const int MinimumAgeExclusive = 10;

    /// <summary>The CompletionPercentage value used by the demonstration.</summary>
    private const int CompletionPercentage = 100;

    /// <summary>The MaximumAgeExclusive value used by the demonstration.</summary>
    private const int MaximumAgeExclusive = 123;

    /// <summary>Students rendered by the examples.</summary>
    private static readonly List<Student> Students = StudentsGenerator.GenerateStudents();

    /// <summary>Creates the student table.</summary>
    /// <returns>A Table.</returns>
    public static Table CreateStudentTable()
    {
        var table = new Table { Title = new("STUDENTS", "bold green"), };

        _ = table.AddColumns("[yellow]Id[/]", $"[{Color.Olive}]FirstName[/]", "[Fuchsia]Age[/]");

        foreach (var student in Students)
        {
            _ = table.AddRow(student.Id.ToString(), $"[red]{student.FirstName}[/]", $"[cyan]{student.Age}[/]");
        }

        AnsiConsole.Write(table);

        return table;
    }

    /// <summary>Writes the readable exception.</summary>
    public static void WriteReadableException()
    {
        try
        {
            using var stream = File.OpenRead("nofile.txt");
        }
        catch (FileNotFoundException ex)
        {
            AnsiConsole.WriteException(ex, ExceptionFormats.ShortenPaths | ExceptionFormats.ShortenMethods);
        }
    }

    /// <summary>Gets the age text prompt.</summary>
    /// <returns>A TextPrompt.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static TextPrompt<int> GetAgeTextPrompt() =>
        new TextPrompt<int>("[green]How old are you[/]?")
                .PromptStyle("green")
                .ValidationErrorMessage("[red]That's not a valid age[/]")
                .Validate(static age => age switch
                    {
                        <= MinimumAgeExclusive => ValidationResult.Error($"[red]You must be above {MinimumAgeExclusive} years[/]"),
                        >= MaximumAgeExclusive => ValidationResult.Error("[red]You must be younger than that[/]"),
                        _ => ValidationResult.Success(),
                    });

    /// <summary>Gets the hostel selection prompt.</summary>
    /// <returns>A SelectionPrompt.</returns>
    public static SelectionPrompt<string> GetHostelSelectionPrompt()
    {
        var hostels = StudentsGenerator.Hostels;

        return new SelectionPrompt<string>()
                 .Title("Choose a hostel")
                 .AddChoices(hostels);
    }

    /// <summary>Prompts the student.</summary>
    /// <returns>A Student.</returns>
    public static Student PromptStudent()
    {
        var student = new Student
        {
            FirstName = AnsiConsole.Ask<string>("[green]What's your First Name[/]?"),
            LastName = AnsiConsole.Ask<string>("[green]What's your Last Name[/]?"),

            Age = AnsiConsole.Prompt(GetAgeTextPrompt()),

            Hostel = AnsiConsole.Prompt(GetHostelSelectionPrompt()),
        };

        AnsiConsole.MarkupLine($"Alright [yellow]{student.FirstName?.EscapeMarkup()} {student.LastName?.EscapeMarkup()}[/], welcome!");

        return student;
    }

    /// <summary>Creates the hostel bar chart.</summary>
    /// <returns>A BarChart.</returns>
    public static BarChart CreateHostelBarChart()
    {
        var barChart = new BarChart()
        .Width(ChartWidth)
        .Label("[orange1 bold underline]Number of Students per Hostel[/]")
        .CenterLabel();

        var hostels = StudentsGenerator.Hostels;
        var colors = new List<Color> { Color.Red, Color.Fuchsia, Color.Blue, Color.Yellow, Color.Magenta1 };

        for (var i = 0; i < hostels.Length; i++)
        {
            var hostel = hostels[i];
            var color = colors[i];
            var count = 0;
            foreach (var student in Students)
            {
                if (student.Hostel == hostel)
                {
                    count++;
                }
            }

            _ = barChart.AddItem(hostel, count, color);
        }

        AnsiConsole.Write(barChart);

        return barChart;
    }

    /// <summary>Displays the progress.</summary>
    public static void DisplayProgress()
    {
        var incrementValue = CompletionPercentage / Students.Count;

        _ = AnsiConsoleRx.Progress()
            .SubscribePrimitives(ctx =>
            {
                var streamingTask = ctx.AddTask("Student Streaming");

                foreach (var x in StudentsGenerator.StreamStudentsFromDatabase())
                {
                    streamingTask.Increment(incrementValue);
                }

                ctx.Complete();
            });
    }

    /// <summary>Displays the figlet.</summary>
    /// <returns>A FigletText.</returns>
    public static FigletText DisplayFiglet()
    {
        var text = new FigletText("Beautify")
            .LeftJustified()
            .Color(Color.Orchid);

        AnsiConsole.Write(text);

        return text;
    }
}
