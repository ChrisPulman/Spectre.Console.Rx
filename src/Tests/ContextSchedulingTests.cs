// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace Tests;

/// <summary>Tests the scheduling extensions on the supported console contexts.</summary>
public sealed class ContextSchedulingTests
{
    /// <summary>The progress context can schedule synchronous and asynchronous actions until completion.</summary>
    /// <returns>A task that completes after checking the scheduled results.</returns>
    [Test]
    public async Task ProgressContext_SchedulesWorkAndStopsAtCompletion()
    {
        using var console = new TestConsole();
        await console.Progress().AutoRefresh(false).StartAsync(static async context =>
        {
            var task = context.AddTask("work");
            await context.Schedule(TimeSpan.Zero, task.StopTask);
            await Assert.That(context.IsFinished).IsTrue();

            var steps = 0;
            await context.Schedule(TimeSpan.Zero, () => steps > 0, () => steps++);
            await context.Schedule(() => steps > 1, _ => steps++);
            await context.Schedule(_ => { steps++; });
            await context.Schedule(_ =>
            {
                steps++;
                return Task.CompletedTask;
            });

            const int expectedSteps = 4;
            var result = await context.Schedule(scheduler => Task.FromResult((steps, scheduler)));
            await Assert.That(result.steps).IsEqualTo(expectedSteps);
            await Assert.That(ReferenceEquals(result.scheduler, SpectreConsoleScheduler.Instance)).IsTrue();
        });
    }

    /// <summary>The status context can schedule synchronous and asynchronous actions until completion.</summary>
    /// <returns>A task that completes after checking the scheduled results.</returns>
    [Test]
    public async Task StatusContext_SchedulesWorkAndStopsAtCompletion()
    {
        using var console = new TestConsole();
        await console.Status().AutoRefresh(false).StartAsync("Working", static async context =>
        {
            await context.Schedule(TimeSpan.Zero, context.Complete);
            await Assert.That(context.HasFinished()).IsTrue();

            var steps = 0;
            await context.Schedule(TimeSpan.Zero, () => steps > 0, () => steps++);
            await context.Schedule(() => steps > 1, _ => steps++);
            await context.Schedule(_ => { steps++; });
            await context.Schedule(_ =>
            {
                steps++;
                return Task.CompletedTask;
            });

            const int expectedSteps = 4;
            var result = await context.Schedule(scheduler => Task.FromResult((steps, scheduler)));
            await Assert.That(result.steps).IsEqualTo(expectedSteps);
            await Assert.That(ReferenceEquals(result.scheduler, SpectreConsoleScheduler.Instance)).IsTrue();
        });
    }

    /// <summary>The live context can schedule synchronous and asynchronous actions until completion.</summary>
    /// <returns>A task that completes after checking the scheduled results.</returns>
    [Test]
    public async Task LiveContext_SchedulesWorkAndStopsAtCompletion()
    {
        using var console = new TestConsole();
        await console.Live(new Text("Live")).AutoClear(false).StartAsync(static async context =>
        {
            await context.Schedule(TimeSpan.Zero, context.Complete);
            await Assert.That(context.HasFinished()).IsTrue();

            var steps = 0;
            await context.Schedule(TimeSpan.Zero, () => steps > 0, () => steps++);
            await context.Schedule(() => steps > 1, _ => steps++);
            await context.Schedule(_ => { steps++; });
            await context.Schedule(_ =>
            {
                steps++;
                return Task.CompletedTask;
            });

            const int expectedSteps = 4;
            var result = await context.Schedule(scheduler => Task.FromResult((steps, scheduler)));
            await Assert.That(result.steps).IsEqualTo(expectedSteps);
            await Assert.That(ReferenceEquals(result.scheduler, SpectreConsoleScheduler.Instance)).IsTrue();
        });
    }

    /// <summary>The legacy scheduling overloads refresh once per iteration.</summary>
    /// <returns>A task that completes after checking the actions and refresh count.</returns>
    [Test]
    public async Task LegacyContext_Scheduling_RefreshesUntilFinished()
    {
        using var recorded = new RecordingContext();
        IContext context = recorded;
        var count = 0;
        await context.Schedule(TimeSpan.Zero, () => count > 0, () => count++);
        await context.Schedule(TimeSpan.Zero, () => recorded.IsFinished = true);
        await context.Schedule(() => count > 1, _ => count++);
        await context.Schedule(_ => { count++; });
        await context.Schedule(_ =>
        {
            count++;
            return Task.CompletedTask;
        });

        const int expectedActions = 4;
        const int expectedRefreshes = 2;
        var result = await context.Schedule(_ => Task.FromResult(count));

        await Assert.That(result).IsEqualTo(expectedActions);
        await Assert.That(recorded.RefreshCount).IsEqualTo(expectedRefreshes);
    }

    /// <summary>Records refreshes requested through the legacy context API.</summary>
    private sealed class RecordingContext : IContext
    {
        /// <inheritdoc/>
        public bool IsFinished { get; set; }

        /// <summary>Gets how many refreshes were requested.</summary>
        public int RefreshCount { get; private set; }

        /// <inheritdoc/>
        public void Refresh() => RefreshCount++;

        /// <inheritdoc/>
        public void Dispose()
        {
        }
    }
}
