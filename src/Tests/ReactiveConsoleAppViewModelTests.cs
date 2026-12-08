// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using ReactiveUI.Reactive;
using Spectre.Console.Rx.ReactiveUI;

namespace Tests;

/// <summary>Tests for the ReactiveUI console application host.</summary>
public sealed class ReactiveConsoleAppViewModelTests
{
    /// <summary>The maximum wait for test work to complete.</summary>
    private const int CompletionTimeoutSeconds = 5;

    /// <summary>The expected number of route notifications.</summary>
    private const int ExpectedRouteCount = 2;

    /// <summary>Ensures that clearing navigation completes the reactive route loop.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WhenNavigationIsCleared_ThenRunAsyncCompletes()
    {
        var app = new ReactiveConsoleAppViewModel();
        var route = new TestRoute(app);
        var seenRoutes = new List<string?>();

        _ = app.Router.Navigate.Execute(route).Subscribe();

        await app.RunAsync(current =>
        {
            seenRoutes.Add(current?.UrlPathSegment);

            if (current is TestRoute)
            {
                app.Exit();
            }

            return Task.CompletedTask;
        }).WaitAsync(TimeSpan.FromSeconds(CompletionTimeoutSeconds));

        await Assert.That(seenRoutes.Count).IsEqualTo(ExpectedRouteCount);
        await Assert.That(seenRoutes[0]).IsEqualTo("test");
        await Assert.That(seenRoutes[1]).IsNull();
    }

    /// <summary>Provides a routable test screen.</summary>
    /// <param name="hostScreen">The screen hosting the route.</param>
    private sealed class TestRoute(IScreen hostScreen) : ReactiveObject, IRoutableViewModel
    {
        /// <summary>Gets the route identifier.</summary>
        public string UrlPathSegment => "test";

        /// <summary>Gets the screen hosting the route.</summary>
        public IScreen HostScreen { get; } = hostScreen;
    }
}
