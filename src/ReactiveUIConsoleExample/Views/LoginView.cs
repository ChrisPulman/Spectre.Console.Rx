// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using ReactiveUIConsoleExample.ViewModels;
using Spectre.Console.Rx;
using Spectre.Console.Rx.ReactiveUI;

namespace ReactiveUIConsoleExample.Views;

/// <summary>Console login view using Spectre.Console and ReactiveUI, fully reactive.</summary>
[System.Diagnostics.DebuggerDisplay("Login screen: {ViewModel}")]
public sealed class LoginView : ReactiveConsoleView<LoginViewModel>
{
    /// <summary>The animation delay in milliseconds.</summary>
    private const int AnimationDelay100 = 100;

    /// <summary>The animation delay in milliseconds.</summary>
    private const int AnimationDelay80 = 80;

    /// <summary>The animation delay in milliseconds.</summary>
    private const int AnimationDelay60 = 60;

    /// <summary>The animation delay in milliseconds.</summary>
    private const int AnimationDelay40 = 40;

    /// <summary>The number of credential fields.</summary>
    private const int FieldCount = 2;

    /// <summary>The result of entering login credentials.</summary>
    private enum LoginResult
    {
        /// <summary>Input was canceled.</summary>
        Cancel = 0,

        /// <summary>The application should exit.</summary>
        Exit = 1,

        /// <summary>The credentials should be submitted.</summary>
        Submit = 2,
    }

    /// <summary>Gets the optional key source for scripted demonstrations.</summary>
    internal Func<CancellationToken, IObservable<ConsoleKeyInfo>>? KeySource { get; init; }

    /// <summary>Render the login view and handle user input reactively.</summary>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>A task that completes when the view finishes rendering.</returns>
    public override async Task RenderAsync(CancellationToken ct = default)
    {
        if (ViewModel is null)
        {
            return;
        }

        var table = new Table().Expand().BorderColor(Color.CadetBlue);
        using var exitCts = CancellationTokenSource.CreateLinkedTokenSource(ct);

        // State
        var state = (User: ViewModel.UserName, Pass: ViewModel.Password, Focus: 0);
        var done = false;
        var result = LoginResult.Cancel;

        await RenderAsync(
            table,
            async ctx =>
            {
                // Initial build (animated)
                _ = ctx
                    .Update(AnimationDelay100, () => table.AddColumn("Field"))
                    .Update(AnimationDelay80, () => table.AddColumn("Value"))
                    .Update(AnimationDelay60, () => table.AddRow(new Markup(FocusLabel("User", 0, state.Focus)), new Text(state.User)))
                    .Update(AnimationDelay60, () => table.AddRow(new Markup(FocusLabel("Pass", 1, state.Focus)), new Markup(Mask(state.Pass))))
                    .Update(AnimationDelay40, () => table.AddRow(Text.Empty, Text.Empty))
                    .Update(AnimationDelay40, () => table.AddRow(new Markup(string.Empty), new Markup("[grey]Enter submit - Tab switch - Esc cancel[/]")));

                var completion = new TaskCompletionSource<LoginResult>(TaskCreationOptions.RunContinuationsAsynchronously);
                void Complete(LoginResult value)
                {
                    if (done)
                    {
                        return;
                    }

                    done = true;
                    _ = completion.TrySetResult(value);
                    exitCts.Cancel();
                }

                await using var cancellation = exitCts.Token.UnsafeRegister(static state => ((TaskCompletionSource<LoginResult>)state!).TrySetResult(LoginResult.Cancel), completion);
                using var keySubscription = (KeySource?.Invoke(exitCts.Token) ?? ReadKeys(exitCts.Token)).SubscribePrimitives(
                    key => HandleKey(key, ViewModel, table, ctx, ref state, done, Complete),
                    ex => completion.TrySetException(ex),
                    () => completion.TrySetResult(ct.IsCancellationRequested ? LoginResult.Cancel : LoginResult.Exit));

                result = await completion.Task.ConfigureAwait(false);
                ctx.IsFinished();
            },
            ct: exitCts.Token);

        switch (result)
        {
            case LoginResult.Exit:
            {
                ViewModel.HostScreen.Router.NavigationStack.Clear();
                break;
            }

            case LoginResult.Submit when !ct.IsCancellationRequested:
            {
                await ViewModel.SubmitAsync(state.User, state.Pass).ConfigureAwait(false);
                break;
            }

            default:
                break;
        }
    }

    /// <summary>Handles a key received by the login form.</summary>
    /// <param name="key">The received key.</param>
    /// <param name="viewModel">The login view model.</param>
    /// <param name="table">The rendered table.</param>
    /// <param name="ctx">The live display context.</param>
    /// <param name="state">The current credential input state.</param>
    /// <param name="done">Whether input has completed.</param>
    /// <param name="complete">Completes the input session.</param>
    private static void HandleKey(
        ConsoleKeyInfo key,
        LoginViewModel viewModel,
        Table table,
        LiveDisplayContext ctx,
        ref (string User, string Pass, int Focus) state,
        bool done,
        Action<LoginResult> complete)
    {
        if (done)
        {
            return;
        }

        if (key.Key == ConsoleKey.Escape)
        {
            complete(LoginResult.Exit);
            return;
        }

        if (key.Key == ConsoleKey.Tab)
        {
            state.Focus = (state.Focus + 1) % FieldCount;
            table.Rows.Update(0, 0, new Markup(FocusLabel("User", 0, state.Focus)));
            table.Rows.Update(1, 0, new Markup(FocusLabel("Pass", 1, state.Focus)));
            ctx.Refresh();
            return;
        }

        if (key.Key == ConsoleKey.Enter)
        {
            if (state.Focus == 0)
            {
                state.Focus = 1;
                table.Rows.Update(0, 0, new Markup(FocusLabel("User", 0, state.Focus)));
                table.Rows.Update(1, 0, new Markup(FocusLabel("Pass", 1, state.Focus)));
                ctx.Refresh();
                return;
            }

            if (!string.IsNullOrWhiteSpace(state.User) && !string.IsNullOrWhiteSpace(state.Pass))
            {
                complete(LoginResult.Submit);
            }

            return;
        }

        EditCredentials(key, viewModel, table, ctx, ref state);
    }

    /// <summary>Edits the focused credential field.</summary>
    /// <param name="key">The received key.</param>
    /// <param name="viewModel">The login view model.</param>
    /// <param name="table">The rendered table.</param>
    /// <param name="ctx">The live display context.</param>
    /// <param name="state">The current credential input state.</param>
    private static void EditCredentials(ConsoleKeyInfo key, LoginViewModel viewModel, Table table, LiveDisplayContext ctx, ref (string User, string Pass, int Focus) state)
    {
        if (key.Key == ConsoleKey.Backspace)
        {
            if (state.Focus == 0 && state.User.Length > 0)
            {
                state.User = state.User.Substring(0, state.User.Length - 1);
                viewModel.UserName = state.User;
                table.Rows.Update(0, 1, new Text(state.User));
            }
            else if (state.Focus == 1 && state.Pass.Length > 0)
            {
                state.Pass = state.Pass.Substring(0, state.Pass.Length - 1);
                viewModel.Password = state.Pass;
                table.Rows.Update(1, 1, new Markup(Mask(state.Pass)));
            }

            ctx.Refresh();
            return;
        }

        var ch = key.KeyChar;
        if (char.IsControl(ch))
        {
            return;
        }

        if (state.Focus == 0)
        {
            state.User += ch;
            viewModel.UserName = state.User;
            table.Rows.Update(0, 1, new Text(state.User));
        }
        else
        {
            state.Pass += ch;
            viewModel.Password = state.Pass;
            table.Rows.Update(1, 1, new Markup(Mask(state.Pass)));
        }

        ctx.Refresh();
    }

    /// <summary>Masks password characters.</summary>
    /// <param name="value">The password value.</param>
    /// <returns>The masked password.</returns>
    private static string Mask(string value) => new('*', value.Length);

    /// <summary>Highlights the focused credential field.</summary>
    /// <param name="label">The field label.</param>
    /// <param name="row">The field row.</param>
    /// <param name="focusIndex">The focused row.</param>
    /// <returns>The highlighted label.</returns>
    private static string FocusLabel(string label, int row, int focusIndex) => row == focusIndex ? $"[yellow]{label}[/]" : label;
}
