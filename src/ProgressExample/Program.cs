// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Threading;
using ReactiveUI.Primitives;
using ReactiveUI.Primitives.Signals;
using Spectre.Console.Rx;

namespace Progress;

/// <summary>Demonstrates reactive progress updates.</summary>
public static class Program
{
    /// <summary>The smoke test timeout.</summary>
    private const int SmokeTimeoutSeconds = 15;

    /// <summary>The normal execution timeout.</summary>
    private const int NormalTimeoutSeconds = 120;

    /// <summary>The smoke update interval.</summary>
    private const int SmokeIntervalMilliseconds = 10;

    /// <summary>The deterministic smoke increment.</summary>
    private const int SmokeIncrement = 25;

    /// <summary>The minimum task increment.</summary>
    private const int MinimumTaskIncrement = 2;

    /// <summary>The exclusive maximum task increment.</summary>
    private const int MaximumTaskIncrement = 10;

    /// <summary>The random resolution.</summary>
    private const double RandomResolution = 1_000_000D;

    /// <summary>The random sample count.</summary>
    private const int RandomSampleCount = 1_000_000;

    /// <summary>The log message probability.</summary>
    private const double LogMessageProbability = 0.1;

    /// <summary>The progress interval milliseconds.</summary>
    private const int ProgressIntervalMilliseconds = 100;

    /// <summary>The warp progress increment.</summary>
    private const int WarpProgressIncrement = 12;

    /// <summary>The task count.</summary>
    private const int TaskCount = 5;

    /// <summary>Defines the entry point of the application.</summary>
    /// <param name="args">Command line arguments, including --smoke-test.</param>
    /// <exception cref="InvalidOperationException">Thrown when <c>error is not null</c>.</exception>
    public static void Main(string[] args)
    {
        var smokeTest = Array.Exists(args, static arg => arg == "--smoke-test");
        AnsiConsole.MarkupLine("[yellow]Initializing warp drive[/]...");
        using var completed = new ManualResetEventSlim(false);
        Exception? error = null;
        using var subscription = AnsiConsoleRx.Progress(static p =>
            p.AutoClear(false)
            .Columns(new TaskDescriptionColumn(), new ProgressBarColumn(), new PercentageColumn(), new RemainingTimeColumn(), new SpinnerColumn()))
            .ObserveOn(AnsiConsoleRx.Scheduler)
            .SelectMany(ctx =>
            {
                var tasks = CreateTasks(ctx, smokeTest);
                var warpTask = ctx.AddTask("Going to warp", autoStart: false).IsIndeterminate();

                var primaryTasks = Signal
                    .Every(TimeSpan.FromMilliseconds(smokeTest ? SmokeIntervalMilliseconds : ProgressIntervalMilliseconds), AnsiConsoleRx.Scheduler)
                    .Do(_ =>
                    {
                        IncrementTasks(tasks, smokeTest);

                        if (!smokeTest && (RandomNumberGenerator.GetInt32(RandomSampleCount) / RandomResolution) < LogMessageProbability)
                        {
                            WriteLogMessage();
                        }
                    })
                    .TakeWhile(_ => !tasks.TrueForAll(static task => task.Task.IsFinished))
                    .Select(static _ => RxVoid.Default)
                    .IgnoreElements();

                var warpTaskProgress = Signal
                    .Lazy(() =>
                    {
                        warpTask.StartTask();
                        _ = warpTask.IsIndeterminate(false);

                        return Signal
                            .Every(TimeSpan.FromMilliseconds(smokeTest ? SmokeIntervalMilliseconds : ProgressIntervalMilliseconds), AnsiConsoleRx.Scheduler)
                            .Do(_ => warpTask.Increment(smokeTest ? SmokeIncrement : WarpProgressIncrement * (RandomNumberGenerator.GetInt32(RandomSampleCount) / RandomResolution)))
                            .TakeWhile(_ => !warpTask.IsFinished)
                            .Select(static _ => RxVoid.Default)
                            .IgnoreElements();
                    });

                var done = Signal.Start(static () => WriteLogMessage("[green]Done![/]"), AnsiConsoleRx.Scheduler);

                return primaryTasks
                    .Concat(warpTaskProgress)
                    .Concat(done)
                    .Finally(ctx.Complete);
            })
            .Subscribe(
                static _ => { },
                ex =>
                {
                    error = ex;
                    completed.Set();
                },
                completed.Set);

        WaitForCompletion(completed, smokeTest);

        if (error is not null)
        {
            throw new InvalidOperationException("Progress example failed.", error);
        }

        AnsiConsole.MarkupLine("ProgressExample initialized.");
    }

    /// <summary>Waits for completion within the selected time limit.</summary>
    /// <param name="completed">The completion signal.</param>
    /// <param name="smokeTest">Whether to use the smoke test time limit.</param>
    /// <exception cref="TimeoutException">The example did not complete within its time limit.</exception>
    private static void WaitForCompletion(ManualResetEventSlim completed, bool smokeTest)
    {
        if (!completed.Wait(TimeSpan.FromSeconds(smokeTest ? SmokeTimeoutSeconds : NormalTimeoutSeconds)))
        {
            throw new TimeoutException("Progress example did not complete.");
        }
    }

    /// <summary>Advances each primary task by a random fraction of its increment.</summary>
    /// <param name="tasks">The tasks and maximum increments.</param>
    /// <param name="smokeTest">Whether to use deterministic increments.</param>
    private static void IncrementTasks(List<(ProgressTask Task, int Delay)> tasks, bool smokeTest)
    {
        foreach (var (task, increment) in tasks)
        {
            task.Increment(smokeTest ? SmokeIncrement : (RandomNumberGenerator.GetInt32(RandomSampleCount) / RandomResolution) * increment);
        }
    }

    /// <summary>Creates the primary progress tasks.</summary>
    /// <param name="context">The active progress context.</param>
    /// <param name="smokeTest">Whether to use deterministic descriptions.</param>
    /// <returns>The tasks with their increments.</returns>
    private static List<(ProgressTask Task, int Delay)> CreateTasks(ProgressContext context, bool smokeTest)
    {
        var tasks = new List<(ProgressTask, int)>();
        while (tasks.Count < TaskCount)
        {
            if (smokeTest)
            {
                tasks.Add((context.AddTask($"Preparing subsystem {tasks.Count + 1}"), MinimumTaskIncrement));
            }
            else if (DescriptionGenerator.TryGenerate(out var name))
            {
                tasks.Add((context.AddTask(name), RandomNumberGenerator.GetInt32(MinimumTaskIncrement, MaximumTaskIncrement)));
            }
        }

        return tasks;
    }

    /// <summary>Writes a generated log message.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void WriteLogMessage() => AnsiConsole.MarkupLine(
            $"[grey]LOG:[/] {DescriptionGenerator.Generate()}[grey]...[/]");

    /// <summary>Writes a log message.</summary>
    /// <param name="message">The message to write.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void WriteLogMessage(string message) => AnsiConsole.MarkupLine(
            $"[grey]LOG:[/] {message}[grey]...[/]");
}
