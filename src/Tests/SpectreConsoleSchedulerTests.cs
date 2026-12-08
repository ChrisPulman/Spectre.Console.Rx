// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Reactive;
using System.Reactive.Disposables;

namespace Tests;

/// <summary>Tests for the Spectre console scheduler.</summary>
public sealed class SpectreConsoleSchedulerTests
{
    /// <summary>The maximum wait for test work to complete.</summary>
    private const int CompletionTimeoutSeconds = 5;

    /// <summary>The timeout for scheduled work to begin.</summary>
    private const int StartTimeoutSeconds = 2;

    /// <summary>The timeout for returning a scheduled subscription.</summary>
    private const int ScheduleTimeoutMilliseconds = 250;

    /// <summary>Verifies that scheduled work runs on the scheduler thread.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test.</returns>
    [Test]
    public async Task WhenWorkIsScheduled_ThenItRunsOnSchedulerThread()
    {
        using var scheduler = new SpectreConsoleScheduler();
        var completed = new TaskCompletionSource<int>(TaskCreationOptions.RunContinuationsAsynchronously);

        using var subscription = scheduler.Schedule(Unit.Default, (_, _) =>
        {
            completed.SetResult(Environment.CurrentManagedThreadId);
            return Disposable.Empty;
        });

        var scheduledThread = await completed.Task.WaitAsync(TimeSpan.FromSeconds(StartTimeoutSeconds));

        await Assert.That(scheduledThread).IsEqualTo(scheduler.ThreadId);
    }

    /// <summary>Verifies that scheduling from another thread does not wait for the scheduled action to finish.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test.</returns>
    [Test]
    public async Task WhenScheduledActionBlocks_ThenScheduleReturnsImmediately()
    {
        using var scheduler = new SpectreConsoleScheduler();
        using var started = new ManualResetEventSlim(false);
        using var release = new ManualResetEventSlim(false);
        IDisposable? scheduled = null;
        var released = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);

        var scheduleTask = Task.Run(() =>
            scheduler.Schedule(Unit.Default, (_, _) =>
            {
                started.Set();
                released.SetResult(release.Wait(TimeSpan.FromSeconds(CompletionTimeoutSeconds)));
                return Disposable.Empty;
            }));

        try
        {
            await Assert.That(started.Wait(TimeSpan.FromSeconds(StartTimeoutSeconds))).IsTrue();
            scheduled = await scheduleTask.WaitAsync(TimeSpan.FromMilliseconds(ScheduleTimeoutMilliseconds));
        }
        finally
        {
            release.Set();
        }

        scheduled.Dispose();
        await Assert.That(await released.Task).IsTrue();
    }
}
