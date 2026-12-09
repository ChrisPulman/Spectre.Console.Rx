// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Threading;
using ReactiveUIConsoleExample.ViewModels;
using ReactiveUIConsoleExample.Views;
using Spectre.Console.Rx;
using Spectre.Console.Rx.ReactiveUI;

const int CommandTimeoutSeconds = 5;

_ = RxAppBuilder
    .CreateReactiveUIBuilder()
    .WithSpectreConsoleRx()
    .Build();

var smokeTest = args.Contains("--smoke-test", StringComparer.OrdinalIgnoreCase);

var interactive = AnsiConsole.Profile.Capabilities.Interactive && !System.Console.IsInputRedirected && !System.Console.IsOutputRedirected;

if (smokeTest)
{
    var smokeApp = new AppViewModel();
    smokeApp.NavigateToLogin();

    if (smokeApp.Router.GetCurrentViewModel() is not LoginViewModel smokeLogin)
    {
        throw new InvalidOperationException("ReactiveUI routing did not initialize the login route.");
    }

    smokeLogin.UserName = "demo [user]";
    smokeLogin.Password = "password";
    var renderedLogin = false;
    var renderedMain = false;
    var routeCompleted = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
    using var smokeCancellation = new CancellationTokenSource(TimeSpan.FromSeconds(CommandTimeoutSeconds));
    using var routeSubscription = SubscribeRoutes(
        smokeApp,
        current =>
        {
            switch (current)
            {
                case LoginViewModel login:
                {
                    renderedLogin = true;
                    var view = new LoginView { ViewModel = login, KeySource = LoginKeys };
                    return FromRenderAsync(() => view.RenderAsync(smokeCancellation.Token));
                }

                case MainViewModel main:
                {
                    renderedMain = true;
                    var view = new MainView { ViewModel = main, KeySource = ExitKeys };
                    return FromRenderAsync(() => view.RenderAsync(smokeCancellation.Token));
                }

                case null:
                {
                    _ = routeCompleted.TrySetResult();
                    return Signal.Return(RxVoid.Default);
                }

                default:
                    throw new InvalidOperationException("ReactiveUI routing selected an unexpected route.");
            }
        },
        ex => routeCompleted.TrySetException(ex));

    await routeCompleted.Task.WaitAsync(TimeSpan.FromSeconds(CommandTimeoutSeconds));
    if (!renderedLogin || !renderedMain || smokeApp.Router.GetCurrentViewModel() is not null)
    {
        throw new InvalidOperationException("ReactiveUI scripted login and exit workflow did not complete.");
    }

    AnsiConsole.WriteLine("ReactiveUIConsoleExample initialized.");
    return;
}

if (!interactive)
{
    AnsiConsole.WriteLine("ReactiveUIConsoleExample requires an interactive terminal. Use --smoke-test for non-interactive verification.");
    return;
}

using var appCancellation = new CancellationTokenSource();

System.Console.CancelKeyPress += (_, eventArgs) =>
{
    eventArgs.Cancel = true;
    appCancellation.Cancel();
};

var app = new AppViewModel();

app.NavigateToLogin();

using var completed = new ManualResetEventSlim(false);

Exception? error = null;

using var appSubscription = SubscribeRoutes(
    app,
    current =>
        current switch
        {
            LoginViewModel login => FromRenderAsync(() => ReactiveConsoleAppViewModel.RenderViewAsync<LoginView, LoginViewModel>(login, appCancellation.Token)),
            MainViewModel main => FromRenderAsync(() => ReactiveConsoleAppViewModel.RenderViewAsync<MainView, MainViewModel>(main, appCancellation.Token)),
            _ => Signal.Defer(() =>
            {
                completed.Set();
                return Signal.Return(RxVoid.Default);
            }),
        },
    ex =>
    {
        error = ex;
        completed.Set();
    });

try
{
    completed.Wait(appCancellation.Token);
}
catch (OperationCanceledException) when (appCancellation.IsCancellationRequested)
{
    return;
}

if (error is not null)
{
    throw new InvalidOperationException("ReactiveUI console application failed.", error);
}

static IDisposable SubscribeRoutes(
    AppViewModel app,
    Func<IRoutableViewModel?, IObservable<RxVoid>> renderRoute,
    Action<Exception> onError) => app.Router.CurrentViewModel
        .StartWith(app.Router.GetCurrentViewModel())
        .DistinctUntilChanged()
        .Select(route => Signal.Defer(() =>
        {
            AnsiConsole.Clear();
            return renderRoute(route);
        }))
        .Concat()
        .SubscribePrimitives(static _ => { }, onError);

static IObservable<RxVoid> FromRenderAsync(Func<Task> render) => Signal.FromAsync(async () =>
{
    await render().ConfigureAwait(false);
    return RxVoid.Default;
});

static IObservable<ConsoleKeyInfo> LoginKeys(CancellationToken ct) => new[]
{
    new ConsoleKeyInfo('\r', ConsoleKey.Enter, false, false, false),
    new ConsoleKeyInfo('\r', ConsoleKey.Enter, false, false, false),
}.ToObservable(ct);

static IObservable<ConsoleKeyInfo> ExitKeys(CancellationToken _) =>
    Signal.Return(new ConsoleKeyInfo('\u001b', ConsoleKey.Escape, false, false, false));
