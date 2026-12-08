// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Reactive;
using System.Reactive.Linq;
using System.Security.Cryptography;
using ProgressDemo;
using Spectre.Console.Rx;

// NOTE: This code executes synchronously at the process boundary, but each demo is composed as
//       an observable subscription. Only one console context can be active at a time because the
//       console context is not thread safe.
const int MinimumTaskIncrement = 2;

const int MaximumTaskIncrement = 10;

const double RandomResolution = 1_000_000D;

const int RandomSampleCount = 1_000_000;

const double LogMessageProbability = 0.1;

const int ProgressIntervalMilliseconds = 100;

const int WarpProgressIncrement = 12;

const int TaskCount = 5;

const int ColumnUpdateMilliseconds = 230;

const int RowUpdateMilliseconds = 70;

const int HighlightUpdateMilliseconds = 400;

const int TitleUpdateMilliseconds = 500;

const int WarpStepMilliseconds = 500;

const int ShortStatusDelayMilliseconds = 1000;

const int MediumStatusDelayMilliseconds = 2000;

const int LongStatusDelayMilliseconds = 3000;

const int WarpStepCount = 9;

var table = new Table();

using var completed = new ManualResetEventSlim(false);

Exception? error = null;

using var subscription = Observable
    .Concat(
        RunStatusDemo(),
        Observable.Defer(() =>
        {
            WriteLogMessage("[bold green]Crusing at Warp 9[/]");
            return RunLiveDemo(table);
        }),
        Observable.Defer(static () =>
        {
            AnsiConsole.MarkupLine("[yellow]Initializing warp drive[/]...");
            return RunProgressDemo();
        }),
        Observable.Start(static () => WriteLogMessage("[green]Combined demo complete[/]"), AnsiConsoleRx.Scheduler))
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
    throw new InvalidOperationException("Combined example failed.", error);
}

static IObservable<Unit> RunStatusDemo() =>
    AnsiConsoleRx
        .Status(
            "[yellow]Initializing warp drive[/]",
            static p => p.AutoRefresh(true).Spinner(Spinner.Known.Default))
        .ObserveOn(AnsiConsoleRx.Scheduler)
        .SelectMany(RunStatusSequence);

static IObservable<Unit> RunLiveDemo(Table table) =>
    AnsiConsoleRx.Live(table, static ld => ld.AutoClear(false).Overflow(VerticalOverflow.Ellipsis).Cropping(VerticalOverflowCropping.Top))
        .ObserveOn(AnsiConsoleRx.Scheduler)
        .Do(ctx =>
        {
            // Columns
            ctx.Update(ColumnUpdateMilliseconds, () => table.AddColumn("Release date"))
            .Update(ColumnUpdateMilliseconds, () => table.AddColumn("Title"))
            .Update(ColumnUpdateMilliseconds, () => table.AddColumn("Budget"))
            .Update(ColumnUpdateMilliseconds, () => table.AddColumn("Opening Weekend"))
            .Update(ColumnUpdateMilliseconds, () => table.AddColumn("Box office"))

            // Rows
            .Update(RowUpdateMilliseconds, () => table.AddRow("May 25, 1977", "[yellow]Star Wars[/] [grey]Ep.[/] [u]IV[/]", "$11,000,000", "$1,554,475", "$775,398,007"))
            .Update(RowUpdateMilliseconds, () => table.AddRow("May 21, 1980", "[yellow]Star Wars[/] [grey]Ep.[/] [u]V[/]", "$18,000,000", "$4,910,483", "$547,969,004"))
            .Update(RowUpdateMilliseconds, () => table.AddRow("May 25, 1983", "[yellow]Star Wars[/] [grey]Ep.[/] [u]VI[/]", "$32,500,000", "$23,019,618", "$475,106,177"))
            .Update(RowUpdateMilliseconds, () => table.AddRow("May 19, 1999", "[yellow]Star Wars[/] [grey]Ep.[/] [u]I[/]", "$115,000,000", "$64,810,870", "$1,027,044,677"))
            .Update(RowUpdateMilliseconds, () => table.AddRow("May 16, 2002", "[yellow]Star Wars[/] [grey]Ep.[/] [u]II[/]", "$115,000,000", "$80,027,814", "$649,436,358"))
            .Update(RowUpdateMilliseconds, () => table.AddRow("May 19, 2005", "[yellow]Star Wars[/] [grey]Ep.[/] [u]III[/]", "$113,000,000", "$108,435,841", "$850,035,635"))
            .Update(RowUpdateMilliseconds, () => table.AddRow("Dec 18, 2015", "[yellow]Star Wars[/] [grey]Ep.[/] [u]VII[/]", "$245,000,000", "$247,966,675", "$2,068,223,624"))
            .Update(RowUpdateMilliseconds, () => table.AddRow("Dec 15, 2017", "[yellow]Star Wars[/] [grey]Ep.[/] [u]VIII[/]", "$317,000,000", "$220,009,584", "$1,333,539,889"))
            .Update(RowUpdateMilliseconds, () => table.AddRow("Dec 20, 2019", "[yellow]Star Wars[/] [grey]Ep.[/] [u]IX[/]", "$245,000,000", "$177,383,864", "$1,074,114,248"))

            // Column footer
            .Update(ColumnUpdateMilliseconds, () => table.Columns[2].Footer("$1,633,000,000"))
            .Update(ColumnUpdateMilliseconds, () => table.Columns[3].Footer("$928,119,224"))
            .Update(HighlightUpdateMilliseconds, () => table.Columns[4].Footer("$10,318,030,576"))

            // Column alignment
            .Update(ColumnUpdateMilliseconds, () => table.Columns[2].RightAligned())
            .Update(ColumnUpdateMilliseconds, () => table.Columns[3].RightAligned())
            .Update(HighlightUpdateMilliseconds, () => table.Columns[4].RightAligned())

            // Column titles
            .Update(RowUpdateMilliseconds, () => table.Columns[0].Header("[bold]Release date[/]"))
            .Update(RowUpdateMilliseconds, () => table.Columns[1].Header("[bold]Title[/]"))
            .Update(RowUpdateMilliseconds, () => table.Columns[2].Header("[red bold]Budget[/]"))
            .Update(RowUpdateMilliseconds, () => table.Columns[3].Header("[green bold]Opening Weekend[/]"))
            .Update(HighlightUpdateMilliseconds, () => table.Columns[4].Header("[blue bold]Box office[/]"))

            // Footers
            .Update(RowUpdateMilliseconds, () => table.Columns[2].Footer("[red bold]$1,633,000,000[/]"))
            .Update(RowUpdateMilliseconds, () => table.Columns[3].Footer("[green bold]$928,119,224[/]"))
            .Update(HighlightUpdateMilliseconds, () => table.Columns[4].Footer("[blue bold]$10,318,030,576[/]"))

            // Title
            .Update(TitleUpdateMilliseconds, () => table.Title("Star Wars Movies"))
            .Update(HighlightUpdateMilliseconds, () => table.Title("[[ [yellow]Star Wars Movies[/] ]]"))

            // Borders
            .Update(ColumnUpdateMilliseconds, () => table.BorderColor(Color.Yellow))
            .Update(ColumnUpdateMilliseconds, () => table.MinimalBorder())
            .Update(ColumnUpdateMilliseconds, () => table.SimpleBorder())
            .Update(ColumnUpdateMilliseconds, () => table.SimpleHeavyBorder())

            // Caption
            .Update(HighlightUpdateMilliseconds, () => table.Caption("[[ [blue]THE END[/] ]]"))

            // Finish animation and allow next animation to start
            .IsFinished();
        })
        .Select(static _ => Unit.Default);

static IObservable<Unit> RunProgressDemo() =>
    AnsiConsoleRx.Progress(static p =>
            p.AutoClear(false)
            .Columns(new TaskDescriptionColumn(), new ProgressBarColumn(), new PercentageColumn(), new RemainingTimeColumn(), new SpinnerColumn()))
        .ObserveOn(AnsiConsoleRx.Scheduler)
        .SelectMany(ctx =>
        {
            // Create some tasks
            var tasks = CreateTasks(ctx);
            var warpTask = ctx.AddTask("Going to warp", autoStart: false).IsIndeterminate();

            var primaryTasks = Observable
                .Interval(TimeSpan.FromMilliseconds(ProgressIntervalMilliseconds), AnsiConsoleRx.Scheduler)
                .Do(_ =>
                {
                    // Increment progress
                    foreach (var (task, increment) in tasks)
                    {
                        task.Increment((RandomNumberGenerator.GetInt32(RandomSampleCount) / RandomResolution) * increment);
                    }

                    // Write some random things to the terminal
                    if ((RandomNumberGenerator.GetInt32(RandomSampleCount) / RandomResolution) < LogMessageProbability)
                    {
                        GenerateLogMessage();
                    }
                })
                .TakeWhile(_ => !ctx.IsFinished)
                .Select(static _ => Unit.Default)
                .IgnoreElements();

            var warpTaskProgress = Observable
                .Defer(() =>
                {
                    // Now start the "warp" task
                    warpTask.StartTask();
                    _ = warpTask.IsIndeterminate(false);

                    return Observable
                        .Interval(TimeSpan.FromMilliseconds(ProgressIntervalMilliseconds), AnsiConsoleRx.Scheduler)
                        .Do(_ => warpTask.Increment(WarpProgressIncrement * (RandomNumberGenerator.GetInt32(RandomSampleCount) / RandomResolution)))
                        .TakeWhile(_ => !warpTask.IsFinished)
                        .Select(static _ => Unit.Default)
                        .IgnoreElements();
                });

            var done = Observable.Start(static () => WriteLogMessage("[green]Done![/]"), AnsiConsoleRx.Scheduler);

            return primaryTasks
                .Concat(warpTaskProgress)
                .Concat(done)
                .Finally(ctx.Complete);
        });

static IObservable<Unit> RunStatusSequence(StatusContext ctx)
{
    var warpSteps = new List<IObservable<Unit>>(WarpStepCount);
    for (var warp = 1; warp <= WarpStepCount; warp++)
    {
        var currentWarp = warp;
        warpSteps.Add(Do(() => ctx.Status($"[bold blue]Warp {currentWarp}[/]")).Concat(Delay(TimeSpan.FromMilliseconds(WarpStepMilliseconds))));
    }

    return Observable
        .Concat(
            DelayThen(TimeSpan.FromMilliseconds(LongStatusDelayMilliseconds), static () => WriteLogMessage("Starting gravimetric field displacement manifold")),
            DelayThen(TimeSpan.FromMilliseconds(ShortStatusDelayMilliseconds), static () => WriteLogMessage("Warming up deuterium chamber")),
            DelayThen(TimeSpan.FromMilliseconds(MediumStatusDelayMilliseconds), static () => WriteLogMessage("Generating antideuterium")),
            DelayThen(
                TimeSpan.FromMilliseconds(LongStatusDelayMilliseconds),
                () =>
                {
                    _ = ctx.Spinner(Spinner.Known.BouncingBar);
                    _ = ctx.Status("[bold blue]Unfolding warp nacelles[/]");
                    WriteLogMessage("Unfolding left warp nacelle");
                }),
            DelayThen(
                TimeSpan.FromMilliseconds(MediumStatusDelayMilliseconds),
                static () =>
                {
                    WriteLogMessage("Left warp nacelle [green]online[/]");
                    WriteLogMessage("Unfolding right warp nacelle");
                }),
            DelayThen(TimeSpan.FromMilliseconds(ShortStatusDelayMilliseconds), static () => WriteLogMessage("Right warp nacelle [green]online[/]")),
            DelayThen(
                TimeSpan.FromMilliseconds(LongStatusDelayMilliseconds),
                () =>
                {
                    _ = ctx.Spinner(Spinner.Known.Star2);
                    _ = ctx.Status("[bold blue]Generating warp bubble[/]");
                }),
            DelayThen(
                TimeSpan.FromMilliseconds(LongStatusDelayMilliseconds),
                () =>
                {
                    _ = ctx.Spinner(Spinner.Known.Star);
                    _ = ctx.Status("[bold blue]Stabilizing warp bubble[/]");
                    _ = ctx.Spinner(Spinner.Known.Monkey);
                    _ = ctx.Status("[bold blue]Performing safety checks[/]");
                    WriteLogMessage("Enabling interior dampening");
                }),
            DelayThen(TimeSpan.FromMilliseconds(MediumStatusDelayMilliseconds), static () => WriteLogMessage("Interior dampening [green]enabled[/]")),
            DelayThen(
                TimeSpan.FromMilliseconds(LongStatusDelayMilliseconds),
                () =>
                {
                    _ = ctx.Spinner(Spinner.Known.Moon);
                    WriteLogMessage("Preparing for warp");
                }),
            Delay(TimeSpan.FromMilliseconds(ShortStatusDelayMilliseconds)))
        .Concat(warpSteps.Concat())
        .Concat(Do(ctx.IsFinished));
}

static IObservable<Unit> Delay(TimeSpan delay) =>
    Observable.Timer(delay, AnsiConsoleRx.Scheduler).Select(static _ => Unit.Default);

static IObservable<Unit> DelayThen(TimeSpan delay, Action action) =>
    Delay(delay).Do(_ => action());

static IObservable<Unit> Do(Action action) =>
    Observable.Defer(() =>
    {
        action();
        return Observable.Return(Unit.Default, AnsiConsoleRx.Scheduler);
    });

static List<(ProgressTask Task, int Delay)> CreateTasks(ProgressContext context)
{
    var tasks = new List<(ProgressTask, int)>();
    while (tasks.Count < TaskCount)
    {
        if (DescriptionGenerator.TryGenerate(out var name))
        {
            tasks.Add((context.AddTask(name), RandomNumberGenerator.GetInt32(MinimumTaskIncrement, MaximumTaskIncrement)));
        }
    }

    return tasks;
}

static void GenerateLogMessage() => AnsiConsole.MarkupLine(
        $"[grey]LOG:[/] {DescriptionGenerator.Generate()}[grey]...[/]");

static void WriteLogMessage(string message) => AnsiConsole.MarkupLine($"[grey]LOG:[/] {message}[grey]...[/]");
