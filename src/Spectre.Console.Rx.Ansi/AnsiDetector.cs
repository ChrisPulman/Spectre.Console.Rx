namespace Spectre.Console.Rx;

internal static partial class AnsiDetector
{
    private static readonly string[] _termPrefixes =
    [
        "xterm", "rxvt", "eterm", "screen", "vt100", "vt102", "vt220", "vt320", "st-256color", "foot", "wezterm",
    ];

    private static readonly string[] _termFragments =
    [
        "tmux", "ansi", "cygwin", "linux", "konsole", "bvterm", "alacritty",
    ];

    public static (bool Ansi, bool Legacy) Detect(TextWriter buffer, AnsiSupport ansi) => Detect(
            buffer,
            ansi,
            System.Console.IsOutputRedirected,
            System.Console.IsErrorRedirected);

    internal static (bool Ansi, bool Legacy) Detect(
        TextWriter buffer,
        AnsiSupport ansi,
        bool isOutputRedirected,
        bool isErrorRedirected)
    {
        var supportsAnsi = ansi == AnsiSupport.Yes;
        var legacyConsole = false;

        if (ansi == AnsiSupport.Detect)
        {
            if (buffer.IsStandardOut() && isOutputRedirected)
            {
                return (false, false);
            }

            if (buffer.IsStandardError() && isErrorRedirected)
            {
                return (false, false);
            }

            (supportsAnsi, legacyConsole) = AnsiDetector.Detect(buffer.IsStandardError(), true);
            return (supportsAnsi, legacyConsole);
        }

        if (buffer.IsStandardOut() || buffer.IsStandardError())
        {
            // Are we running on Windows?
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                // Try detecting whether or not this is a legacy console
                (_, legacyConsole) = AnsiDetector.Detect(buffer.IsStandardError(), false);
            }
        }

        return (supportsAnsi, legacyConsole);
    }

    private static (bool SupportsAnsi, bool LegacyConsole) Detect(bool stdError, bool upgrade)
    {
        // Running on Windows?
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        {
            // Running under ConEmu?
            var conEmu = Environment.GetEnvironmentVariable("ConEmuANSI");
            if (!string.IsNullOrEmpty(conEmu) && conEmu.Equals("On", StringComparison.OrdinalIgnoreCase))
            {
                return (true, false);
            }

            var supportsAnsi = Windows.SupportsAnsi(upgrade, stdError, out var legacyConsole);
            return (supportsAnsi, legacyConsole);
        }

        return DetectFromTerm();
    }

    private static (bool SupportsAnsi, bool LegacyConsole) DetectFromTerm()
    {
        // Check if the terminal is of type ANSI/VT100/xterm compatible.
        var term = Environment.GetEnvironmentVariable("TERM");
        var supported = IsAnsiTerminal(term);
        return (supported, !supported);
    }

    internal static bool IsAnsiTerminal(string? term) => term is not null && !string.IsNullOrWhiteSpace(term) &&
        (_termPrefixes.Any(prefix => term.StartsWith(prefix, StringComparison.Ordinal)) ||
         _termFragments.Any(fragment => term.Contains(fragment)));

    private static partial class Windows
    {
        private const int StdOutputHandle = -11;
        private const int StdErrorHandle = -12;

#if NETFRAMEWORK
        [DllImport("kernel32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GetConsoleMode(IntPtr hConsoleHandle, out uint lpMode);

        [DllImport("kernel32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool SetConsoleMode(IntPtr hConsoleHandle, uint dwMode);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern IntPtr GetStdHandle(int nStdHandle);
#else
        [LibraryImport("kernel32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static partial bool GetConsoleMode(IntPtr hConsoleHandle, out uint lpMode);

        [LibraryImport("kernel32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static partial bool SetConsoleMode(IntPtr hConsoleHandle, uint dwMode);

        [LibraryImport("kernel32.dll", SetLastError = true)]
        private static partial IntPtr GetStdHandle(int nStdHandle);
#endif

        public static bool SupportsAnsi(bool upgrade, bool stdError, out bool isLegacy)
        {
            IntPtr handle = default;
            var result = NegotiateWindowsMode(upgrade,
                () =>
                {
                    handle = GetStdHandle(stdError ? StdErrorHandle : StdOutputHandle);
                    return GetConsoleMode(handle, out var mode) ? mode : null;
                },
                mode => SetConsoleMode(handle, mode), DetectFromTerm);
            isLegacy = result.LegacyConsole;
            return result.SupportsAnsi;
        }
    }

    internal static (bool SupportsAnsi, bool LegacyConsole) NegotiateWindowsMode(
        bool upgrade, Func<uint?> getMode, Func<uint, bool> setMode,
        Func<(bool SupportsAnsi, bool LegacyConsole)> detectFromTerm)
    {
        const uint enableVirtualTerminalProcessing = 0x0004;
        const uint disableNewlineAutoReturn = 0x0008;
        var legacy = false;
        try
        {
            var mode = getMode();
            if (mode is null)
            {
                var fallback = detectFromTerm();
                return (fallback.SupportsAnsi, fallback.SupportsAnsi && fallback.LegacyConsole);
            }

            if ((mode.Value & enableVirtualTerminalProcessing) == 0)
            {
                legacy = true;
                if (!upgrade || !setMode(mode.Value | enableVirtualTerminalProcessing | disableNewlineAutoReturn))
                {
                    return (false, legacy);
                }

                legacy = false;
            }

            return (true, legacy);
        }
        catch
        {
            return (false, legacy);
        }
    }
}
