// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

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

    /// <summary>The delay before scheduled test work becomes due.</summary>
    private const int WorkDelayMilliseconds = 100;

    /// <summary>Verifies that scheduled work runs on the scheduler thread.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test.</returns>
    [Test]
    public async Task WhenWorkIsScheduled_ThenItRunsOnSchedulerThread()
    {
        using var scheduler = new SpectreConsoleScheduler();
        var completed = new TaskCompletionSource<int>(TaskCreationOptions.RunContinuationsAsynchronously);

        using var subscription = scheduler.Schedule(RxVoid.Default, (_, _) =>
        {
            completed.SetResult(Environment.CurrentManagedThreadId);
            return EmptyDisposable.Instance;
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
            scheduler.Schedule(RxVoid.Default, (_, _) =>
            {
                started.Set();
                released.SetResult(release.Wait(TimeSpan.FromSeconds(CompletionTimeoutSeconds)));
                return EmptyDisposable.Instance;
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

    /// <summary>Verifies that both due-time overloads dispatch on the console thread.</summary>
    /// <param name="absolute">Whether to schedule for an absolute time.</param>
    /// <returns>A task representing the test.</returns>
    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task WhenWorkIsDelayed_ThenItRunsOnSchedulerThread(bool absolute)
    {
        using var scheduler = new SpectreConsoleScheduler();
        var delay = TimeSpan.FromMilliseconds(WorkDelayMilliseconds);
        var completion = new TaskCompletionSource<int>(TaskCreationOptions.RunContinuationsAsynchronously);

        using var subscription = absolute
            ? scheduler.Schedule(completion, scheduler.Now + delay, Complete)
            : scheduler.Schedule(completion, delay, Complete);

        await Assert.That(await completion.Task.WaitAsync(TimeSpan.FromSeconds(CompletionTimeoutSeconds)))
            .IsEqualTo(scheduler.ThreadId);

        static IDisposable Complete(ISequencer _, TaskCompletionSource<int> completed)
        {
            completed.SetResult(Environment.CurrentManagedThreadId);
            return EmptyDisposable.Instance;
        }
    }

    /// <summary>Verifies that disposing scheduled work cancels it before the due time.</summary>
    /// <returns>A task representing the test.</returns>
    [Test]
    public async Task WhenDelayedWorkIsDisposed_ThenTheActionIsSkipped()
    {
        using var scheduler = new SpectreConsoleScheduler();
        var delay = TimeSpan.FromMilliseconds(WorkDelayMilliseconds);
        var invoked = false;
        var completed = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);

        var canceled = scheduler.Schedule(RxVoid.Default, delay, (_, _) =>
        {
            invoked = true;
            return EmptyDisposable.Instance;
        });
        canceled.Dispose();

        using var next = scheduler.Schedule(completed, delay + delay, static (_, completion) =>
        {
            completion.SetResult();
            return EmptyDisposable.Instance;
        });

        await completed.Task.WaitAsync(TimeSpan.FromSeconds(CompletionTimeoutSeconds));
        await Assert.That(invoked).IsFalse();
    }

    /// <summary>Verifies that shutdown from a scheduled callback can complete on the console thread.</summary>
    /// <returns>A task representing the test.</returns>
    [Test]
    public async Task WhenDisposedOnSchedulerThread_ThenShutdownCompletes()
    {
        var scheduler = new SpectreConsoleScheduler();
        var completed = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);

        try
        {
            using var shutdown = scheduler.Schedule(completed, (_, completion) =>
            {
                scheduler.Dispose();
                completion.SetResult();
                return EmptyDisposable.Instance;
            });

            await completed.Task.WaitAsync(TimeSpan.FromSeconds(StartTimeoutSeconds));
            await Assert.That(scheduler.IsRunning).IsFalse();
        }
        finally
        {
            if (!completed.Task.IsCompletedSuccessfully)
            {
                scheduler.Dispose();
            }
        }
    }
}
