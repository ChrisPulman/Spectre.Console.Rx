// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using ReactiveUIConsoleExample.ViewModels;
using Spectre.Console.Rx;
using Spectre.Console.Rx.ReactiveUI;

namespace ReactiveUIConsoleExample.Views;

/// <summary>Renders the main application screen.</summary>
[System.Diagnostics.DebuggerDisplay("Main screen: {ViewModel}")]
public sealed class MainView : ReactiveConsoleView<MainViewModel>
{
    /// <summary>The animation delay in milliseconds.</summary>
    private const int AnimationDelay120 = 120;

    /// <summary>The animation delay in milliseconds.</summary>
    private const int AnimationDelay80 = 80;

    /// <summary>The animation delay in milliseconds.</summary>
    private const int AnimationDelay40 = 40;

    /// <summary>Gets the optional key source for scripted demonstrations.</summary>
    internal Func<CancellationToken, IObservable<ConsoleKeyInfo>>? KeySource { get; init; }

    /// <summary>Render the main view reactively.</summary>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>A task that completes when the view finishes rendering.</returns>
    public override async Task RenderAsync(CancellationToken ct = default)
    {
        if (ViewModel is null)
        {
            return;
        }

        var table = new Table().Expand().BorderColor(Color.Grey78);
        using var exitCts = CancellationTokenSource.CreateLinkedTokenSource(ct);
        var shouldExit = false;

        await RenderAsync(
            table,
            async ctx =>
            {
                // Initial build (animated)
                _ = ctx
                    .Update(AnimationDelay120, () => table.AddColumn("Main"))
                    .Update(AnimationDelay80, () => table.AddRow(new Markup($"Welcome, [yellow]{ViewModel.UserName.EscapeMarkup()}[/]")))
                    .Update(AnimationDelay80, () => table.AddRow(new Markup($"Time: [aqua]{ViewModel.Now:HH':'mm':'ss}[/]")))
                    .Update(AnimationDelay40, () => table.AddRow(Text.Empty))
                    .Update(AnimationDelay40, () => table.AddRow(new Markup("Press [red]Esc[/] to exit.")));

                var completion = new TaskCompletionSource<object?>(TaskCreationOptions.RunContinuationsAsynchronously);
                void CompleteExit()
                {
                    shouldExit = true;
                    _ = completion.TrySetResult(null);
                    exitCts.Cancel();
                }

                await using var cancellation = exitCts.Token.UnsafeRegister(static state => ((TaskCompletionSource<object?>)state!).TrySetResult(null), completion);
                using var clockSub = Signal.Interval(TimeSpan.FromSeconds(1))
                    .ObserveOn(RxSchedulers.MainThreadScheduler)
                    .SubscribePrimitives(_ =>
                    {
                        table.Rows.Update(1, 0, new Markup($"Time: [aqua]{ViewModel.Now:HH':'mm':'ss}[/]"));
                        ctx.Refresh();
                    });
                using var keySub = (KeySource?.Invoke(exitCts.Token) ?? ReadKeys(exitCts.Token)).SubscribePrimitives(
                    key =>
                    {
                        if (key.Key == ConsoleKey.Escape)
                        {
                            CompleteExit();
                        }
                    },
                    ex => completion.TrySetException(ex),
                    () =>
                    {
                        shouldExit = !ct.IsCancellationRequested;
                        _ = completion.TrySetResult(null);
                    });

                await completion.Task.ConfigureAwait(false);
                ctx.IsFinished();
            },
            configure: static ld => ld.AutoClear(false).Overflow(VerticalOverflow.Ellipsis).Cropping(VerticalOverflowCropping.Top),
            ct: exitCts.Token);

        if (shouldExit)
        {
            ViewModel.ExitApplication();
        }
    }
}
