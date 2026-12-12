namespace Spectre.Console.Rx;

/// <summary>
/// Contains extension methods for <see cref="IAnsiConsole"/>.
/// </summary>
public static partial class AnsiConsoleExtensions
{
    /// <summary>
    /// Switches to an alternate screen buffer if the terminal supports it.
    /// </summary>
    /// <param name="console">The console.</param>
    /// <param name="action">The action to execute within the alternate screen buffer.</param>
    public static void AlternateScreen(this IAnsiConsole console, Action action)
    {
        ArgumentNullException.ThrowIfNull(console);
        ArgumentNullException.ThrowIfNull(action);

        EnterAlternateScreen(console);
        try
        {
            action();
        }
        finally
        {
            console.WriteAnsi(writer => writer.ExitAltScreen());
        }
    }

    /// <summary>
    /// Switches to an alternate screen buffer if the terminal supports it.
    /// </summary>
    /// <param name="console">The console.</param>
    /// <param name="action">The asynchronous action to run within the alternate screen buffer.</param>
    /// <returns>A task that completes when the primary screen has been restored.</returns>
    public static async Task AlternateScreenAsync(this IAnsiConsole console, Func<Task> action)
    {
        ArgumentNullException.ThrowIfNull(console);
        ArgumentNullException.ThrowIfNull(action);

        EnterAlternateScreen(console);
        try
        {
            await action().ConfigureAwait(false);
        }
        finally
        {
            console.WriteAnsi(writer => writer.ExitAltScreen());
        }
    }

    private static void EnterAlternateScreen(IAnsiConsole console)
    {
        if (!console.Profile.Capabilities.Ansi)
        {
            throw new NotSupportedException("Alternate buffers are not supported since your terminal does not support ANSI.");
        }

        if (!console.Profile.Capabilities.AlternateBuffer)
        {
            throw new NotSupportedException("Alternate buffers are not supported by your terminal.");
        }

        console.WriteAnsi(w =>
        {
            w.EnterAltScreen();
            w.CursorHome();
        });
    }
}
