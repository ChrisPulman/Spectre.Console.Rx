// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using TUnit.Assertions.Extensions;

namespace Tests;

/// <summary>Verifies upstream live display behavior.</summary>
public sealed class LiveParityTests
{
    /// <summary>Verifies live display regression behavior.</summary>
    /// <returns>A task representing the test.</returns>
    [Test]
    public async Task NegativeMaximumIsRejectedWithoutChangingTask()
    {
        const double defaultMaximum = 100;
        await Assert.That(static () => new ProgressTask(0, "Work", -1)).ThrowsExactly<ArgumentOutOfRangeException>();
        var task = new ProgressTask(0, "Work", defaultMaximum);
        await Assert.That(() => task.MaxValue = -1).ThrowsExactly<ArgumentOutOfRangeException>();
        await Assert.That(task.MaxValue).IsEqualTo(defaultMaximum);
        task.MaxValue = 0;
        await Assert.That(task.MaxValue).IsEqualTo(0);
    }

    /// <summary>Verifies live display regression behavior.</summary>
    /// <returns>A task representing the test.</returns>
    [Test]
    public async Task PendingDeterminateTaskPreventsCompletion()
    {
        using var console = new TestConsole();
        await new Progress(console).AutoRefresh(false).StartAsync(static async context =>
        {
            await Assert.That(context.IsFinished).IsTrue();
            var pending = context.AddTask("Pending", autoStart: false);
            await Assert.That(context.IsFinished).IsFalse();
            pending.IsIndeterminate = true;
            await Assert.That(context.IsFinished).IsTrue();
            pending.StartTask();
            await Assert.That(context.IsFinished).IsFalse();
            pending.StopTask();
            await Assert.That(context.IsFinished).IsTrue();
        });
    }

    /// <summary>Verifies live display regression behavior.</summary>
    /// <returns>A task representing the test.</returns>
    [Test]
    public async Task FallbackReportsIndeterminateTaskAndTransition()
    {
        using var console = new TestConsole();
        await new Progress(console).AutoRefresh(false).StartAsync(static context =>
        {
            var task = context.AddTask("Download");
            task.IsIndeterminate = true;
            context.Refresh();
            task.IsIndeterminate = false;
            context.Refresh();
            return Task.CompletedTask;
        });
        await Assert.That(console.Output).Contains("Download: in progress");
        await Assert.That(console.Output).Contains("Download: 0%");
    }

    /// <summary>Verifies live display regression behavior.</summary>
    /// <returns>A task representing the test.</returns>
    [Test]
    public async Task StatusWrapsLongText()
    {
        using var console = new TestConsole();
        const int narrowWidth = 20;
        console.Profile.Width = narrowWidth;
        console.Profile.Capabilities.Interactive = true;
        await new Status(console).AutoRefresh(false).StartAsync("one two three four five six seven eight nine", static context =>
        {
            context.Refresh();
            return Task.CompletedTask;
        });
        await Assert.That(console.Output).Contains("nine");
        await Assert.That(console.Output).DoesNotContain("…");
    }
}
