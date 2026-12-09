// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using BenchmarkDotNet.Running;
using ReactiveUI.Primitives.Concurrency;
using ReactiveUI.Primitives.Disposables;
using Spectre.Console.Rx;
using Spectre.Console.Rx.Benchmarks;

namespace BenchmarkSuite1;

/// <summary>Runs the scheduler benchmark suite.</summary>
internal static class Program
{
    /// <summary>The maximum time to wait for the scheduler in a smoke run.</summary>
    private const int SchedulerTimeoutSeconds = 5;

    /// <summary>The project file BenchmarkDotNet uses to generate benchmark executables.</summary>
    private const string BenchmarkProject = "BenchmarkSuite1.csproj";

    /// <summary>Runs the benchmarks or checks the scheduler's benchmark paths in smoke mode.</summary>
    /// <param name="args">The command-line arguments.</param>
    /// <returns>The process exit code.</returns>
    private static async Task<int> Main(string[] args)
    {
        Directory.SetCurrentDirectory(FindBenchmarkProjectDirectory());

        if (args is ["--smoke-test"])
        {
            await RunSmokeTestAsync().ConfigureAwait(false);
            return 0;
        }

        var benchmarks = BenchmarkSwitcher.FromAssembly(typeof(Program).Assembly);
        var summaries = args.Length == 0 ? benchmarks.RunAll() : benchmarks.Run(args);
        foreach (var summary in summaries)
        {
            if (summary.HasCriticalValidationErrors)
            {
                return 1;
            }

            foreach (var report in summary.Reports)
            {
                if (!report.Success)
                {
                    return 1;
                }
            }
        }

        return 0;
    }

    /// <summary>Locates the benchmark project relative to the built assembly.</summary>
    /// <returns>The path to the benchmark project directory.</returns>
    /// <exception cref="DirectoryNotFoundException">The assembly is outside the benchmark project tree.</exception>
    private static string FindBenchmarkProjectDirectory()
    {
        for (var directory = new DirectoryInfo(AppContext.BaseDirectory); directory is not null; directory = directory.Parent)
        {
            if (File.Exists(Path.Combine(directory.FullName, BenchmarkProject)))
            {
                return directory.FullName;
            }
        }

        throw new DirectoryNotFoundException($"Run the benchmarks from a build of {BenchmarkProject} within the checkout.");
    }

    /// <summary>Exercises the benchmark methods and verifies that the scheduler drains their work.</summary>
    /// <returns>A task representing the smoke run.</returns>
    private static async Task RunSmokeTestAsync()
    {
        var benchmarks = new SpectreConsoleSchedulerBenchmarks();
        var scheduler = SpectreConsoleScheduler.Instance;
        try
        {
            benchmarks.GlobalSetup();
            using var scheduledAction = benchmarks.Schedule_NoOp();
            benchmarks.Schedule_1000_NoOps();
            benchmarks.Schedule_With_DueTime_1ms_100_NoOps();

            var drained = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            using var marker = scheduler.Schedule(drained, static (_, completion) =>
            {
                completion.SetResult();
                return Scope.Empty;
            });
            await drained.Task.WaitAsync(TimeSpan.FromSeconds(SchedulerTimeoutSeconds)).ConfigureAwait(false);
            AnsiConsole.WriteLine("BenchmarkSuite1 initialized.");
        }
        finally
        {
            scheduler.Stop();
        }
    }
}
