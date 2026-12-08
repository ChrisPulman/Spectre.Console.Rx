// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Reactive.Concurrency;
using System.Reactive.Disposables;
using BenchmarkDotNet.Attributes;
using Microsoft.VSDiagnostics;

namespace Spectre.Console.Rx.Benchmarks;

/// <summary>Measures the cost of scheduling console work.</summary>
[System.Diagnostics.DebuggerDisplay("SpectreConsoleSchedulerBenchmarks: {Scheduler}")]
[CPUUsageDiagnoser]
public class SpectreConsoleSchedulerBenchmarks
{
    /// <summary>The DelayedActionCount value used by the demonstration.</summary>
    private const int DelayedActionCount = 100;

    /// <summary>The ImmediateActionCount value used by the demonstration.</summary>
    private const int ImmediateActionCount = 1000;

    /// <summary>Gets the scheduler measured by this suite.</summary>
    private static IScheduler Scheduler { get; } = SpectreConsoleScheduler.Instance;

    /// <summary>Starts the console scheduler before running the benchmarks.</summary>
    [GlobalSetup]
    public void GlobalSetup()
    {
        if (Scheduler is ISpectreConsoleScheduler s && !s.IsRunning)
        {
            s.Start();
        }
    }

    /// <summary>Schedules one immediate action.</summary>
    /// <returns>The scheduled action's cancellation handle.</returns>
    [Benchmark]
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public IDisposable Schedule_NoOp() => Scheduler.Schedule(0, static (sch, state) => Disposable.Empty);

    /// <summary>Schedules one thousand immediate actions.</summary>
    [Benchmark]
    public void Schedule_1000_NoOps()
    {
        using var d = new CompositeDisposable();
        for (var i = 0; i < ImmediateActionCount; i++)
        {
            d.Add(Scheduler.Schedule(i, static (sch, state) => Disposable.Empty));
        }
    }

    /// <summary>Schedules one hundred actions with a one-millisecond delay.</summary>
    [Benchmark]
    public void Schedule_With_DueTime_1ms_100_NoOps()
    {
        using var d = new CompositeDisposable();
        var due = TimeSpan.FromMilliseconds(1);
        for (var i = 0; i < DelayedActionCount; i++)
        {
            d.Add(Scheduler.Schedule(i, due, static (sch, state) => Disposable.Empty));
        }
    }
}
