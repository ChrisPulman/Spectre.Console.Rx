// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Reactive;
using System.Reactive.Linq;
using System.Threading;
using Spectre.Console.Rx;

namespace Live;

/// <summary>Demonstrates the LiveExample application.</summary>
public static class Program
{
    /// <summary>Specifies the pause delay.</summary>
    private const int PauseDelay = 400;

    /// <summary>Specifies the column delay.</summary>
    private const int ColumnDelay = 230;

    /// <summary>Specifies the title delay.</summary>
    private const int TitleDelay = 500;

    /// <summary>Specifies the row delay.</summary>
    private const int RowDelay = 70;

    /// <summary>Defines the entry point of the application.</summary>
    /// <exception cref="InvalidOperationException">The example sequence failed.</exception>
    public static void Main()
    {
        var table = new Table();
        using var completed = new ManualResetEventSlim(false);
        Exception? error = null;

        // Animate
        using var subscription = AnsiConsoleRx.Live(Align.Center(table), static ld => ld.AutoClear(false).Overflow(VerticalOverflow.Ellipsis).Cropping(VerticalOverflowCropping.Top))
            .ObserveOn(AnsiConsoleRx.Scheduler)
            .Do(ctx =>
            {
                // Columns
                ctx.Update(ColumnDelay, () => table.AddColumn("Release date"))
                .Update(ColumnDelay, () => table.AddColumn("Title"))
                .Update(ColumnDelay, () => table.AddColumn("Budget"))
                .Update(ColumnDelay, () => table.AddColumn("Opening Weekend"))
                .Update(ColumnDelay, () => table.AddColumn("Box office"))

                // Rows
                .Update(RowDelay, () => table.AddRow("May 25, 1977", "[yellow]Star Wars[/] [grey]Ep.[/] [u]IV[/]", "$11,000,000", "$1,554,475", "$775,398,007"))
                .Update(RowDelay, () => table.AddRow("May 21, 1980", "[yellow]Star Wars[/] [grey]Ep.[/] [u]V[/]", "$18,000,000", "$4,910,483", "$547,969,004"))
                .Update(RowDelay, () => table.AddRow("May 25, 1983", "[yellow]Star Wars[/] [grey]Ep.[/] [u]VI[/]", "$32,500,000", "$23,019,618", "$475,106,177"))
                .Update(RowDelay, () => table.AddRow("May 19, 1999", "[yellow]Star Wars[/] [grey]Ep.[/] [u]I[/]", "$115,000,000", "$64,810,870", "$1,027,044,677"))
                .Update(RowDelay, () => table.AddRow("May 16, 2002", "[yellow]Star Wars[/] [grey]Ep.[/] [u]II[/]", "$115,000,000", "$80,027,814", "$649,436,358"))
                .Update(RowDelay, () => table.AddRow("May 19, 2005", "[yellow]Star Wars[/] [grey]Ep.[/] [u]III[/]", "$113,000,000", "$108,435,841", "$850,035,635"))
                .Update(RowDelay, () => table.AddRow("Dec 18, 2015", "[yellow]Star Wars[/] [grey]Ep.[/] [u]VII[/]", "$245,000,000", "$247,966,675", "$2,068,223,624"))
                .Update(RowDelay, () => table.AddRow("Dec 15, 2017", "[yellow]Star Wars[/] [grey]Ep.[/] [u]VIII[/]", "$317,000,000", "$220,009,584", "$1,333,539,889"))
                .Update(RowDelay, () => table.AddRow("Dec 20, 2019", "[yellow]Star Wars[/] [grey]Ep.[/] [u]IX[/]", "$245,000,000", "$177,383,864", "$1,074,114,248"))

                // Column footer
                .Update(ColumnDelay, () => table.Columns[2].Footer("$1,633,000,000"))
                .Update(ColumnDelay, () => table.Columns[3].Footer("$928,119,224"))
                .Update(PauseDelay, () => table.Columns[4].Footer("$10,318,030,576"))

                // Column alignment
                .Update(ColumnDelay, () => table.Columns[2].RightAligned())
                .Update(ColumnDelay, () => table.Columns[3].RightAligned())
                .Update(PauseDelay, () => table.Columns[4].RightAligned())

                // Column titles
                .Update(RowDelay, () => table.Columns[0].Header("[bold]Release date[/]"))
                .Update(RowDelay, () => table.Columns[1].Header("[bold]Title[/]"))
                .Update(RowDelay, () => table.Columns[2].Header("[red bold]Budget[/]"))
                .Update(RowDelay, () => table.Columns[3].Header("[green bold]Opening Weekend[/]"))
                .Update(PauseDelay, () => table.Columns[4].Header("[blue bold]Box office[/]"))

                // Footers
                .Update(RowDelay, () => table.Columns[2].Footer("[red bold]$1,633,000,000[/]"))
                .Update(RowDelay, () => table.Columns[3].Footer("[green bold]$928,119,224[/]"))
                .Update(PauseDelay, () => table.Columns[4].Footer("[blue bold]$10,318,030,576[/]"))

                // Title
                .Update(TitleDelay, () => table.Title("Star Wars Movies"))
                .Update(PauseDelay, () => table.Title("[[ [yellow]Star Wars Movies[/] ]]"))

                // Borders
                .Update(ColumnDelay, () => table.BorderColor(Color.Yellow))
                .Update(ColumnDelay, () => table.MinimalBorder())
                .Update(ColumnDelay, () => table.SimpleBorder())
                .Update(ColumnDelay, () => table.SimpleHeavyBorder())

                // Caption
                .Update(PauseDelay, () => table.Caption("[[ [blue]THE END[/] ]]")).IsFinished();
            })
            .Select(static _ => Unit.Default)
            .Subscribe(
                static _ => { },
                ex =>
                {
                    error = ex;
                    completed.Set();
                },
                completed.Set);

        completed.Wait();

        if (error is not null)
        {
            throw new InvalidOperationException("Live example failed.", error);
        }
    }
}
