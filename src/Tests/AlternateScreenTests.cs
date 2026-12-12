// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using TUnit.Assertions.Extensions;

namespace Tests;

/// <summary>Tests for the lifetime of the alternate screen.</summary>
public sealed class AlternateScreenTests
{
    /// <summary>Both global entry points render inside the alternate buffer and restore it afterward.</summary>
    /// <returns>A task that completes after checking the emitted screen transitions.</returns>
    [Test]
    public async Task AlternateScreen_GlobalEntryPoints_UseSharedConsole()
    {
        using var console = new TestConsole();
        var original = AnsiConsole.Console;
        try
        {
            AnsiConsole.Console = console;
            AnsiConsole.AlternateScreen(static () => AnsiConsole.Write("sync"));
            await AnsiConsole.AlternateScreenAsync(static () =>
            {
                AnsiConsole.Write("async");
                return Task.CompletedTask;
            });

            await Assert.That(console.Output).IsEqualTo("\e[?1049h\e[Hsync\e[?1049l\e[?1049h\e[Hasync\e[?1049l");
        }
        finally
        {
            AnsiConsole.Console = original;
        }
    }

    /// <summary>The synchronous callback also restores the primary screen on failure.</summary>
    /// <returns>A task that completes after checking the propagated error and cursor controls.</returns>
    [Test]
    public async Task AlternateScreen_SynchronousFailure_RestoresScreen()
    {
        using var console = new TestConsole();

        await Assert.That(() => console.AlternateScreen(static () => throw new InvalidOperationException()))
            .ThrowsExactly<InvalidOperationException>();
        await Assert.That(console.Output).IsEqualTo("\e[?1049h\e[H\e[?1049l");
    }

    /// <summary>Terminals with ANSI disabled cannot enter alternate screens.</summary>
    /// <returns>A task that completes after checking both entry points.</returns>
    [Test]
    public async Task AlternateScreen_AnsiDisabled_RejectsBothEntryPoints()
    {
        using var console = new TestConsole();
        console.Profile.Capabilities.Ansi = false;

        await Assert.That(() => console.AlternateScreen(static () => { })).ThrowsExactly<NotSupportedException>();
        await Assert.That(() => console.AlternateScreenAsync(static () => Task.CompletedTask)).ThrowsExactly<NotSupportedException>();
        await Assert.That(console.Output).IsEmpty();
    }

    /// <summary>The buffer stays active until asynchronous work completes.</summary>
    /// <returns>A task that completes after checking both screen transitions.</returns>
    [Test]
    public async Task AlternateScreenAsync_PendingAction_KeepsAlternateScreenOpen()
    {
        using var console = new TestConsole();
        var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);

        var operation = console.AlternateScreenAsync(async () =>
        {
            await release.Task;
            console.Write(new Text("Working"));
        });

        await Assert.That(console.Output).IsEqualTo("\e[?1049h\e[H");
        release.SetResult();
        await operation;

        await Assert.That(console.Output).IsEqualTo("\e[?1049h\e[HWorking\e[?1049l");
    }

    /// <summary>The primary screen returns even if the supplied action fails.</summary>
    /// <returns>A task that completes after checking the exception and the restored screen.</returns>
    [Test]
    public async Task AlternateScreenAsync_FailedAction_RestoresPrimaryScreen()
    {
        using var console = new TestConsole();

        await Assert.That(() => console.AlternateScreenAsync(static () => Task.FromException(new InvalidOperationException())))
            .ThrowsExactly<InvalidOperationException>();

        await Assert.That(console.Output).IsEqualTo("\e[?1049h\e[H\e[?1049l");
    }

    /// <summary>Unsupported terminals skip the action and leave the screen alone.</summary>
    /// <returns>A task that completes after checking the rejection.</returns>
    [Test]
    public async Task AlternateScreenAsync_UnsupportedTerminal_DoesNotRunAction()
    {
        using var console = new TestConsole();
        console.Profile.Capabilities.AlternateBuffer = false;

        await Assert.That(() => console.AlternateScreenAsync(static () => throw new InvalidOperationException()))
            .ThrowsExactly<NotSupportedException>();
        await Assert.That(console.Output).IsEmpty();
    }
}
