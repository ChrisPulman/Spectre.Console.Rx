// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using ReactiveUI.Primitives;
using ReactiveUI.Primitives.Signals;
using Spectre.Console.Rx;

namespace Progress;

/// <summary>Demonstrates the ProgressThreadExample application.</summary>
public static class Program
{
    /// <summary>The smoke test timeout.</summary>
    private const int SmokeTimeoutSeconds = 15;

    /// <summary>The normal execution timeout.</summary>
    private const int NormalTimeoutSeconds = 120;

    /// <summary>The smoke update interval.</summary>
    private const int SmokeIntervalMilliseconds = 10;

    /// <summary>Specifies the format count.</summary>
    private const int FormatCount = 100;

    /// <summary>Specifies the maximum delay seconds.</summary>
    private const int MaximumDelaySeconds = 5;

    /// <summary>The number of smoke test request batches.</summary>
    private const int SmokeBatchCount = 2;

    /// <summary>Specifies the concurrent requests.</summary>
    private const int ConcurrentRequests = 8;

    /// <summary>Defines the entry point of the application.</summary>
    /// <param name="args">Command line arguments, including --smoke-test.</param>
    /// <exception cref="TimeoutException">The example did not complete within its time limit.</exception>
    /// <exception cref="InvalidOperationException">The example sequence failed.</exception>
    public static void Main(string[] args)
    {
        var smokeTest = Array.Exists(args, static arg => arg == "--smoke-test");

        // The list of objects used as input to the REST API call
        var cfs = new List<string>();
        for (var i = 0; i < (smokeTest ? ConcurrentRequests * SmokeBatchCount : FormatCount); i++)
        {
            cfs.Add($"Custom Format {i}");
        }

        using var completed = new ManualResetEventSlim(false);
        Exception? error = null;

        // Some time later...
        using var subscription = AnsiConsoleRx.Progress()
            .AddTasks(ctx => new[]
            {
                ctx.AddTask("Deleting Custom Formats").MaxValue(cfs.Count),
            })
            .ObserveOn(AnsiConsoleRx.Scheduler)
            .SelectMany(ctx => CreateRequests(cfs, smokeTest)
                    .Merge(ConcurrentRequests)
                    .ObserveOn(SpectreConsoleScheduler.Instance)
                    .Do(_ => ctx.tasks[0].Increment(1))
                    .Select(static _ => RxVoid.Default)
                    .Finally(() =>
                    {
                        ctx.context.Complete();
                        AnsiConsole.MarkupLine("[blue]Done![/]"); // Render a message when the sequence completes
                    }))
            .Subscribe(
                static _ => { },
                ex =>
                {
                    error = ex;
                    completed.Set();
                },
                completed.Set);

        if (!completed.Wait(TimeSpan.FromSeconds(smokeTest ? SmokeTimeoutSeconds : NormalTimeoutSeconds)))
        {
            throw new TimeoutException("Progress thread example did not complete.");
        }

        if (error is not null)
        {
            throw new InvalidOperationException("Progress thread example failed.", error);
        }

        AnsiConsole.MarkupLine("ProgressThreadExample initialized.");
    }

    /// <summary>Creates one cancellable request per format.</summary>
    /// <param name="formats">The formats to delete.</param>
    /// <param name="smokeTest">Whether to use the shorter smoke-test delay.</param>
    /// <returns>The requests to subscribe to with bounded concurrency.</returns>
    private static IEnumerable<IObservable<string>> CreateRequests(IEnumerable<string> formats, bool smokeTest)
    {
        foreach (var format in formats)
        {
            yield return Signal.FromAsync(async ct =>
            {
                var delay = smokeTest
                    ? TimeSpan.FromMilliseconds(SmokeIntervalMilliseconds)
                    : TimeSpan.FromSeconds(RandomNumberGenerator.GetInt32(1, MaximumDelaySeconds));
                await Task.Delay(delay, ct).ConfigureAwait(false);
                return format;
            });
        }
    }
}
