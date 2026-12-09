// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Threading;
using ReactiveUI.Primitives;
using ReactiveUI.Primitives.Disposables;
using ReactiveUI.Primitives.Signals;
using Spectre.Console.Rx;

namespace LiveTable;

/// <summary>Demonstrates the LiveTableExample application.</summary>
public static class Program
{
    /// <summary>The maximum finite workflow duration.</summary>
    private const int CompletionTimeoutSeconds = 60;

    /// <summary>The smoke workflow update count.</summary>
    private const int SmokeUpdateCount = 3;

    /// <summary>The deterministic smoke exchange rate.</summary>
    private const double SmokeExchangeRate = 1.25D;

    /// <summary>Specifies the random divisor.</summary>
    private const double RandomDivisor = 1_000_000D;

    /// <summary>Specifies the random resolution.</summary>
    private const int RandomResolution = 1_000_000;

    /// <summary>Specifies the green threshold.</summary>
    private const double GreenThreshold = 0.35D;

    /// <summary>Specifies the update interval.</summary>
    private const int UpdateInterval = 400;

    /// <summary>Specifies the rate numerator.</summary>
    private const int RateNumerator = 200;

    /// <summary>Specifies the rate scale.</summary>
    private const int RateScale = 320;

    /// <summary>Specifies the update count.</summary>
    private const int UpdateCount = 30;

    /// <summary>Specifies the initial number of rows.</summary>
    private const int NumberOfRows = 10;

    /// <summary>Contains the supported exchange currencies.</summary>
    private static readonly string[] Exchanges = [
            "SGD", "SEK", "PLN",
            "MYR", "EUR", "USD",
            "AUD", "JPY", "CNH",
            "HKD", "CAD", "INR",
            "DKK", "GBP", "RUB",
            "NZD", "MXN", "IDR",
            "TWD", "THB", "VND",
    ];

    /// <summary>Defines the entry point of the application.</summary>
    /// <param name="args">The command-line arguments.</param>
    /// <exception cref="InvalidOperationException">The example sequence failed.</exception>
    /// <exception cref="TimeoutException">The finite example did not complete.</exception>
    public static void Main(string[] args)
    {
        var smokeTest = args.Contains("--smoke-test", StringComparer.OrdinalIgnoreCase);
        var continuous = !smokeTest && args.Contains("--continuous", StringComparer.OrdinalIgnoreCase);
        using var exit = new CancellationTokenSource();
        using var completed = new ManualResetEventSlim(false);
        Exception? error = null;

        ConsoleCancelEventHandler cancelHandler = (_, eventArgs) => CancelExit(eventArgs, exit);
        Console.CancelKeyPress += cancelHandler;
        using var cancelRegistration = Scope.Create(cancelHandler, static handler => Console.CancelKeyPress -= handler);

        var table = new Table().Expand().BorderColor(Color.Grey);
        _ = table.AddColumn("[yellow]Source currency[/]").AddColumn("[yellow]Destination currency[/]").AddColumn("[yellow]Exchange rate[/]");
        AnsiConsole.MarkupLine(continuous
            ? "Press [yellow]CTRL+C[/] to exit"
            : $"Streaming [yellow]{UpdateCount}[/] exchange-rate updates");

        using var subscription = AnsiConsoleRx.Live(table, static p =>
            p.AutoClear(false)
            .Overflow(VerticalOverflow.Ellipsis)
            .Cropping(VerticalOverflowCropping.Bottom))
            .ObserveOn(AnsiConsoleRx.Scheduler)
            .SelectMany(ctx =>
            {
                // Add some initial rows
                foreach (var a in Enumerable.Range(0, NumberOfRows))
                {
                    AddExchangeRateRow(table, smokeTest);
                }

                ctx.Refresh();
                var ticks = Signal.Every(TimeSpan.FromMilliseconds(smokeTest ? 1 : UpdateInterval));
                if (!continuous)
                {
                    ticks = ticks.Take(smokeTest ? SmokeUpdateCount : UpdateCount);
                }

                return ticks
                    .TakeUntil(FromCancellation(exit.Token))
                    .ObserveOn(AnsiConsoleRx.Scheduler)
                    .Do(_ =>
                    {
                        // Continuously update the table
                        if (table.Rows.Count >= NumberOfRows)
                        {
                            table.Rows.RemoveAt(0);
                        }

                        AddExchangeRateRow(table, smokeTest);
                        ctx.Refresh();
                    })
                    .Select(static _ => RxVoid.Default)
                    .Finally(ctx.IsFinished);
            })
            .Subscribe(
                static _ => { },
                ex =>
                {
                    error = ex;
                    completed.Set();
                },
                completed.Set);

        WaitForCompletion(completed, continuous);

        ThrowIfFailed(error);

        AnsiConsole.WriteLine("LiveTableExample initialized.");
    }

    /// <summary>Reports an unsuccessful streaming workflow.</summary>
    /// <param name="error">The workflow failure.</param>
    /// <exception cref="InvalidOperationException">The workflow failed.</exception>
    private static void ThrowIfFailed(Exception? error)
    {
        if (error is not null)
        {
            throw new InvalidOperationException("Live table example failed.", error);
        }
    }

    /// <summary>Waits for a bounded or continuous workflow.</summary>
    /// <param name="completed">The completion signal.</param>
    /// <param name="continuous">Whether the workflow runs until canceled.</param>
    /// <exception cref="TimeoutException">The finite workflow did not complete.</exception>
    private static void WaitForCompletion(ManualResetEventSlim completed, bool continuous)
    {
        if (!completed.Wait(continuous ? Timeout.InfiniteTimeSpan : TimeSpan.FromSeconds(CompletionTimeoutSeconds)))
        {
            throw new TimeoutException("Live table example did not complete.");
        }
    }

    /// <summary>Handles a request to exit the example.</summary>
    /// <param name="eventArgs">The console cancellation event.</param>
    /// <param name="exit">The exit cancellation source.</param>
    private static void CancelExit(ConsoleCancelEventArgs eventArgs, CancellationTokenSource exit)
    {
        eventArgs.Cancel = true;
        exit.Cancel();
    }

    /// <summary>Observes cancellation of the supplied token.</summary>
    /// <param name="token">The cancellation token.</param>
    /// <returns>A sequence that signals cancellation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static IObservable<RxVoid> FromCancellation(CancellationToken token) =>
        Signal.Create<RxVoid>(observer =>
        {
            if (token.IsCancellationRequested)
            {
                observer.OnNext(RxVoid.Default);
                observer.OnCompleted();
                return Scope.Empty;
            }

            var registration = token.UnsafeRegister(
                static state =>
                {
                    var target = (IObserver<RxVoid>)state!;
                    target.OnNext(RxVoid.Default);
                    target.OnCompleted();
                },
                observer);

            return Scope.Create(registration.Dispose);
        });

    /// <summary>Adds a randomly generated exchange rate row.</summary>
    /// <param name="table">The table to update.</param>
    /// <param name="smokeTest">Whether to use a deterministic exchange rate.</param>
    private static void AddExchangeRateRow(Table table, bool smokeTest)
    {
        var (source, destination, rate) = smokeTest ? ("GBP", "USD", SmokeExchangeRate) : GetExchangeRate();
        _ = table.AddRow(source, destination, (smokeTest || (RandomNumberGenerator.GetInt32(RandomResolution) / RandomDivisor) > GreenThreshold) ? $"[green]{rate}[/]" : $"[red]{rate}[/]");
    }

    /// <summary>Generates a random currency pair and rate.</summary>
    /// <returns>The source, destination, and rate.</returns>
    private static (string Source, string Destination, double Rate) GetExchangeRate()
    {
        var source = Exchanges[RandomNumberGenerator.GetInt32(Exchanges.Length)];
        var dest = Exchanges[RandomNumberGenerator.GetInt32(Exchanges.Length)];
        var rate = RateNumerator / (((RandomNumberGenerator.GetInt32(RandomResolution) / RandomDivisor) * RateScale) + 1);

        while (source == dest)
        {
            dest = Exchanges[RandomNumberGenerator.GetInt32(Exchanges.Length)];
        }

        return (source, dest, rate);
    }
}
