// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Spectre.Console.Rx.ReactiveUI;
using TUnit.Assertions.Extensions;

namespace Tests;

/// <summary>Verifies ReactiveUI adapter errors, cancellation, and view forwarding.</summary>
public sealed class ReactiveOptionalCoverageTests
{
    /// <summary>The maximum wait for asynchronous work.</summary>
    private const int TimeoutSeconds = 5;

    /// <summary>Verifies console input failures notify observers or complete for teardown exceptions.</summary>
    /// <param name="failure">The input failure category.</param>
    /// <returns>The test task.</returns>
    [Test]
    [Arguments("canceled")]
    [Arguments("disposed")]
    [Arguments("failed")]
    public async Task ReadKeys_HandlesInputFailures(string failure)
    {
        Exception error = failure switch
        {
            "canceled" => new OperationCanceledException(),
            "disposed" => new ObjectDisposedException("input"),
            _ => new InvalidOperationException("input failed"),
        };
        var original = AnsiConsole.Console;
        using var console = new TestConsole();
        AnsiConsole.Console = new InputConsole(console, new FailingInput(error));
        try
        {
            var completion = new TaskCompletionSource<Exception?>(TaskCreationOptions.RunContinuationsAsynchronously);
            using var subscription = View.Keys().Subscribe(
                static _ => { },
                exception => completion.TrySetResult(exception),
                () => completion.TrySetResult(null));
            var observed = await completion.Task.WaitAsync(TimeSpan.FromSeconds(TimeoutSeconds));
            await Assert.That(observed).IsEqualTo(failure == "failed" ? error : null);
        }
        finally
        {
            AnsiConsole.Console = original;
        }
    }

    /// <summary>Verifies route rendering forwards the view model and handles an empty route.</summary>
    /// <returns>The test task.</returns>
    [Test]
    public async Task RenderView_ForwardsTypedAndUntypedViewModel()
    {
        var app = new ReactiveConsoleAppViewModel();
        var route = new Route(app);
        var view = new View();
        IViewFor untyped = view;
        untyped.ViewModel = route;
        await Assert.That(untyped.ViewModel).IsSameReferenceAs(route);
        await ReactiveConsoleAppViewModel.RenderViewAsync<View, Route>(null);
        await ReactiveConsoleAppViewModel.RenderViewAsync<View, Route>(route);
    }

    /// <summary>Verifies the reference comparer supports nulls and stable identity hashes.</summary>
    /// <returns>The test task.</returns>
    [Test]
    public async Task RouteComparer_UsesObjectIdentity()
    {
        var type = typeof(ReactiveConsoleAppViewModel).GetNestedType("ReferenceRouteComparer", System.Reflection.BindingFlags.NonPublic)!;
        var comparer = (IEqualityComparer<IRoutableViewModel?>)Activator.CreateInstance(type, nonPublic: true)!;
        var route = new Route(new ReactiveConsoleAppViewModel());
        await Assert.That(comparer.GetHashCode(null!)).IsEqualTo(0);
        await Assert.That(comparer.GetHashCode(route)).IsEqualTo(System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(route));
        await Assert.That(comparer.Equals(route, route)).IsTrue();
        await Assert.That(comparer.Equals(route, null)).IsFalse();
    }

    /// <summary>Verifies both route subscription overloads complete on an empty stack.</summary>
    /// <returns>The test task.</returns>
    [Test]
    public async Task Subscribe_HandlesEmptyRouteAndRendererFailure()
    {
        var app = new ReactiveConsoleAppViewModel();
        await app.SubscribeAsync(static _ => Task.CompletedTask).WaitAsync(TimeSpan.FromSeconds(TimeoutSeconds));
        await app.SubscribeAsync(static (_, _) => Task.CompletedTask).WaitAsync(TimeSpan.FromSeconds(TimeoutSeconds));
        app.Exit();
        await Assert.ThrowsAsync<InvalidOperationException>(() => app.RunAsync(static _ => Task.FromException(new InvalidOperationException())));
        await Assert.ThrowsAsync<ArgumentNullException>(() => app.RunAsync((Func<IRoutableViewModel?, Task>)null!));
        await Assert.ThrowsAsync<ArgumentNullException>(() => app.RunAsync((Func<IRoutableViewModel?, CancellationToken, Task>)null!));
        await Assert.ThrowsAsync<ArgumentNullException>(static () => Task.Run(static () => SpectreConsoleRxReactiveUIBuilderExtensions.WithSpectreConsoleRx(null!)));
    }

    /// <summary>Verifies cancellation raised by a route renderer closes the route loop.</summary>
    /// <returns>The test task.</returns>
    [Test]
    public async Task Run_CanceledRendererCompletes()
    {
        var app = new ReactiveConsoleAppViewModel();
        using var cancellation = new CancellationTokenSource();
        await app.RunAsync(
            async (_, token) =>
        {
            await cancellation.CancelAsync();
            token.ThrowIfCancellationRequested();
        },
            cancellation.Token).WaitAsync(TimeSpan.FromSeconds(TimeoutSeconds));
        await Assert.That(cancellation.IsCancellationRequested).IsTrue();
    }

    /// <summary>Verifies synchronous live execution and both callback guards.</summary>
    /// <returns>The test task.</returns>
    [Test]
    public async Task View_ExecutesSynchronousLiveCallback()
    {
        _ = RxAppBuilder.CreateReactiveUIBuilder().WithSpectreConsoleRx(registerPlatformServices: false).Build();
        var original = AnsiConsole.Console;
        using var console = new TestConsole();
        AnsiConsole.Console = console;
        try
        {
            var view = new View();
            await view.RenderLive().WaitAsync(TimeSpan.FromSeconds(TimeoutSeconds));
            await Assert.That(view.Completed).IsTrue();
            using var cancellation = new CancellationTokenSource();
            await cancellation.CancelAsync();
            await view.RenderCanceled(cancellation.Token).WaitAsync(TimeSpan.FromSeconds(TimeoutSeconds));
            await view.RenderCanceledAsync(cancellation.Token).WaitAsync(TimeSpan.FromSeconds(TimeoutSeconds));
            await Assert.ThrowsAsync<ArgumentNullException>(() => view.InvalidSync());
            await Assert.ThrowsAsync<ArgumentNullException>(() => view.InvalidAsync());
        }
        finally
        {
            AnsiConsole.Console = original;
        }
    }

    /// <summary>A routable test model.</summary>
    /// <param name="screen">The host screen.</param>
    [System.Diagnostics.DebuggerDisplay("{UrlPathSegment}")]
    public sealed class Route(IScreen screen) : ReactiveObject, IRoutableViewModel
    {
        /// <inheritdoc/>
        public string UrlPathSegment => "optional";

        /// <inheritdoc/>
        public IScreen HostScreen => screen;
    }

    /// <summary>A view exposing live display entry points for adapter tests.</summary>
    [System.Diagnostics.DebuggerDisplay("{Completed}")]
    public sealed class View : ReactiveConsoleView<Route>
    {
        /// <summary>Gets whether the completion callback ran.</summary>
        public bool Completed { get; private set; }

        /// <summary>Creates the key stream for input error tests.</summary>
        /// <returns>The console key stream.</returns>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public static IObservable<ConsoleKeyInfo> Keys() => ReadKeys(CancellationToken.None);

        /// <inheritdoc/>
        public override Task RenderAsync(CancellationToken ct = default) => Task.CompletedTask;

        /// <summary>Runs a synchronous live display.</summary>
        /// <returns>The display task.</returns>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public Task RenderLive() => RenderAsync(new Text("live"), static context => { context.IsFinished(); }, () => Completed = true);

        /// <summary>Exercises the synchronous callback guard.</summary>
        /// <returns>The display task.</returns>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public Task InvalidSync() => RenderAsync(new Text("sync"), (Action<LiveDisplayContext>)null!);

        /// <summary>Exercises the asynchronous callback guard.</summary>
        /// <returns>The display task.</returns>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public Task InvalidAsync() => RenderAsync(new Text("async"), (Func<LiveDisplayContext, Task>)null!);

        /// <summary>Cancels a synchronous live callback.</summary>
        /// <param name="token">The canceled token.</param>
        /// <returns>The live task.</returns>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public Task RenderCanceled(CancellationToken token) => RenderAsync(
            new Text("cancel"),
            (Action<LiveDisplayContext>)(_ => throw new OperationCanceledException(token)),
            () => Completed = true,
            ct: token);

        /// <summary>Cancels an asynchronous live callback.</summary>
        /// <param name="token">The canceled token.</param>
        /// <returns>The live task.</returns>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public Task RenderCanceledAsync(CancellationToken token) => RenderAsync(new Text("canceled"), _ => Task.FromCanceled(token), () => Completed = true, ct: token);
    }

    /// <summary>Supplies a deterministic read failure.</summary>
    /// <param name="error">The failure returned by a read.</param>
    private sealed class FailingInput(Exception error) : IAnsiConsoleInput
    {
        /// <inheritdoc/>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public bool IsKeyAvailable() => true;

        /// <inheritdoc/>
        public ConsoleKeyInfo? ReadKey(bool intercept) => throw error;

        /// <inheritdoc/>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public Task<ConsoleKeyInfo?> ReadKeyAsync(bool intercept, CancellationToken cancellationToken) => Task.FromException<ConsoleKeyInfo?>(error);
    }

    /// <summary>Composes a test console with a controlled input source.</summary>
    /// <param name="console">The output console.</param>
    /// <param name="input">The controlled input.</param>
    private sealed class InputConsole(TestConsole console, IAnsiConsoleInput input) : IAnsiConsole
    {
        /// <inheritdoc/>
        public Profile Profile => console.Profile;

        /// <inheritdoc/>
        public IAnsiConsoleCursor Cursor => console.Cursor;

        /// <inheritdoc/>
        public IAnsiConsoleInput Input => input;

        /// <inheritdoc/>
        public IExclusivityMode ExclusivityMode => console.ExclusivityMode;

        /// <inheritdoc/>
        public Spectre.Console.Rx.Rendering.RenderPipeline Pipeline => console.Pipeline;

        /// <inheritdoc/>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public void Clear(bool home) => console.Clear(home);

        /// <inheritdoc/>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public void Write(Spectre.Console.Rx.Rendering.IRenderable renderable) => console.Write(renderable);

        /// <inheritdoc/>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public void WriteAnsi(Action<AnsiWriter> action) => console.WriteAnsi(action);
    }
}
