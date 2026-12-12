namespace Spectre.Console.Rx;

// Composes terminal access so legacy rendering can run against a deterministic terminal.
internal sealed class TerminalOperations
{
    public static TerminalOperations System { get; } = new();

    public Func<int> GetCursorLeft { get; init; } = static () => global::System.Console.CursorLeft;
    public Func<int> GetCursorTop { get; init; } = static () => global::System.Console.CursorTop;
    public Action<int> SetCursorLeft { get; init; } = static value => global::System.Console.CursorLeft = value;
    public Action<int> SetCursorTop { get; init; } = static value => global::System.Console.CursorTop = value;
    public Action<bool> SetCursorVisible { get; init; } = static value => global::System.Console.CursorVisible = value;
    public Func<bool> IsOutputRedirected { get; init; } = static () => global::System.Console.IsOutputRedirected;
    public Action Clear { get; init; } = global::System.Console.Clear;
    public Action<int, int> SetCursorPosition { get; init; } = global::System.Console.SetCursorPosition;
    public Action ResetColor { get; init; } = global::System.Console.ResetColor;
    public Action<ConsoleColor> SetBackgroundColor { get; init; } = static value => global::System.Console.BackgroundColor = value;
    public Action<ConsoleColor> SetForegroundColor { get; init; } = static value => global::System.Console.ForegroundColor = value;
    public Func<int> GetBufferWidth { get; init; } = static () => global::System.Console.BufferWidth;
    public Func<int> GetWindowHeight { get; init; } = static () => global::System.Console.WindowHeight;
}
