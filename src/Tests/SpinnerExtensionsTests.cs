// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Spectre.Console.Rx.Rendering;
using TUnit.Assertions.Extensions;

namespace Tests;

/// <summary>Verifies task spinner output and preservation of the original task result.</summary>
public sealed class SpinnerExtensionsTests
{
    /// <summary>A pending task renders a spinner frame and returns the task result.</summary>
    /// <returns>A task that completes after verifying the result and emitted control codes.</returns>
    [Test]
    public async Task Spinner_PendingTask_RefreshesUntilTheResultIsAvailable()
    {
        const int timeoutSeconds = 5;
        using var console = new TestConsole().EmitAnsiSequences();
        var notifyingConsole = new NotifyingConsole(console);
        var work = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);
        var operation = work.Task.Spinner(Spinner.Known.Default, ansiConsole: notifyingConsole);

        await notifyingConsole.FirstWrite.WaitAsync(TimeSpan.FromSeconds(timeoutSeconds));
        work.SetResult("completed");

        await Assert.That(await operation.WaitAsync(TimeSpan.FromSeconds(timeoutSeconds))).IsEqualTo("completed");
        await Assert.That(console.Output).Contains("\e[?25l");
        await Assert.That(console.Output).Contains("\e[?25h");
    }

    /// <summary>A spinner follows a resultless task and retains its outcome.</summary>
    /// <returns>A task that completes after checking success, failure, and cancellation.</returns>
    [Test]
    public async Task Spinner_ResultlessTask_PreservesSuccessAndFailure()
    {
        using var console = new TestConsole().EmitAnsiSequences();
        const int attempts = 32;
        for (var attempt = 0; attempt < attempts; attempt++)
        {
            await Task.CompletedTask.Spinner(ansiConsole: console);
        }

        await Assert.That(() => Task.FromException(new InvalidOperationException("task failed")).Spinner(ansiConsole: console))
            .ThrowsExactly<InvalidOperationException>();
        await Assert.That(() => Task.FromCanceled(new(canceled: true)).Spinner(ansiConsole: console))
            .ThrowsExactly<TaskCanceledException>();
        await Assert.That(console.Output).Contains("\e[?25h");
    }

    /// <summary>Signals when the first output frame has been written.</summary>
    /// <param name="console">The console that captures the frames.</param>
    private sealed class NotifyingConsole(TestConsole console) : IAnsiConsole
    {
        /// <summary>Receives the first-write notification.</summary>
        private readonly TaskCompletionSource _firstWrite = new(TaskCreationOptions.RunContinuationsAsynchronously);

        /// <summary>Gets a task that observes the first emitted frame.</summary>
        public Task FirstWrite => _firstWrite.Task;

        /// <inheritdoc/>
        public Profile Profile => console.Profile;

        /// <inheritdoc/>
        public IAnsiConsoleCursor Cursor => console.Cursor;

        /// <inheritdoc/>
        public IAnsiConsoleInput Input => console.Input;

        /// <inheritdoc/>
        public IExclusivityMode ExclusivityMode => console.ExclusivityMode;

        /// <inheritdoc/>
        public RenderPipeline Pipeline => console.Pipeline;

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Clear(bool home) => console.Clear(home);

        /// <inheritdoc/>
        public void Write(IRenderable renderable)
        {
            console.Write(renderable);
            _ = _firstWrite.TrySetResult();
        }

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteAnsi(Action<AnsiWriter> action) => console.WriteAnsi(action);
    }
}
