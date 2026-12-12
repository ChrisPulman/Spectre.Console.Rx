namespace Spectre.Console.Rx;

/// <summary>
/// Contains extension methods for <see cref="IAnsiConsole"/>.
/// </summary>
public static partial class AnsiConsoleExtensions
{
    internal static async Task<string> ReadLine(this IAnsiConsole console, Style? style, bool secret, char? mask,
        IEnumerable<string>? items = null, string? initialInput = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(console);

        style ??= Style.Plain;
        var text = string.Empty;

        var autocomplete = new List<string>(items ?? []);

        Queue<ConsoleKeyInfo>? injectedQueue = null;
        if (initialInput is { Length: > 0 })
        {
            injectedQueue = new Queue<ConsoleKeyInfo>();
            foreach (var ch in initialInput)
            {
                var control = char.IsUpper(ch);
                injectedQueue.Enqueue(new ConsoleKeyInfo(ch, (ConsoleKey)ch, false, false, control));
            }
        }

        while (true)
        {
            cancellationToken.ThrowIfCancellationRequested();

            ConsoleKeyInfo? rawKey;
            if (injectedQueue != null && injectedQueue.Count > 0)
            {
                rawKey = injectedQueue.Dequeue();
            }
            else
            {
                rawKey = await console.Input.ReadKeyAsync(true, cancellationToken).ConfigureAwait(false);
            }

            if (rawKey == null)
            {
                continue;
            }

            var key = rawKey.Value;
            if (key.Key == ConsoleKey.Enter)
            {
                return text;
            }

            if (key.Key == ConsoleKey.Tab && autocomplete.Count > 0)
            {
                var backward = key.Modifiers.HasFlag(ConsoleModifiers.Shift);
                var replace = AutoComplete(autocomplete, text, backward);
                if (!string.IsNullOrEmpty(replace))
                {
                    // Render the suggestion
                    console.Write("\b \b".Repeat(text.Length), style);
                    console.Write(replace);
                    text = replace;
                    continue;
                }
            }

            if (key.Key == ConsoleKey.Backspace)
            {
                if (text.Length > 0)
                {
                    var lastChar = text.Last();
                    text = text.Substring(0, text.Length - 1);

                    if (mask != null)
                    {
                        if (UnicodeCalculator.GetWidth(lastChar) == 1)
                        {
                            console.Write("\b \b");
                        }
                        else if (UnicodeCalculator.GetWidth(lastChar) == 2)
                        {
                            console.Write("\b \b\b \b");
                        }
                    }
                }

                continue;
            }

            if (!char.IsControl(key.KeyChar))
            {
                text += key.KeyChar.ToString();
                var output = key.KeyChar.ToString();
                console.Write(secret ? output.Mask(mask) : output, style);
            }
        }
    }

    private static string AutoComplete(List<string> autocomplete, string text, bool backward)
    {
        var foundIndex = autocomplete.IndexOf(text);
        if (foundIndex < 0)
        {
            return autocomplete.Find(item => item.StartsWith(text, true, CultureInfo.InvariantCulture)) ?? string.Empty;
        }

        var index = foundIndex + (backward ? -1 : 1);
        if (index >= autocomplete.Count)
        {
            index = 0;
        }

        if (index < 0)
        {
            index = autocomplete.Count - 1;
        }

        return autocomplete[index];
    }
}
