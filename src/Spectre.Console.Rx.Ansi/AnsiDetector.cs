namespace Spectre.Console.Rx;

internal static partial class AnsiDetector
{
    private static readonly string[] _termPrefixes =
    [
        "xterm", "rxvt", "eterm", "screen", "vt100", "vt102", "vt220", "vt320", "st-256color",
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
        if (!string.IsNullOrWhiteSpace(term))
        {
            if (_termPrefixes.Any(prefix => term.StartsWith(prefix, StringComparison.Ordinal)) ||
                _termFragments.Any(fragment => term.Contains(fragment)))
            {
                return (true, false);
            }
        }

        return (false, true);
    }

    private static partial class Windows
    {
        private const int StdOutputHandle = -11;
        private const int StdErrorHandle = -12;
        private const uint EnableVirtualTerminalProcessing = 0x0004;
        private const uint DisableNewlineAutoReturn = 0x0008;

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
            isLegacy = false;

            try
            {
                var @out = GetStdHandle(stdError ? StdErrorHandle : StdOutputHandle);
                if (!GetConsoleMode(@out, out var mode))
                {
                    // Could not get console mode, try TERM (set in cygwin, WSL-Shell).
                    var (ansiFromTerm, legacyFromTerm) = DetectFromTerm();

                    isLegacy = ansiFromTerm ? legacyFromTerm : isLegacy;
                    return ansiFromTerm;
                }

                if ((mode & EnableVirtualTerminalProcessing) == 0)
                {
                    isLegacy = true;

                    if (!upgrade)
                    {
                        return false;
                    }

                    // Try enable ANSI support.
                    mode |= EnableVirtualTerminalProcessing | DisableNewlineAutoReturn;
                    if (!SetConsoleMode(@out, mode))
                    {
                        // Enabling failed.
                        return false;
                    }

                    isLegacy = false;
                }

                return true;
            }
            catch
            {
                // All we know here is that we don't support ANSI.
                return false;
            }
        }
    }
}
