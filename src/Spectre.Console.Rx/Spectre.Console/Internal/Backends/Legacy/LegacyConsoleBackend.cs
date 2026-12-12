namespace Spectre.Console.Rx;

internal sealed class LegacyConsoleBackend(IAnsiConsole console, TerminalOperations? terminal = null) : IAnsiConsoleBackend
{
    private readonly IAnsiConsole _console = console ?? throw new System.ArgumentNullException(nameof(console));
    private readonly TerminalOperations _terminal = terminal ?? TerminalOperations.System;
    private Style _lastStyle = Style.Plain;

    public IAnsiConsoleCursor Cursor { get; } = new LegacyConsoleCursor(terminal);

    public void Clear(bool home) => TryConsoleOperation(() =>
                                         {
                                             var (x, y) = (_terminal.GetCursorLeft(), _terminal.GetCursorTop());

                                             _terminal.Clear();

                                             if (!home)
                                             {
                                                 // Set the cursor position
                                                 _terminal.SetCursorPosition(x, y);
                                             }
                                         });

    public void Write(IRenderable renderable)
    {
        foreach (var segment in renderable.GetSegments(_console))
        {
            if (segment.IsControlCode)
            {
                continue;
            }

            if (!_lastStyle.Equals(segment.Style))
            {
                SetStyle(segment.Style);
            }

            _console.Profile.Out.Writer.Write(segment.Text.NormalizeNewLines(native: true));
        }
    }

    public void Write(Action<AnsiWriter> action)
    {
        // Do nothing. The backend is not capable of emitting ANSI/VT escape sequences.
    }

    private void SetStyle(Style style)
    {
        _lastStyle = style;

        if (_console.Profile.Capabilities.ColorSystem == ColorSystem.NoColors)
        {
            return;
        }

        TryConsoleOperation(_terminal.ResetColor);

        var background = Color.ToConsoleColor(style.Background);
        if ((int)background != -1)
        {
            TryConsoleOperation(() => _terminal.SetBackgroundColor(background));
        }

        var foreground = Color.ToConsoleColor(style.Foreground);
        if ((int)foreground != -1)
        {
            TryConsoleOperation(() => _terminal.SetForegroundColor(foreground));
        }
    }

    private static void TryConsoleOperation(Action action)
    {
        try
        {
            action();
        }
        catch (IOException)
        {
        }
        catch (InvalidOperationException)
        {
        }
        catch (UnauthorizedAccessException)
        {
        }
    }
}
