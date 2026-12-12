// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Spectre.Console.Rx.Internal;
using TUnit.Assertions.Extensions;

namespace Tests;

/// <summary>Verifies console scheduler service, timing and validation contracts.</summary>
public sealed class SchedulerCoverageTests
{
    /// <summary>The maximum callback wait.</summary>
    private const int TimeoutSeconds = 5;

    /// <summary>Queued values retain FIFO order through each receiving API.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task MessageQueueSupportsSynchronousAsynchronousAndCancelledReceivers()
    {
        using var queue = new SpectreConsoleMessageQueue<string>();
        await Assert.That(queue.IsEmpty).IsTrue();
        queue.Post("first");
        queue.Post("second");
        const int expectedCount = 2;
        await Assert.That(queue.Count).IsEqualTo(expectedCount);
        await Assert.That(await Task.Run(queue.Receive)).IsEqualTo("first");
        await Assert.That(await Task.Run(() => queue.Receive(CancellationToken.None))).IsEqualTo("second");
        var pending = queue.ReceiveAsync();
        await Assert.That(pending.IsCompleted).IsFalse();
        queue.Post("third");
        await Assert.That(await pending.WaitAsync(TimeSpan.FromSeconds(TimeoutSeconds))).IsEqualTo("third");
        var cancellable = queue.ReceiveAsync(CancellationToken.None);
        queue.Post("fourth");
        await Assert.That(await cancellable.WaitAsync(TimeSpan.FromSeconds(TimeoutSeconds))).IsEqualTo("fourth");
        using var cancellation = new CancellationTokenSource();
        await cancellation.CancelAsync();
        queue.Post("retained-after-cancellation");
        await Assert.That(() => queue.Receive(cancellation.Token)).Throws<OperationCanceledException>();
        await Assert.That(() => queue.ReceiveAsync(cancellation.Token)).Throws<OperationCanceledException>();
        await Assert.That(await queue.ReceiveAsync()).IsEqualTo("retained-after-cancellation");
        await Assert.That(queue.Poll(out _)).IsFalse();
        queue.Post("polled");
        await Assert.That(queue.Poll(out var value)).IsTrue();
        await Assert.That(value).IsEqualTo("polled");
        var afterPoll = queue.ReceiveAsync();
        await Assert.That(afterPoll.IsCompleted).IsFalse();
        queue.Post("after-poll");
        await Assert.That(await afterPoll.WaitAsync(TimeSpan.FromSeconds(TimeoutSeconds))).IsEqualTo("after-poll");
        queue.Post("removed");
        await Assert.That(queue.Poll(out _)).IsTrue();
        using var pendingCancellation = new CancellationTokenSource();
        var cancelledReceiver = queue.ReceiveAsync(pendingCancellation.Token);
        await Assert.That(cancelledReceiver.IsCompleted).IsFalse();
        await pendingCancellation.CancelAsync();
        await Assert.That(() => cancelledReceiver).Throws<OperationCanceledException>();
        queue.Post("synchronous-after-poll");
        await Assert.That(await Task.Run(queue.Receive)).IsEqualTo("synchronous-after-poll");
    }

    /// <summary>Operation counters are balanced for successful and failing callbacks.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task SynchronizationExtensionsCompleteOperationsWhenActionsThrow()
    {
        var context = new TrackingSynchronizationContext();
        var state = string.Empty;
        const string expectedState = "state";
        context.PostWithStartComplete(value => state = value, expectedState);
        await Assert.That(state).IsEqualTo(expectedState);
        context.PostWithStartComplete(static () => { });
        await Assert.That(state).IsEqualTo(expectedState);
        await Assert.That(() => context.PostWithStartComplete(static () => throw new InvalidOperationException("failure"))).ThrowsExactly<InvalidOperationException>();
        await Assert.That(() => context.PostWithStartComplete(static _ => throw new InvalidOperationException("failure"), "unused")).ThrowsExactly<InvalidOperationException>();
        const int expectedOperations = 4;
        await Assert.That(context.Started).IsEqualTo(expectedOperations);
        await Assert.That(context.Completed).IsEqualTo(expectedOperations);
    }

    /// <summary>Send waits for its callback and a quit message ends the parameterless loop.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task SynchronizationContextSendAndStopPreserveCallbackOrdering()
    {
        using var context = new SpectreConsoleSynchronizationContext();
        var entered = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        context.Post(_ => entered.SetResult(), null);
        var loop = Task.Run(context.Start);
        await entered.Task.WaitAsync(TimeSpan.FromSeconds(TimeoutSeconds));
        var state = string.Empty;
        await Task.Run(() => context.Send(value => state = (string)value!, "sent")).WaitAsync(TimeSpan.FromSeconds(TimeoutSeconds));
        await Assert.That(state).IsEqualTo("sent");
        context.Stop();
        await loop.WaitAsync(TimeSpan.FromSeconds(TimeoutSeconds));
        context.Stop();
    }

    /// <summary>The cancellation-aware loop signals Send before observing cancellation.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task SynchronizationContextCancellationStopsLoopAfterCallback()
    {
        using var context = new SpectreConsoleSynchronizationContext();
        using var cancellation = new CancellationTokenSource();
        context.Post(_ => cancellation.Cancel(), null);
        await Assert.That(() => Task.Run(() => context.Start(cancellation.Token))).Throws<OperationCanceledException>();
        context.Stop();
    }

    /// <summary>A cancellation-aware loop can quit normally and Send is released on failure.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task SynchronizationContextReleasesSendEvenWhenCallbackFails()
    {
        using var context = new SpectreConsoleSynchronizationContext();
        var entered = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        context.Post(_ => entered.SetResult(), null);
        var loop = Task.Run(() => context.Start(CancellationToken.None));
        await entered.Task.WaitAsync(TimeSpan.FromSeconds(TimeoutSeconds));
        await Task.Run(() => context.Send(static _ => throw new InvalidOperationException("callback"), null)).WaitAsync(TimeSpan.FromSeconds(TimeoutSeconds));
        await Assert.That(() => loop).ThrowsExactly<InvalidOperationException>();
    }

    /// <summary>Quit messages stop the cancellation-aware loop without cancelling its token.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task SynchronizationContextTokenLoopStopsNormally()
    {
        using var context = new SpectreConsoleSynchronizationContext();
        var entered = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        context.Post(_ => entered.SetResult(), null);
        var loop = Task.Run(() => context.Start(CancellationToken.None));
        await entered.Task.WaitAsync(TimeSpan.FromSeconds(TimeoutSeconds));
        context.Stop();
        await loop.WaitAsync(TimeSpan.FromSeconds(TimeoutSeconds));
        await Assert.That(loop.IsCompletedSuccessfully).IsTrue();
    }

    /// <summary>Verifies disposed schedulers reject immediate and timestamped work.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task DisposedSchedulerRejectsWorkAndCanBeStoppedAgain()
    {
        var scheduler = new SpectreConsoleScheduler();
        scheduler.Dispose();
        scheduler.Stop();
        await Assert.That(() => scheduler.Schedule(new CompletionWorkItem())).ThrowsExactly<ObjectDisposedException>();
        await Assert.That(() => scheduler.Schedule(new CompletionWorkItem(), 0)).ThrowsExactly<ObjectDisposedException>();
        await Assert.That(scheduler.IsRunning).IsFalse();
    }

    /// <summary>Verifies scheduler access checks, clock services and inline dispatch.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task SchedulerProvidesClocksAndExecutesNestedWorkInline()
    {
        using var scheduler = new SpectreConsoleScheduler();
        scheduler.Start();
        await Assert.That(scheduler.SynchronizationContext).IsNotNull();
        await Assert.That(scheduler.CheckAccess()).IsFalse();
        await Assert.That(scheduler.GetService(typeof(IStopwatchProvider))).IsSameReferenceAs(scheduler);
        await Assert.That(scheduler.GetService(typeof(string))).IsNull();
        await Assert.That(scheduler.Timestamp).IsGreaterThan(0L);
        await Assert.That(scheduler.StartStopwatch().Elapsed).IsGreaterThanOrEqualTo(TimeSpan.Zero);
        await scheduler.Sleep(TimeSpan.Zero);
        var completion = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        var absoluteCompletion = new TaskCompletionSource<int>(TaskCreationOptions.RunContinuationsAsynchronously);
        using var scheduled = scheduler.Schedule(completion, TimeSpan.Zero, (sequencer, state) =>
        {
            var nested = new CompletionWorkItem();
            scheduler.Schedule(nested);
            scheduler.Schedule(new CompletionWorkItem(absoluteCompletion), 0);
            state.SetResult(scheduler.CheckAccess() && nested.Executed);
            return EmptyDisposable.Instance;
        });
        await Assert.That(await completion.Task.WaitAsync(TimeSpan.FromSeconds(TimeoutSeconds))).IsTrue();
        await Assert.That(await absoluteCompletion.Task.WaitAsync(TimeSpan.FromSeconds(TimeoutSeconds))).IsEqualTo(scheduler.ThreadId);
        await Assert.That(() => scheduler.GetService(null!)).ThrowsExactly<ArgumentNullException>();
        await Assert.That(() => scheduler.Schedule((IWorkItem)null!)).ThrowsExactly<ArgumentNullException>();
        await Assert.That(() => scheduler.Schedule((IWorkItem)null!, 0)).ThrowsExactly<ArgumentNullException>();
        await Assert.That(() => scheduler.Schedule(0, null!)).ThrowsExactly<ArgumentNullException>();
        await Assert.That(() => scheduler.Schedule(0, TimeSpan.Zero, null!)).ThrowsExactly<ArgumentNullException>();
    }

    /// <summary>Non-disposing cleanup leaves the scheduler usable and repeated disposal is safe.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task SchedulerIgnoresNonDisposingCleanupAndRepeatedDisposal()
    {
        var scheduler = new ExposedScheduler();
        scheduler.ReleaseUnmanagedResources();
        await Assert.That(scheduler.IsRunning).IsTrue();
        scheduler.Dispose();
        scheduler.Dispose();
        await Assert.That(scheduler.IsRunning).IsFalse();
    }

    /// <summary>Exposes the protected disposal contract for verification.</summary>
    private sealed class ExposedScheduler : SpectreConsoleScheduler
    {
        /// <summary>Invokes the non-disposing cleanup path.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void ReleaseUnmanagedResources() => Dispose(false);
    }

    /// <summary>A work item that records execution.</summary>
    /// <param name="completion">Optional completion carrying the executing thread identifier.</param>
    private sealed class CompletionWorkItem(TaskCompletionSource<int>? completion = null) : IWorkItem
    {
        /// <summary>Gets a value indicating whether execution occurred.</summary>
        public bool Executed { get; private set; }

        /// <inheritdoc />
        public void Execute()
        {
            Executed = true;
            completion?.SetResult(Environment.CurrentManagedThreadId);
        }
    }

    /// <summary>Inline context callbacks expose operation accounting deterministically.</summary>
    private sealed class TrackingSynchronizationContext : SynchronizationContext
    {
        /// <summary>Gets the started operations.</summary>
        public int Started { get; private set; }

        /// <summary>Gets the completed operations.</summary>
        public int Completed { get; private set; }

        /// <inheritdoc />
        public override void OperationStarted() => Started++;

        /// <inheritdoc />
        public override void OperationCompleted() => Completed++;

        /// <inheritdoc />
        public override void Post(SendOrPostCallback d, object? state) => d(state);
    }
}
