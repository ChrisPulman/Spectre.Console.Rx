// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Threading;
using ReactiveUI.Primitives;
using Spectre.Console.Rx;

namespace Live;

/// <summary>Demonstrates the LiveExample application.</summary>
public static class Program
{
    /// <summary>The maximum finite workflow duration.</summary>
    private const int CompletionTimeoutSeconds = 60;

    /// <summary>Specifies the pause delay.</summary>
    private const int PauseDelay = 400;

    /// <summary>Specifies the column delay.</summary>
    private const int ColumnDelay = 230;

    /// <summary>Specifies the title delay.</summary>
    private const int TitleDelay = 500;

    /// <summary>Specifies the row delay.</summary>
    private const int RowDelay = 70;

    /// <summary>Defines the entry point of the application.</summary>
    /// <param name="args">The command-line arguments.</param>
    /// <exception cref="InvalidOperationException">The example sequence failed.</exception>
    public static void Main(string[] args)
    {
        var smokeTest = args.Contains("--smoke-test", StringComparer.OrdinalIgnoreCase);
        var table = new Table();
        using var completed = new ManualResetEventSlim(false);
        Exception? error = null;

        // Animate
        using var subscription = AnsiConsoleRx.Live(Align.Center(table), static ld => ld.AutoClear(false).Overflow(VerticalOverflow.Ellipsis).Cropping(VerticalOverflowCropping.Top))
            .ObserveOn(AnsiConsoleRx.Scheduler)
            .Do(ctx =>
            {
                // Columns
                ctx.Update(smokeTest ? 0 : ColumnDelay, () => table.AddColumn("Release date"))
                .Update(smokeTest ? 0 : ColumnDelay, () => table.AddColumn("Title"))
                .Update(smokeTest ? 0 : ColumnDelay, () => table.AddColumn("Budget"))
                .Update(smokeTest ? 0 : ColumnDelay, () => table.AddColumn("Opening Weekend"))
                .Update(smokeTest ? 0 : ColumnDelay, () => table.AddColumn("Box office"))

                // Rows
                .Update(smokeTest ? 0 : RowDelay, () => table.AddRow("May 25, 1977", "[yellow]Star Wars[/] [grey]Ep.[/] [u]IV[/]", "$11,000,000", "$1,554,475", "$775,398,007"))
                .Update(smokeTest ? 0 : RowDelay, () => table.AddRow("May 21, 1980", "[yellow]Star Wars[/] [grey]Ep.[/] [u]V[/]", "$18,000,000", "$4,910,483", "$547,969,004"))
                .Update(smokeTest ? 0 : RowDelay, () => table.AddRow("May 25, 1983", "[yellow]Star Wars[/] [grey]Ep.[/] [u]VI[/]", "$32,500,000", "$23,019,618", "$475,106,177"))
                .Update(smokeTest ? 0 : RowDelay, () => table.AddRow("May 19, 1999", "[yellow]Star Wars[/] [grey]Ep.[/] [u]I[/]", "$115,000,000", "$64,810,870", "$1,027,044,677"))
                .Update(smokeTest ? 0 : RowDelay, () => table.AddRow("May 16, 2002", "[yellow]Star Wars[/] [grey]Ep.[/] [u]II[/]", "$115,000,000", "$80,027,814", "$649,436,358"))
                .Update(smokeTest ? 0 : RowDelay, () => table.AddRow("May 19, 2005", "[yellow]Star Wars[/] [grey]Ep.[/] [u]III[/]", "$113,000,000", "$108,435,841", "$850,035,635"))
                .Update(smokeTest ? 0 : RowDelay, () => table.AddRow("Dec 18, 2015", "[yellow]Star Wars[/] [grey]Ep.[/] [u]VII[/]", "$245,000,000", "$247,966,675", "$2,068,223,624"))
                .Update(smokeTest ? 0 : RowDelay, () => table.AddRow("Dec 15, 2017", "[yellow]Star Wars[/] [grey]Ep.[/] [u]VIII[/]", "$317,000,000", "$220,009,584", "$1,333,539,889"))
                .Update(smokeTest ? 0 : RowDelay, () => table.AddRow("Dec 20, 2019", "[yellow]Star Wars[/] [grey]Ep.[/] [u]IX[/]", "$245,000,000", "$177,383,864", "$1,074,114,248"))

                // Column footer
                .Update(smokeTest ? 0 : ColumnDelay, () => table.Columns[2].Footer("$1,633,000,000"))
                .Update(smokeTest ? 0 : ColumnDelay, () => table.Columns[3].Footer("$928,119,224"))
                .Update(smokeTest ? 0 : PauseDelay, () => table.Columns[4].Footer("$10,318,030,576"))

                // Column alignment
                .Update(smokeTest ? 0 : ColumnDelay, () => table.Columns[2].RightAligned())
                .Update(smokeTest ? 0 : ColumnDelay, () => table.Columns[3].RightAligned())
                .Update(smokeTest ? 0 : PauseDelay, () => table.Columns[4].RightAligned())

                // Column titles
                .Update(smokeTest ? 0 : RowDelay, () => table.Columns[0].Header("[bold]Release date[/]"))
                .Update(smokeTest ? 0 : RowDelay, () => table.Columns[1].Header("[bold]Title[/]"))
                .Update(smokeTest ? 0 : RowDelay, () => table.Columns[2].Header("[red bold]Budget[/]"))
                .Update(smokeTest ? 0 : RowDelay, () => table.Columns[3].Header("[green bold]Opening Weekend[/]"))
                .Update(smokeTest ? 0 : PauseDelay, () => table.Columns[4].Header("[blue bold]Box office[/]"))

                // Footers
                .Update(smokeTest ? 0 : RowDelay, () => table.Columns[2].Footer("[red bold]$1,633,000,000[/]"))
                .Update(smokeTest ? 0 : RowDelay, () => table.Columns[3].Footer("[green bold]$928,119,224[/]"))
                .Update(smokeTest ? 0 : PauseDelay, () => table.Columns[4].Footer("[blue bold]$10,318,030,576[/]"))

                // Title
                .Update(smokeTest ? 0 : TitleDelay, () => table.Title("Star Wars Movies"))
                .Update(smokeTest ? 0 : PauseDelay, () => table.Title("[[ [yellow]Star Wars Movies[/] ]]"))

                // Borders
                .Update(smokeTest ? 0 : ColumnDelay, () => table.BorderColor(Color.Yellow))
                .Update(smokeTest ? 0 : ColumnDelay, () => table.MinimalBorder())
                .Update(smokeTest ? 0 : ColumnDelay, () => table.SimpleBorder())
                .Update(smokeTest ? 0 : ColumnDelay, () => table.SimpleHeavyBorder())

                // Caption
                .Update(smokeTest ? 0 : PauseDelay, () => table.Caption("[[ [blue]THE END[/] ]]")).IsFinished();
            })
            .Select(static _ => RxVoid.Default)
            .Timeout(TimeSpan.FromSeconds(CompletionTimeoutSeconds))
            .Subscribe(
                static _ => { },
                ex =>
                {
                    error = ex;
                    completed.Set();
                },
                completed.Set);

        completed.Wait();

        ThrowIfFailed(error);

        AnsiConsole.WriteLine("LiveExample initialized.");
    }

    /// <summary>Reports an unsuccessful animation.</summary>
    /// <param name="error">The animation failure.</param>
    /// <exception cref="InvalidOperationException">The animation failed.</exception>
    private static void ThrowIfFailed(Exception? error)
    {
        if (error is not null)
        {
            throw new InvalidOperationException("Live example failed.", error);
        }
    }
}
