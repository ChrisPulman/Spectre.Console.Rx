// Copyright (c) Chris Pulman. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

namespace Spectre.Console.Rx.ReactiveUI;

/// <summary>
/// ReactiveUI builder extensions for Spectre.Console.Rx applications.
/// </summary>
public static class SpectreConsoleRxReactiveUIBuilderExtensions
{
    /// <summary>
    /// Configures ReactiveUI for a Spectre.Console.Rx console application.
    /// </summary>
    /// <param name="builder">The ReactiveUI builder.</param>
    /// <param name="mainThreadScheduler">The main-thread scheduler. Defaults to <see cref="AnsiConsoleRx.Scheduler"/>.</param>
    /// <param name="taskPoolScheduler">The task-pool scheduler. Defaults to <see cref="Sequencer.Default"/>.</param>
    /// <param name="registerPlatformServices">Whether to register ReactiveUI's base .NET platform services.</param>
    /// <returns>The same builder for chaining.</returns>
    public static IReactiveUIBuilder WithSpectreConsoleRx(
        this IReactiveUIBuilder builder,
        ISequencer? mainThreadScheduler = null,
        ISequencer? taskPoolScheduler = null,
        bool registerPlatformServices = true)
    {
        if (builder is null)
        {
            throw new ArgumentNullException(nameof(builder));
        }

        builder.WithCoreServices();

        if (registerPlatformServices)
        {
            builder.WithPlatformServices();
        }

        builder
            .WithTaskPoolScheduler(taskPoolScheduler ?? Sequencer.Default)
            .WithMainThreadScheduler(mainThreadScheduler ?? AnsiConsoleRx.Scheduler);

        return builder;
    }
}
