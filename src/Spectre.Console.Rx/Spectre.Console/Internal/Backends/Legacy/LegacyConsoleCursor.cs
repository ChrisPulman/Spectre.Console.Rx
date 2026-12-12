namespace Spectre.Console.Rx;

internal sealed class LegacyConsoleCursor(TerminalOperations? terminal = null) : IAnsiConsoleCursor
{
    private readonly TerminalOperations _terminal = terminal ?? TerminalOperations.System;

    public void Show(bool show) => TryConsoleOperation(() => _terminal.SetCursorVisible(show));

    public void Move(CursorDirection direction, int steps)
    {
        if (steps == 0)
        {
            return;
        }

        TryConsoleOperation(() =>
        {
            switch (direction)
            {
                case CursorDirection.Up:
                    _terminal.SetCursorTop(_terminal.GetCursorTop() - steps);
                    break;
                case CursorDirection.Down:
                    _terminal.SetCursorTop(_terminal.GetCursorTop() + steps);
                    break;
                case CursorDirection.Left:
                    _terminal.SetCursorLeft(_terminal.GetCursorLeft() - steps);
                    break;
                case CursorDirection.Right:
                    _terminal.SetCursorLeft(_terminal.GetCursorLeft() + steps);
                    break;
            }
        });
    }

    public void SetPosition(int x, int y) => TryConsoleOperation(() =>
                                                  {
                                                      _terminal.SetCursorLeft(x);
                                                      _terminal.SetCursorTop(y);
                                                  });

    private void TryConsoleOperation(Action action)
    {
        if (_terminal.IsOutputRedirected())
        {
            return;
        }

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
        catch (ArgumentOutOfRangeException)
        {
        }
    }
}
