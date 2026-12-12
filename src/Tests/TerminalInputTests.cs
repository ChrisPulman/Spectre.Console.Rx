// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace Tests;

/// <summary>Checks the native input path in a dedicated terminal session.</summary>
public sealed class TerminalInputTests
{
    /// <summary>Reads two keys supplied by the terminal driver using the async and synchronous APIs.</summary>
    /// <returns>A task that completes after checking the key characters and availability.</returns>
    [Test]
    public async Task Input_AttachedTerminal_ReadsPendingAndBufferedKeys()
    {
        const string terminalTest = "SPECTRE_RX_TERMINAL_INPUT_TEST";
        Skip.Unless(
            Environment.GetEnvironmentVariable(terminalTest) == "1" && !System.Console.IsInputRedirected,
            "Requires a dedicated terminal session that supplies the keys a and b.");

        const int timeoutSeconds = 45;
        const int pollMilliseconds = 10;
        var console = AnsiConsole.Create(new AnsiConsoleSettings { Interactive = InteractionSupport.Yes });
        var input = console.Input;
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(timeoutSeconds));

        var pending = input.ReadKeyAsync(true, timeout.Token);
        await Assert.That(pending.IsCompleted).IsFalse();
        await Assert.That((await pending)?.KeyChar).IsEqualTo('a');

        using var poll = new PeriodicTimer(TimeSpan.FromMilliseconds(pollMilliseconds));
        while (!input.IsKeyAvailable())
        {
            _ = await poll.WaitForNextTickAsync(timeout.Token);
        }

        await Assert.That(ReadBufferedKey(input)?.KeyChar).IsEqualTo('b');
    }

    /// <summary>Reads an already available key using the synchronous input path.</summary>
    /// <param name="input">The terminal input.</param>
    /// <returns>The buffered key information.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static ConsoleKeyInfo? ReadBufferedKey(IAnsiConsoleInput input) => input.ReadKey(true);
}
