// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace Tests;

/// <summary>Tests for the reactive console entry points.</summary>
public class AnsiConsoleRxTests
{
    /// <summary>The maximum wait for test work to complete.</summary>
    private const int CompletionTimeoutSeconds = 5;

    /// <summary>Completion waits support both plain waits and cancelled waiters.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task ContextCompletionSupportsUncancelledAndCancelledWaiters()
    {
        var completionType = typeof(AnsiConsoleRx).GetNestedType("ContextCompletion", System.Reflection.BindingFlags.NonPublic)!;
        var completion = Activator.CreateInstance(completionType, nonPublic: true)!;
        var wait = completionType.GetMethod("WaitAsync")!;
        var complete = completionType.GetMethod("Complete")!;
        var pending = (Task)wait.Invoke(completion, [CancellationToken.None])!;
        await Assert.That(pending.IsCompleted).IsFalse();
        using var cancellation = new CancellationTokenSource();
        var cancelled = (Task)wait.Invoke(completion, [cancellation.Token])!;
        await cancellation.CancelAsync();
        await Assert.That(() => cancelled).Throws<OperationCanceledException>();
        await Assert.That(pending.IsCompleted).IsFalse();
        _ = complete.Invoke(completion, null);
        await pending.WaitAsync(TimeSpan.FromSeconds(CompletionTimeoutSeconds));
        await Assert.That(pending.IsCompletedSuccessfully).IsTrue();
    }

    /// <summary>Tasks accumulated through the observable belong to their progress context.</summary>
    /// <returns>A task that completes when both contexts have been checked.</returns>
    [Test]
    public async Task AddTasks_IndependentProgressContexts_ReturnOnlyTheirOwnTasks()
    {
        using var console = new TestConsole();
        var first = await console.Progress().StartAsync(static ctx => CollectTasksAsync(ctx, "first"));
        var second = await console.Progress().StartAsync(static ctx => CollectTasksAsync(ctx, "second"));

        await Assert.That(first.Length).IsEqualTo(1);
        await Assert.That(first[0].Description).IsEqualTo("first");
        await Assert.That(second.Length).IsEqualTo(1);
        await Assert.That(second[0].Description).IsEqualTo("second");
    }

    /// <summary>Verifies that a progress observable can be completed explicitly.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test.</returns>
    [Test]
    public async Task WhenProgressContextIsCompleted_ThenObservableCompletes()
    {
        var original = AnsiConsole.Console;
        AnsiConsole.Console = new TestConsole();

        try
        {
            var seenContext = false;
            var completed = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);

            using var subscription = AnsiConsoleRx.Progress()
                .Subscribe(
                    ctx =>
                    {
                        seenContext = true;
                        ctx.Complete();
                    },
                    completed.SetException,
                    completed.SetResult);

            await completed.Task.WaitAsync(TimeSpan.FromSeconds(CompletionTimeoutSeconds));

            await Assert.That(seenContext).IsTrue();
        }
        finally
        {
            AnsiConsole.Console = original;
        }
    }

    /// <summary>Verifies that status contexts complete when marked finished.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test.</returns>
    [Test]
    public async Task WhenStatusContextIsCompleted_ThenObservableCompletes()
    {
        var original = AnsiConsole.Console;
        AnsiConsole.Console = new TestConsole();

        try
        {
            var seenContext = false;
            var completed = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);

            using var subscription = AnsiConsoleRx.Status("Working")
                .Subscribe(
                    ctx =>
                    {
                        seenContext = true;
                        ctx.Complete();
                    },
                    completed.SetException,
                    completed.SetResult);

            await completed.Task.WaitAsync(TimeSpan.FromSeconds(CompletionTimeoutSeconds));

            await Assert.That(seenContext).IsTrue();
        }
        finally
        {
            AnsiConsole.Console = original;
        }
    }

    /// <summary>Verifies that live display contexts complete when marked finished.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test.</returns>
    [Test]
    public async Task WhenLiveContextIsCompleted_ThenObservableCompletes()
    {
        var original = AnsiConsole.Console;
        AnsiConsole.Console = new TestConsole();

        try
        {
            var seenContext = false;
            var completed = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);

            using var subscription = AnsiConsoleRx.Live(new Text("value"))
                .Subscribe(
                    ctx =>
                    {
                        seenContext = true;
                        ctx.Complete();
                    },
                    completed.SetException,
                    completed.SetResult);

            await completed.Task.WaitAsync(TimeSpan.FromSeconds(CompletionTimeoutSeconds));

            await Assert.That(seenContext).IsTrue();
        }
        finally
        {
            AnsiConsole.Console = original;
        }
    }

    /// <summary>Adds a task and reads back the tasks tracked for the given context.</summary>
    /// <param name="context">The progress context.</param>
    /// <param name="description">The new task description.</param>
    /// <returns>The tasks emitted by the observable.</returns>
    private static async Task<ProgressTask[]> CollectTasksAsync(ProgressContext context, string description)
    {
        var result = new TaskCompletionSource<ProgressTask[]>(TaskCreationOptions.RunContinuationsAsynchronously);
        using var subscription = Signal.Return(context)
            .AddTasks(ctx => [ctx.AddTask(description)])
            .Subscribe(item => result.SetResult(item.tasks), result.SetException);
        return await result.Task.WaitAsync(TimeSpan.FromSeconds(CompletionTimeoutSeconds));
    }
}
