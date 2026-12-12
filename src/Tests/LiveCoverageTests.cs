// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Spectre.Console.Rx.Rendering;
using TUnit.Assertions.Extensions;

namespace Tests;

/// <summary>Exercises progress task lifecycle and live rendering contracts.</summary>
public sealed class LiveCoverageTests
{
    /// <summary>The total amount of work.</summary>
    private const double Maximum = 100;

    /// <summary>The completed amount of work.</summary>
    private const double Completed = 25;

    /// <summary>The initial text.</summary>
    private const string InitialText = "initial";

    /// <summary>The updated text.</summary>
    private const string UpdatedText = "updated";

    /// <summary>The typed state key.</summary>
    private const string StateKey = "count";

    /// <summary>The completed lifecycle phase.</summary>
    private const int FinalPhase = 2;

    /// <summary>Disposal waits for an in-flight refresh and then stops the refresh loop.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task RefreshThreadStopsAfterInFlightRefresh()
    {
        const int timeoutSeconds = 5;
        using var console = new TestConsole();
        using var renderer = new BlockingProgressRenderer();
        var context = new ProgressContext(console, renderer, TimeProvider.System);
        var thread = new ProgressRefreshThread(context, TimeSpan.FromMilliseconds(1));
        Task? disposal = null;
        try
        {
            await renderer.Entered.Task.WaitAsync(TimeSpan.FromSeconds(timeoutSeconds));
            disposal = Task.Run(thread.Dispose);
            renderer.Release.Set();
            await disposal.WaitAsync(TimeSpan.FromSeconds(timeoutSeconds));
            await Assert.That(disposal.IsCompletedSuccessfully).IsTrue();
        }
        finally
        {
            renderer.Release.Set();
            if (disposal is null)
            {
                thread.Dispose();
            }
        }
    }

    /// <summary>Verifies fallback milestone output is consumed once and idle tasks are reported periodically.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task FallbackProgressReportsMilestonesTransitionsAndIdleTasks()
    {
        const int idleSeconds = 31;
        const double nextValue = 26;
        const double sameMilestoneValue = 27;
        using var console = new TestConsole();
        var clock = new ProgressClock();
        var renderer = new FallbackProgressRenderer(clock);
        var context = new ProgressContext(console, renderer, clock);
        var options = RenderOptions.Create(console);
        var task = context.AddTask(InitialText);
        renderer.Update(context);
        foreach (var item in renderer.Process(options, []))
        {
            console.Write(item);
        }

        await Assert.That(console.Output).Contains("initial: 0%");
        await Assert.That(renderer.Process(options, [])).IsEmpty();
        renderer.Update(context);
        await Assert.That(renderer.Process(options, [])).IsEmpty();
        task.Value = nextValue;
        renderer.Update(context);
        await Assert.That(new List<IRenderable>(renderer.Process(options, [])).Count).IsEqualTo(1);
        task.Value = sameMilestoneValue;
        renderer.Update(context);
        await Assert.That(renderer.Process(options, [])).IsEmpty();
        task.IsIndeterminate = true;
        renderer.Update(context);
        foreach (var item in renderer.Process(options, []))
        {
            console.Write(item);
        }

        await Assert.That(console.Output).Contains("in progress");
        task.IsIndeterminate = false;
        renderer.Update(context);
        await Assert.That(new List<IRenderable>(renderer.Process(options, [])).Count).IsEqualTo(1);
        clock.Advance(TimeSpan.FromSeconds(idleSeconds));
        renderer.Update(context);
        foreach (var item in renderer.Process(options, []))
        {
            console.Write(item);
        }

        await Assert.That(console.Output).Contains("initial: 27%");
        await Assert.That(renderer.RefreshRate).IsEqualTo(TimeSpan.FromSeconds(1));
    }

    /// <summary>Verifies unrepresentable remaining durations saturate instead of overflowing.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task RemainingTimeSaturatesForExtremelySlowProgress()
    {
        const double tinyIncrement = 1e-20;
        var clock = new ProgressClock();
        var task = new ProgressTask(0, InitialText, Maximum, timeProvider: clock);
        clock.Advance(TimeSpan.FromSeconds(1));
        task.Increment(tinyIncrement);
        await Assert.That(task.RemainingTime).IsEqualTo(TimeSpan.MaxValue);
        await Assert.That(ProgressTaskSettings.Default.MaxValue).IsEqualTo(Maximum);
        await Assert.That(ProgressTaskSettings.Default.AutoStart).IsTrue();
    }

    /// <summary>Verifies the interactive renderer redraws overflow and handles empty live content.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task ProgressRendererRedrawsOverflowAndLiveRenderableResetsEmptyContent()
    {
        const int consoleHeight = 1;
        using var console = new TestConsole();
        console.Profile.Height = consoleHeight;
        console.Profile.Capabilities.Ansi = true;
        var options = RenderOptions.Create(console);
        var renderer = new DefaultProgressRenderer(console, [new ElapsedTimeColumn(), new RemainingTimeColumn()], TimeSpan.Zero, false, true, static (_, _) => new Text("first\nsecond"));
        var context = new ProgressContext(console, renderer, TimeProvider.System);
        _ = context.AddTask(InitialText);
        renderer.Started();
        renderer.Update(context);
        foreach (var item in renderer.Process(options, [new Text(UpdatedText)]))
        {
            console.Write(item);
        }

        renderer.Completed(false);
        await Assert.That(console.Output).Contains("first");
        await Assert.That(console.Output).Contains("second");
        await Assert.That(console.Output).Contains(UpdatedText);
        var live = new LiveRenderable(console);
        console.Write(live.RestoreCursor());
        console.Write(live);
        await Assert.That(live.HasRenderable).IsFalse();
        live.SetRenderable(new Text(InitialText));
        console.Write(live);
        live.SetRenderable(null);
        console.Write(live);
        await Assert.That(live.Target).IsNull();
        await Assert.That(live.DidOverflow).IsFalse();
    }

    /// <summary>Verifies time columns indicate overflow and transfer columns render cached final speed.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task TimeAndTransferColumnsHandleLargeDurationsAndCompletedSpeed()
    {
        const int longHours = 100;
        using var console = new TestConsole();
        var options = RenderOptions.Create(console);
        var clock = new ProgressClock();
        var task = new ProgressTask(0, InitialText, Maximum, timeProvider: clock);
        task.MaxSamplingAge = TimeSpan.FromHours(longHours + longHours);
        clock.Advance(TimeSpan.FromHours(longHours));
        task.Increment(1);
        var remaining = new RemainingTimeColumn();
        var elapsed = new ElapsedTimeColumn();
        var transfer = new TransferSpeedColumn { ShowBits = true, Base = FileSizeBase.Decimal };
        console.Write(remaining.Render(options, task, TimeSpan.Zero));
        console.Write(elapsed.Render(options, task, TimeSpan.Zero));
        console.Write(transfer.Render(options, task, TimeSpan.Zero));
        await Assert.That(console.Output).Contains("**:**:**");
        await Assert.That(console.Output).Contains("/s");
        task.StopTask();
        console.Write(transfer.Render(options, task, TimeSpan.Zero));
        task.IsIndeterminate = true;
        console.Write(remaining.Render(options, task, TimeSpan.Zero));
        await Assert.That(task.IsFinished).IsTrue();
    }

    /// <summary>Verifies disposing a live wrapper releases the exclusive console for its successor.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task DisposedLiveObservableAllowsTheNextContextToRun()
    {
        const int timeoutSeconds = 5;
        using var console = new TestConsole();
        var original = AnsiConsole.Console;
        AnsiConsole.Console = console;
        try
        {
            var entered = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            var first = AnsiConsoleRx.Live(new Text(InitialText)).Subscribe(_ => entered.SetResult());
            try
            {
                await entered.Task.WaitAsync(TimeSpan.FromSeconds(timeoutSeconds));
            }
            finally
            {
                first.Dispose();
            }

            var completed = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            using var next = AnsiConsoleRx.Status(InitialText).Subscribe(static context => context.Complete(), completed.SetException, completed.SetResult);
            await completed.Task.WaitAsync(TimeSpan.FromSeconds(timeoutSeconds));
            await Assert.That(completed.Task.IsCompletedSuccessfully).IsTrue();
        }
        finally
        {
            AnsiConsole.Console = original;
        }
    }

    /// <summary>Verifies configured reactive wrappers report errors and release exclusive execution.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task ReactiveWrappersApplyConfigurationAndPropagateErrors()
    {
        const int timeoutSeconds = 5;
        using var console = new TestConsole();
        var original = AnsiConsole.Console;
        AnsiConsole.Console = console;
        try
        {
            var statusDone = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            using var status = AnsiConsoleRx.Status(InitialText, static value => value.AutoRefresh(false))
                .Subscribe(static context => context.Complete(), statusDone.SetException, statusDone.SetResult);
            await statusDone.Task.WaitAsync(TimeSpan.FromSeconds(timeoutSeconds));
            var liveDone = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            using var live = AnsiConsoleRx.Live(new Text(InitialText), static value => value.AutoClear(false))
                .Subscribe(static context => context.Complete(), liveDone.SetException, liveDone.SetResult);
            await liveDone.Task.WaitAsync(TimeSpan.FromSeconds(timeoutSeconds));
            var expected = new InvalidOperationException("configuration failure");
            var error = new TaskCompletionSource<Exception>(TaskCreationOptions.RunContinuationsAsynchronously);
            using var invalid = AnsiConsoleRx.Progress(_ => throw expected)
                .Subscribe(static _ => { }, error.SetResult);
            await Assert.That(await error.Task.WaitAsync(TimeSpan.FromSeconds(timeoutSeconds))).IsSameReferenceAs(expected);
            var progressDone = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            using var progress = AnsiConsoleRx.Progress(static value => value.AutoRefresh(false))
                .Subscribe(static context => context.Complete(), progressDone.SetException, progressDone.SetResult);
            await progressDone.Task.WaitAsync(TimeSpan.FromSeconds(timeoutSeconds));
        }
        finally
        {
            AnsiConsole.Console = original;
        }
    }

    /// <summary>Verifies interactive progress configuration and synchronous result overloads.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task InteractiveProgressSupportsRenderHookAndCompletionFiltering()
    {
        using var console = new TestConsole();
        console.Profile.Capabilities.Interactive = true;
        console.Profile.Capabilities.Ansi = true;
        var progress = console.Progress().AutoRefresh(false).AutoClear(true).HideCompleted(true)
            .ExcludeVerticalPadding().IncludeVerticalPadding().UseRenderHook(static (renderable, _) => renderable);
        progress.Start(static context => { context.AddTask("sync").StopTask(); });
        var result = progress.Start(static context => context.IsFinished);
        await Assert.That(result).IsTrue();
        await progress.StartAsync(static context =>
        {
            var first = context.AddTask("visible");
            var hidden = context.AddTask("hidden").HideWhenCompleted();
            _ = first.HideWhenCompleted(false);
            hidden.StopTask();
            context.Refresh();
            first.StopTask();
            context.Refresh();
            return Task.CompletedTask;
        });
        await Assert.That(progress.HideCompleted).IsTrue();
        await Assert.That(progress.ExcludeVerticalPadding).IsFalse();
        await Assert.That(() => progress.Columns([])).ThrowsExactly<InvalidOperationException>();
    }

    /// <summary>Verifies deterministic speed samples, cache expiry and elapsed time.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task ProgressSpeedUsesTimeProviderAndExpiresOldSamples()
    {
        const int sampleSeconds = 5;
        const double expectedSpeed = Completed / sampleSeconds;
        var clock = new ProgressClock();
        var task = new ProgressTask(0, InitialText, Maximum, timeProvider: clock);
        task.Increment(0);
        await Assert.That(task.Speed).IsNull();
        clock.Advance(TimeSpan.FromSeconds(sampleSeconds));
        task.Increment(Completed);
        await Assert.That(task.Speed).IsEqualTo(expectedSpeed);
        await Assert.That(task.Speed).IsEqualTo(expectedSpeed);
        await Assert.That(task.RemainingTime).IsEqualTo(TimeSpan.FromSeconds((Maximum - Completed) / expectedSpeed));
        clock.Advance(TimeSpan.FromSeconds(sampleSeconds));
        await Assert.That(task.Speed).IsEqualTo(expectedSpeed / FinalPhase);
        task.MaxSamplingAge = TimeSpan.Zero;
        clock.Advance(TimeSpan.FromSeconds(1));
        await Assert.That(task.Speed).IsNull();
        task.StopTask();
        await Assert.That(task.ElapsedTime).IsEqualTo(TimeSpan.FromSeconds(sampleSeconds + sampleSeconds + 1));
        await Assert.That(task.Speed).IsNull();
        task.MaxValue = 0;
        await Assert.That(task.Percentage).IsEqualTo(Maximum);
    }

    /// <summary>Verifies interactive overflow and cleanup for every cropping strategy.</summary>
    /// <param name="overflow">The overflow policy.</param>
    /// <param name="cropping">The cropped edge.</param>
    /// <returns>The asynchronous test.</returns>
    [Test]
    [Arguments(VerticalOverflow.Crop, VerticalOverflowCropping.Top)]
    [Arguments(VerticalOverflow.Crop, VerticalOverflowCropping.Bottom)]
    [Arguments(VerticalOverflow.Ellipsis, VerticalOverflowCropping.Top)]
    [Arguments(VerticalOverflow.Ellipsis, VerticalOverflowCropping.Bottom)]
    [Arguments(VerticalOverflow.Visible, VerticalOverflowCropping.Top)]
    public async Task InteractiveLiveOverflowCanShrinkAndClear(VerticalOverflow overflow, VerticalOverflowCropping cropping)
    {
        const int height = 3;
        using var console = new TestConsole();
        console.Profile.Capabilities.Ansi = true;
        console.Profile.Capabilities.Interactive = true;
        console.Profile.Height = height;
        await console.Live(new Text("one\ntwo\nthree\nfour\nfive")).Overflow(overflow).Cropping(cropping).AutoClear(true)
            .StartAsync(context =>
            {
                context.Refresh();
                console.Profile.Height = 1;
                context.Refresh();
                context.UpdateTarget(new Text("end"));
                context.Refresh();
                return Task.CompletedTask;
            });
        await Assert.That(console.Output).Contains("end");
    }

    /// <summary>Verifies every insertion overload preserves its task and supports removal.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task ProgressInsertionOverloadsKeepIndependentTasks()
    {
        using var console = new TestConsole();
        await console.Progress().AutoRefresh(false).StartAsync(static async context =>
        {
            var settings = new ProgressTaskSettings { AutoStart = false, MaxValue = Maximum };
            var reference = context.AddTask("reference", settings);
            var tasks = new[]
            {
                context.AddTaskAt("first", 0, false),
                context.AddTaskBefore("before", reference, false),
                context.AddTaskAfter("after", reference, false),
                context.AddTaskAt("settings first", settings, 0),
                context.AddTaskBefore("settings before", settings, reference),
                context.AddTaskAfter("settings after", settings, reference),
            };
            foreach (var task in tasks)
            {
                await Assert.That(task.IsStarted).IsFalse();
                await Assert.That(context.RemoveTask(task)).IsTrue();
                await Assert.That(context.RemoveTask(task)).IsFalse();
            }

            await Assert.That(context.RemoveTask(reference)).IsTrue();
            await Assert.That(context.IsFinished).IsTrue();
            await Assert.That(() => context.AddTask("invalid", null!)).ThrowsExactly<ArgumentNullException>();
        });
    }

    /// <summary>Verifies task configuration, clamping, state typing and lifecycle validation.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task ProgressTaskUpdatesAndStateRejectInvalidTransitions()
    {
        var task = new ProgressTask(0, InitialText, Maximum, false);
        await Assert.That(task.ElapsedTime).IsNull();
        await Assert.That(task.RemainingTime).IsNull();
        await Assert.That(task.Speed).IsNull();
        _ = task.Description(" updated ").MaxValue(Maximum).Value(Completed).IsIndeterminate().HideWhenCompleted().Tag("tag");
        await Assert.That(task.Description).IsEqualTo(UpdatedText);
        await Assert.That(task.Tag).IsEqualTo("tag");
        await Assert.That(task.HideWhenCompleted).IsTrue();
        await Assert.That(task.Percentage).IsEqualTo(Completed);
        await Assert.That(() => task.Description = " ").ThrowsExactly<InvalidOperationException>();
        task.StartTask();
        task.MaxSamplesKept = 0;
        ((IProgress<double>)task).Report(Maximum + Maximum);
        await Assert.That(task.Value).IsEqualTo(Maximum);
        await Assert.That(task.RemainingTime).IsEqualTo(TimeSpan.Zero);
        task.StopTask();
        await Assert.That(task.ElapsedTime).IsNotNull();
        await Assert.That(task.StartTask).ThrowsExactly<InvalidOperationException>();
        await Assert.That(static () => new ProgressTask(0, " ", Maximum)).ThrowsExactly<ArgumentException>();
        var state = task.State;
        await Assert.That(state.Update<int>(StateKey, static value => value + 1)).IsEqualTo(1);
        await Assert.That(state.Update<int>(StateKey, static value => value + 1)).IsEqualTo(FinalPhase);
        await Assert.That(() => state.Get<double>(StateKey)).ThrowsExactly<InvalidOperationException>();
        await Assert.That(() => state.Update<double>(StateKey, static value => value)).ThrowsExactly<InvalidOperationException>();
        await Assert.That(() => state.Update<int>("missing", null!)).ThrowsExactly<ArgumentNullException>();
    }

    /// <summary>Verifies all standard progress columns render pending, active and complete tasks.</summary>
    /// <param name="unicode">Whether Unicode rendering is available.</param>
    /// <returns>The asynchronous test.</returns>
    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task ProgressColumnsRenderEachLifecyclePhase(bool unicode)
    {
        using var console = new TestConsole();
        console.Profile.Capabilities.Unicode = unicode;
        var options = RenderOptions.Create(console);
        var spinner = new SpinnerColumn().Style(Color.Blue).CompletedText("done").CompletedStyle(Color.Green);
        spinner.PendingText = "wait";
        spinner.PendingStyle = Color.Grey;
        spinner.Spinner = Spinner.Known.Dots;
        ProgressColumn[] columns =
        [
            spinner,
            new DownloadedColumn { ShowBits = true, Base = FileSizeBase.Decimal },
            new ElapsedTimeColumn(),
            new PercentageColumn().Style(Color.Blue).CompletedStyle(Color.Green),
            new RemainingTimeColumn().Style(Color.Blue),
            new TransferSpeedColumn(),
            new ProgressBarColumn().CompletedStyle(Color.Blue).FinishedStyle(Color.Green).RemainingStyle(Color.Grey),
            new TaskDescriptionColumn(),
        ];
        var task = new ProgressTask(0, "work", Maximum, false);
        foreach (var phase in new[] { 0, 1, FinalPhase })
        {
            if (phase == 1)
            {
                task.StartTask();
                task.Increment(Completed);
            }
            else if (phase == FinalPhase)
            {
                task.Value = Maximum;
                task.StopTask();
            }

            foreach (var column in columns)
            {
                _ = column.GetColumnWidth(options);
                console.Write(column.Render(options, task, TimeSpan.FromSeconds(1)));
            }
        }

        await Assert.That(console.Output).Contains("wait");
        await Assert.That(console.Output).Contains("done");
        await Assert.That(console.Output).Contains("100%");
        await Assert.That(console.Output).Contains("work");
    }

    /// <summary>Verifies live synchronous callbacks and reactive update helpers preserve context identity.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task LiveCallbacksUpdateTheTargetAndCompletionState()
    {
        using var console = new TestConsole();
        var live = console.Live(new Text(InitialText)).AutoClear(false).Overflow(VerticalOverflow.Ellipsis).Cropping(VerticalOverflowCropping.Bottom);
        live.Start(static context => context.UpdateTarget(new Text("sync")));
        var result = live.Start(static context =>
        {
            _ = context.Update(0, static () => { });
            context.Complete();
            return context.HasFinished();
        });
        await Assert.That(result).IsTrue();
        await live.StartAsync(static async context =>
        {
            await Assert.That(context.HasFinished()).IsFalse();
            await Assert.That(await context.UpdateAsync(TimeSpan.FromMilliseconds(1), static () => { })).IsSameReferenceAs(context);
            await Assert.That(await context.UpdateAsync(TimeSpan.Zero, static () => { })).IsSameReferenceAs(context);
            context.Complete();
            await Assert.That(context.HasFinished()).IsTrue();
        });
        await Assert.That(console.Output).Contains("sync");
    }

    /// <summary>Verifies status context configuration and completion tracking.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task StatusContextSupportsMutableSpinnerAndCompletion()
    {
        using var console = new TestConsole();
        var status = console.Status().AutoRefresh(false).Spinner(Spinner.Known.Dots).SpinnerStyle(Color.Green);
        status.Start(InitialText, static context => { _ = context.Status("sync"); });
        var result = status.Start(InitialText, static context => context.Status);
        await Assert.That(result).IsEqualTo(InitialText);
        await status.StartAsync(InitialText, static async context =>
        {
            await Assert.That(context.HasFinished()).IsFalse();
            _ = context.Status(UpdatedText).Spinner(Spinner.Known.Ascii).SpinnerStyle(Color.Blue);
            await Assert.That(context.Status).IsEqualTo(UpdatedText);
            await Assert.That(context.Spinner).IsSameReferenceAs(Spinner.Known.Ascii);
            await Assert.That(context.SpinnerStyle).IsEqualTo(new Style(Color.Blue));
            context.Refresh();
            context.Complete();
            await Assert.That(context.HasFinished()).IsTrue();
        });
    }

    /// <summary>A manually advanced clock for progress sampling.</summary>
    private sealed class ProgressClock : TimeProvider
    {
        /// <summary>The current deterministic instant.</summary>
        private DateTimeOffset _now = DateTimeOffset.UnixEpoch;

        /// <inheritdoc />
        public override DateTimeOffset GetUtcNow() => _now;

        /// <summary>Advances the current instant.</summary>
        /// <param name="duration">The elapsed duration.</param>
        public void Advance(TimeSpan duration) => _now += duration;
    }

    /// <summary>Blocks one progress update so disposal overlaps a refresh.</summary>
    private sealed class BlockingProgressRenderer : ProgressRenderer, IDisposable
    {
        /// <summary>Gets the signal that an update has begun.</summary>
        public TaskCompletionSource Entered { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);

        /// <summary>Gets the signal allowing the update to finish.</summary>
        public ManualResetEventSlim Release { get; } = new();

        /// <inheritdoc />
        public override TimeSpan RefreshRate => TimeSpan.FromMilliseconds(1);

        /// <inheritdoc />
        public override void Update(ProgressContext context)
        {
            _ = Entered.TrySetResult();
            Release.Wait();
        }

        /// <inheritdoc />
        public override IEnumerable<IRenderable> Process(RenderOptions options, IEnumerable<IRenderable> renderables) => renderables;

        /// <inheritdoc />
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Dispose() => Release.Dispose();
    }
}
