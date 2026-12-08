// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Reactive.Threading.Tasks;
using ReactiveUI.Reactive;
using ReactiveUI.Reactive.Builder;
using Spectre.Console.Rx.ReactiveUI;

namespace Tests;

/// <summary>Tests for route-changing console input flows.</summary>
public sealed class ReactiveConsoleInputFlowTests
{
    /// <summary>The maximum wait for test work to complete.</summary>
    private const int CompletionTimeoutSeconds = 5;

    /// <summary>The login route identifier.</summary>
    private const string LoginRoute = "login";

    /// <summary>The expected number of route notifications.</summary>
    private const int ExpectedRouteCount = 3;

    /// <summary>Verifies that one submit key and one exit key drive the expected routed screens.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test.</returns>
    [Test]
    public async Task WhenLoginAndExitKeysArePressedOnce_ThenEachActionRunsOnce()
    {
        _ = RxAppBuilder
            .CreateReactiveUIBuilder()
            .WithSpectreConsoleRx()
            .Build();

        var original = AnsiConsole.Console;
        using var console = new TestConsole();

        console.Input.PushText("demo");
        console.Input.PushKey(ConsoleKey.Enter);
        console.Input.PushText("password");
        console.Input.PushKey(ConsoleKey.Enter);
        console.Input.PushKey(ConsoleKey.Escape);

        AnsiConsole.Console = console;

        try
        {
            var app = new TestAppViewModel();
            var seenRoutes = new List<string?>();

            await app.Router.Navigate.Execute(new TestLoginViewModel(app)).ToTask();

            await app.RunAsync(async route =>
            {
                seenRoutes.Add(route?.UrlPathSegment);

                switch (route)
                {
                    case TestLoginViewModel login:
                    {
                        await ReactiveConsoleAppViewModel.RenderViewAsync<TestLoginView, TestLoginViewModel>(login);
                        break;
                    }

                    case TestMainViewModel main:
                    {
                        await ReactiveConsoleAppViewModel.RenderViewAsync<TestMainView, TestMainViewModel>(main);
                        break;
                    }
                }
            }).WaitAsync(TimeSpan.FromSeconds(CompletionTimeoutSeconds));

            await Assert.That(seenRoutes.Count).IsEqualTo(ExpectedRouteCount);
            await Assert.That(seenRoutes[0]).IsEqualTo(LoginRoute);
            await Assert.That(seenRoutes[1]).IsEqualTo("main");
            await Assert.That(seenRoutes[2]).IsNull();
            await Assert.That(app.LoginSubmitCount).IsEqualTo(1);
            await Assert.That(app.MainExitCount).IsEqualTo(1);
        }
        finally
        {
            AnsiConsole.Console = original;
        }
    }

    /// <summary>Provides the test application routes and action counters.</summary>
    private sealed class TestAppViewModel : ReactiveConsoleAppViewModel
    {
        /// <summary>Gets the number of submitted login actions.</summary>
        public int LoginSubmitCount { get; private set; }

        /// <summary>Gets the number of requested exits.</summary>
        public int MainExitCount { get; private set; }

        /// <summary>Submits login and navigates to the main route.</summary>
        /// <param name="userName">The submitted user name.</param>
        /// <returns>The navigation task.</returns>
        public async Task SubmitLoginAsync(string userName)
        {
            LoginSubmitCount++;
            await Router.Navigate.Execute(new TestMainViewModel(this, userName)).ToTask();
        }

        /// <summary>Counts the main exit action and clears navigation.</summary>
        public void ExitMain()
        {
            MainExitCount++;
            Exit();
        }
    }

    /// <summary>Represents the login route for the input flow test.</summary>
    /// <param name="host">The screen hosting the route.</param>
    private sealed class TestLoginViewModel(TestAppViewModel host) : ReactiveObject, IRoutableViewModel
    {
        /// <summary>Gets the route identifier.</summary>
        public string UrlPathSegment => LoginRoute;

        /// <summary>Gets the screen hosting the route.</summary>
        public IScreen HostScreen { get; } = host;

        /// <summary>Gets the test application hosting the route.</summary>
        public TestAppViewModel App { get; } = host;
    }

    /// <summary>Represents the main route for the input flow test.</summary>
    /// <param name="host">The screen hosting the route.</param>
    /// <param name="userName">The submitted user name.</param>
    private sealed class TestMainViewModel(TestAppViewModel host, string userName) : ReactiveObject, IRoutableViewModel
    {
        /// <summary>Gets the route identifier.</summary>
        public string UrlPathSegment => "main";

        /// <summary>Gets the screen hosting the route.</summary>
        public IScreen HostScreen { get; } = host;

        /// <summary>Gets the test application hosting the route.</summary>
        public TestAppViewModel App { get; } = host;

        /// <summary>Gets the submitted user name.</summary>
        public string UserName { get; } = userName;
    }

    /// <summary>Renders the login input flow.</summary>
    private sealed class TestLoginView : ReactiveConsoleView<TestLoginViewModel>
    {
        public override async Task RenderAsync(CancellationToken ct = default)
        {
            if (ViewModel is null)
            {
                return;
            }

            using var screenCancellation = CancellationTokenSource.CreateLinkedTokenSource(ct);
            var userName = string.Empty;
            var password = string.Empty;
            var focusIndex = 0;
            var result = false;
            var done = false;

            await RenderAsync(
                new Text(LoginRoute),
                async ctx =>
                {
                    var completion = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
                    void Complete(bool value)
                    {
                        if (done)
                        {
                            return;
                        }

                        done = true;
                        result = value;
                        _ = completion.TrySetResult(value);
                        screenCancellation.Cancel();
                    }

                    await using var cancellation = screenCancellation.Token.UnsafeRegister(static state => ((TaskCompletionSource<bool>)state!).TrySetResult(false), completion);
                    using var keys = ReadKeys(screenCancellation.Token).Subscribe(key =>
                    {
                        if (done)
                        {
                            return;
                        }

                        if (key.Key == ConsoleKey.Enter)
                        {
                            if (focusIndex == 0)
                            {
                                focusIndex = 1;
                            }
                            else if (userName.Length > 0 && password.Length > 0)
                            {
                                Complete(true);
                            }

                            return;
                        }

                        AppendCharacter(key, focusIndex, ref userName, ref password);
                    });

                    await completion.Task;
                    ctx.IsFinished();
                },
                ct: screenCancellation.Token);

            if (result)
            {
                await ViewModel.App.SubmitLoginAsync(userName);
            }
        }

        /// <summary>Appends a printable key to the focused input.</summary>
        /// <param name="key">The pressed key.</param>
        /// <param name="focusIndex">The focused input index.</param>
        /// <param name="userName">The user name input.</param>
        /// <param name="password">The password input.</param>
        private static void AppendCharacter(ConsoleKeyInfo key, int focusIndex, ref string userName, ref string password)
        {
            if (char.IsControl(key.KeyChar))
            {
                return;
            }

            if (focusIndex == 0)
            {
                userName += key.KeyChar;
            }
            else
            {
                password += key.KeyChar;
            }
        }
    }

    /// <summary>Renders the main input flow.</summary>
    private sealed class TestMainView : ReactiveConsoleView<TestMainViewModel>
    {
        public override async Task RenderAsync(CancellationToken ct = default)
        {
            if (ViewModel is null)
            {
                return;
            }

            using var screenCancellation = CancellationTokenSource.CreateLinkedTokenSource(ct);
            var exit = false;

            await RenderAsync(
                new Text($"main {ViewModel.UserName}"),
                async ctx =>
                {
                    var completion = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
                    void Complete()
                    {
                        exit = true;
                        _ = completion.TrySetResult();
                        screenCancellation.Cancel();
                    }

                    await using var cancellation = screenCancellation.Token.UnsafeRegister(static state => ((TaskCompletionSource)state!).TrySetResult(), completion);
                    using var keys = ReadKeys(screenCancellation.Token).Subscribe(key =>
                    {
                        if (key.Key == ConsoleKey.Escape)
                        {
                            Complete();
                        }
                    });

                    await completion.Task;
                    ctx.IsFinished();
                },
                ct: screenCancellation.Token);

            if (exit)
            {
                ViewModel.App.ExitMain();
            }
        }
    }
}
