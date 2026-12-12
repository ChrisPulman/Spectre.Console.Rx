namespace Spectre.Console.Rx;

/// <summary>
/// A console capable of writing ANSI escape sequences.
/// </summary>
public static partial class AnsiConsole
{
    /// <summary>
    /// Switches to an alternate screen buffer if the terminal supports it.
    /// </summary>
    /// <param name="action">The action to execute within the alternate screen buffer.</param>
    public static void AlternateScreen(Action action) => Console.AlternateScreen(action);

    /// <summary>
    /// Switches to an alternate screen buffer if the terminal supports it.
    /// </summary>
    /// <param name="action">The asynchronous action to run within the alternate screen buffer.</param>
    /// <returns>A task that completes when the primary screen has been restored.</returns>
    public static Task AlternateScreenAsync(Func<Task> action) => Console.AlternateScreenAsync(action);
}
