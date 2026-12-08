// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Collections.Generic;
using System.Reactive;
using System.Reactive.Linq;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using Spectre.Console.Rx;

namespace Progress;

/// <summary>Demonstrates the ProgressThreadExample application.</summary>
public static class Program
{
    /// <summary>Specifies the format count.</summary>
    private const int FormatCount = 100;

    /// <summary>Specifies the maximum delay seconds.</summary>
    private const int MaximumDelaySeconds = 5;

    /// <summary>Specifies the concurrent requests.</summary>
    private const int ConcurrentRequests = 8;

    /// <summary>Defines the entry point of the application.</summary>
    /// <exception cref="InvalidOperationException">The example sequence failed.</exception>
    public static void Main()
    {
        // The list of objects used as input to the REST API call
        var cfs = new List<string>();
        for (var i = 0; i < FormatCount; i++)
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
            .SelectMany(ctx => cfs
                    .ToObservable()
                    .Select(item => Observable.FromAsync(
                        async ct =>
                        {
                            await Task.Delay(TimeSpan.FromSeconds(RandomNumberGenerator.GetInt32(1, MaximumDelaySeconds)), ct).ConfigureAwait(false);
                            return item;
                        },
                        AnsiConsoleRx.Scheduler))
                    .Merge(ConcurrentRequests)
                    .ObserveOn(SpectreConsoleScheduler.Instance)
                    .Do(_ => ctx.tasks[0].Increment(1))
                    .Select(static _ => Unit.Default)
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

        completed.Wait();

        if (error is not null)
        {
            throw new InvalidOperationException("Progress thread example failed.", error);
        }
    }
}
