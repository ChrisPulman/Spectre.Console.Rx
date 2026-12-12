namespace Spectre.Console.Rx;

internal static class ConsoleHelper
{
    public static int GetSafeWidth(int defaultValue = Constants.DefaultTerminalWidth) =>
        GetSafeWidth(TerminalOperations.System.GetBufferWidth, defaultValue);

    public static int GetSafeHeight(int defaultValue = Constants.DefaultTerminalHeight) =>
        GetSafeHeight(TerminalOperations.System.GetWindowHeight, defaultValue);

    internal static int GetSafeWidth(Func<int> readWidth, int defaultValue)
    {
        try
        {
            var width = readWidth();
            return width <= 0 ? defaultValue : width;
        }
        catch (IOException)
        {
            return defaultValue;
        }
    }

    internal static int GetSafeHeight(Func<int> readHeight, int defaultValue)
    {
        try
        {
            var height = readHeight();
            return height <= 0 ? defaultValue : height;
        }
        catch (IOException)
        {
            return defaultValue;
        }
    }
}
