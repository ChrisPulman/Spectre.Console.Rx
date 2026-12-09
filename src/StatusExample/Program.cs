// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using ReactiveUI.Primitives;
using ReactiveUI.Primitives.Signals;
using Spectre.Console.Rx;

namespace Status;

/// <summary>Demonstrates the StatusExample application.</summary>
public static class Program
{
    /// <summary>The maximum finite workflow duration.</summary>
    private const int CompletionTimeoutSeconds = 60;

    /// <summary>Specifies the long delay.</summary>
    private const int LongDelay = 3000;

    /// <summary>Specifies the short delay.</summary>
    private const int ShortDelay = 1000;

    /// <summary>Specifies the medium delay.</summary>
    private const int MediumDelay = 2000;

    /// <summary>Specifies the warp delay.</summary>
    private const int WarpDelay = 500;

    /// <summary>Specifies the warp step count.</summary>
    private const int WarpStepCount = 9;

    /// <summary>Defines the entry point of the application.</summary>
    /// <param name="args">The command-line arguments.</param>
    /// <exception cref="InvalidOperationException">The example sequence failed.</exception>
    public static void Main(string[] args)
    {
        var smokeTest = args.Contains("--smoke-test", StringComparer.OrdinalIgnoreCase);
        using var completed = new ManualResetEventSlim(false);
        Exception? error = null;

        using var subscription = AnsiConsoleRx
            .Status(
                "[yellow]Initializing warp drive[/]",
                static p => p.AutoRefresh(true).Spinner(Spinner.Known.Default))
            .ObserveOn(AnsiConsoleRx.Scheduler)
            .SelectMany(ctx => RunStatusSequence(ctx, smokeTest))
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

        if (error is not null)
        {
            throw new InvalidOperationException("Status example failed.", error);
        }

        AnsiConsole.WriteLine("StatusExample initialized.");
    }

    /// <summary>Runs the warp drive initialization sequence.</summary>
    /// <param name="ctx">The active status context.</param>
    /// <param name="smokeTest">Whether to use short deterministic delays.</param>
    /// <returns>The initialization sequence.</returns>
    private static IObservable<RxVoid> RunStatusSequence(StatusContext ctx, bool smokeTest)
    {
        var warpSteps = CreateWarpSteps(ctx, smokeTest);

        return Signal
            .Concat(
                DelayThen(GetDelay(LongDelay, smokeTest), static () => WriteLogMessage("Starting gravimetric field displacement manifold")),
                DelayThen(GetDelay(ShortDelay, smokeTest), static () => WriteLogMessage("Warming up deuterium chamber")),
                DelayThen(GetDelay(MediumDelay, smokeTest), static () => WriteLogMessage("Generating antideuterium")),
                DelayThen(
                    GetDelay(LongDelay, smokeTest),
                    () =>
                    {
                        _ = ctx.Spinner(Spinner.Known.BouncingBar).Status("[bold blue]Unfolding warp nacelles[/]");
                        WriteLogMessage("Unfolding left warp nacelle");
                    }),
                DelayThen(
                    GetDelay(MediumDelay, smokeTest),
                    static () =>
                    {
                        WriteLogMessage("Left warp nacelle [green]online[/]");
                        WriteLogMessage("Unfolding right warp nacelle");
                    }),
                DelayThen(GetDelay(ShortDelay, smokeTest), static () => WriteLogMessage("Right warp nacelle [green]online[/]")),
                DelayThen(
                    GetDelay(LongDelay, smokeTest),
                    () =>
                    {
                        _ = ctx.Spinner(Spinner.Known.Star2).Status("[bold blue]Generating warp bubble[/]");
                    }),
                DelayThen(
                    GetDelay(LongDelay, smokeTest),
                    () =>
                    {
                        _ = ctx.Spinner(Spinner.Known.Star).Status("[bold blue]Stabilizing warp bubble[/]").Spinner(Spinner.Known.Monkey).Status("[bold blue]Performing safety checks[/]");
                        WriteLogMessage("Enabling interior dampening");
                    }),
                DelayThen(GetDelay(MediumDelay, smokeTest), static () => WriteLogMessage("Interior dampening [green]enabled[/]")),
                DelayThen(
                    GetDelay(LongDelay, smokeTest),
                    () =>
                    {
                        _ = ctx.Spinner(Spinner.Known.Moon);
                        WriteLogMessage("Preparing for warp");
                    }),
                Delay(GetDelay(ShortDelay, smokeTest)))
            .Concat(Signal.Concat(warpSteps))
            .Concat(Do(() =>
            {
                WriteLogMessage("[bold green]Cruising at Warp 9.8[/]");
                ctx.IsFinished();
            }));
    }

    /// <summary>Creates the ordered warp speed updates.</summary>
    /// <param name="ctx">The active status context.</param>
    /// <param name="smokeTest">Whether to use short deterministic delays.</param>
    /// <returns>The warp speed update sequences.</returns>
    private static IEnumerable<IObservable<RxVoid>> CreateWarpSteps(StatusContext ctx, bool smokeTest)
    {
        for (var warp = 1; warp <= WarpStepCount; warp++)
        {
            var speed = warp;
            yield return Do(() => ctx.Status($"[bold blue]Warp {speed}[/]")).Concat(Delay(GetDelay(WarpDelay, smokeTest)));
        }
    }

    /// <summary>Chooses the animation delay.</summary>
    /// <param name="milliseconds">The normal delay.</param>
    /// <param name="smokeTest">Whether to shorten the delay.</param>
    /// <returns>The animation delay.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static TimeSpan GetDelay(int milliseconds, bool smokeTest) => TimeSpan.FromMilliseconds(smokeTest ? 1 : milliseconds);

    /// <summary>Waits on the console scheduler.</summary>
    /// <param name="delay">The waiting duration.</param>
    /// <returns>The delayed signal.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static IObservable<RxVoid> Delay(TimeSpan delay) =>
        Signal.After(delay, AnsiConsoleRx.Scheduler).Select(static _ => RxVoid.Default);

    /// <summary>Runs an action after a delay.</summary>
    /// <param name="delay">The waiting duration.</param>
    /// <param name="action">The action to perform.</param>
    /// <returns>The delayed action sequence.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static IObservable<RxVoid> DelayThen(TimeSpan delay, Action action) =>
        Delay(delay).Do(_ => action());

    /// <summary>Runs an action when subscribed.</summary>
    /// <param name="action">The action to perform.</param>
    /// <returns>The deferred action sequence.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static IObservable<RxVoid> Do(Action action) =>
        Signal.Lazy(() =>
        {
            action();
            return Signal.Emit(RxVoid.Default, AnsiConsoleRx.Scheduler);
        });

    /// <summary>Writes a formatted status log message.</summary>
    /// <param name="message">The message to write.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void WriteLogMessage(string message) => AnsiConsole.MarkupLine($"[grey]LOG:[/] {message}[grey]...[/]");
}
