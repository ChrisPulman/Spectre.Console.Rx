// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Collections.Generic;
using System.Reactive;
using System.Reactive.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using Spectre.Console.Rx;

namespace Status;

/// <summary>Demonstrates the StatusExample application.</summary>
public static class Program
{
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
    /// <exception cref="InvalidOperationException">The example sequence failed.</exception>
    public static void Main()
    {
        using var completed = new ManualResetEventSlim(false);
        Exception? error = null;

        using var subscription = AnsiConsoleRx
            .Status(
                "[yellow]Initializing warp drive[/]",
                static p => p.AutoRefresh(true).Spinner(Spinner.Known.Default))
            .ObserveOn(AnsiConsoleRx.Scheduler)
            .SelectMany(RunStatusSequence)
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
    }

    /// <summary>Runs the warp drive initialization sequence.</summary>
    /// <param name="ctx">The active status context.</param>
    /// <returns>The initialization sequence.</returns>
    private static IObservable<Unit> RunStatusSequence(StatusContext ctx)
    {
        var warpSteps = CreateWarpSteps(ctx);

        return Observable
            .Concat(
                DelayThen(TimeSpan.FromMilliseconds(LongDelay), static () => WriteLogMessage("Starting gravimetric field displacement manifold")),
                DelayThen(TimeSpan.FromMilliseconds(ShortDelay), static () => WriteLogMessage("Warming up deuterium chamber")),
                DelayThen(TimeSpan.FromMilliseconds(MediumDelay), static () => WriteLogMessage("Generating antideuterium")),
                DelayThen(
                    TimeSpan.FromMilliseconds(LongDelay),
                    () =>
                    {
                        _ = ctx.Spinner(Spinner.Known.BouncingBar).Status("[bold blue]Unfolding warp nacelles[/]");
                        WriteLogMessage("Unfolding left warp nacelle");
                    }),
                DelayThen(
                    TimeSpan.FromMilliseconds(MediumDelay),
                    static () =>
                    {
                        WriteLogMessage("Left warp nacelle [green]online[/]");
                        WriteLogMessage("Unfolding right warp nacelle");
                    }),
                DelayThen(TimeSpan.FromMilliseconds(ShortDelay), static () => WriteLogMessage("Right warp nacelle [green]online[/]")),
                DelayThen(
                    TimeSpan.FromMilliseconds(LongDelay),
                    () =>
                    {
                        _ = ctx.Spinner(Spinner.Known.Star2).Status("[bold blue]Generating warp bubble[/]");
                    }),
                DelayThen(
                    TimeSpan.FromMilliseconds(LongDelay),
                    () =>
                    {
                        _ = ctx.Spinner(Spinner.Known.Star).Status("[bold blue]Stabilizing warp bubble[/]").Spinner(Spinner.Known.Monkey).Status("[bold blue]Performing safety checks[/]");
                        WriteLogMessage("Enabling interior dampening");
                    }),
                DelayThen(TimeSpan.FromMilliseconds(MediumDelay), static () => WriteLogMessage("Interior dampening [green]enabled[/]")),
                DelayThen(
                    TimeSpan.FromMilliseconds(LongDelay),
                    () =>
                    {
                        _ = ctx.Spinner(Spinner.Known.Moon);
                        WriteLogMessage("Preparing for warp");
                    }),
                Delay(TimeSpan.FromMilliseconds(ShortDelay)))
            .Concat(Observable.Concat(warpSteps))
            .Concat(Do(() =>
            {
                WriteLogMessage("[bold green]Crusing at Warp 9.8[/]");
                ctx.IsFinished();
            }));
    }

    /// <summary>Creates the ordered warp speed updates.</summary>
    /// <param name="ctx">The active status context.</param>
    /// <returns>The warp speed update sequences.</returns>
    private static IEnumerable<IObservable<Unit>> CreateWarpSteps(StatusContext ctx)
    {
        for (var warp = 1; warp <= WarpStepCount; warp++)
        {
            var speed = warp;
            yield return Do(() => ctx.Status($"[bold blue]Warp {speed}[/]")).Concat(Delay(TimeSpan.FromMilliseconds(WarpDelay)));
        }
    }

    /// <summary>Waits on the console scheduler.</summary>
    /// <param name="delay">The waiting duration.</param>
    /// <returns>The delayed signal.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static IObservable<Unit> Delay(TimeSpan delay) =>
        Observable.Timer(delay, AnsiConsoleRx.Scheduler).Select(static _ => Unit.Default);

    /// <summary>Runs an action after a delay.</summary>
    /// <param name="delay">The waiting duration.</param>
    /// <param name="action">The action to perform.</param>
    /// <returns>The delayed action sequence.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static IObservable<Unit> DelayThen(TimeSpan delay, Action action) =>
        Delay(delay).Do(_ => action());

    /// <summary>Runs an action when subscribed.</summary>
    /// <param name="action">The action to perform.</param>
    /// <returns>The deferred action sequence.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static IObservable<Unit> Do(Action action) =>
        Observable.Defer(() =>
        {
            action();
            return Observable.Return(Unit.Default, AnsiConsoleRx.Scheduler);
        });

    /// <summary>Writes a formatted status log message.</summary>
    /// <param name="message">The message to write.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void WriteLogMessage(string message) => AnsiConsole.MarkupLine($"[grey]LOG:[/] {message}[grey]...[/]");
}
