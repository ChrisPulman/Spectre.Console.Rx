namespace Spectre.Console.Rx;

internal static class ColorSystemDetector
{
    public static ColorSystem Detect(bool supportsAnsi)
    {
        var noColor = Environment.GetEnvironmentVariables().Contains("NO_COLOR");
        var windows = RuntimeInformation.IsOSPlatform(OSPlatform.Windows);
        var version = !noColor && windows && supportsAnsi ? GetWindowsVersionInformation() : null;
        return Detect(
            supportsAnsi,
            noColor,
            windows,
            version,
            Environment.GetEnvironmentVariable("COLORTERM"));
    }

    // Keep terminal policy independent of the host so version boundaries and
    // environment precedence can be verified on every supported operating system.
    internal static ColorSystem Detect(bool supportsAnsi, bool noColor, bool windows, Version? version, string? colorTerm)
    {
        if (noColor)
        {
            return ColorSystem.NoColors;
        }

        if (windows)
        {
            if (!supportsAnsi)
            {
                return ColorSystem.EightBit;
            }

            // Windows 10 build 15063 introduced true color support.
            if (version is not null && ((version.Major == 10 && version.Build >= 15063) || version.Major > 10))
            {
                return ColorSystem.TrueColor;
            }
        }
        else if (string.Equals(colorTerm, "truecolor", StringComparison.OrdinalIgnoreCase) ||
                 string.Equals(colorTerm, "24bit", StringComparison.OrdinalIgnoreCase))
        {
            return ColorSystem.TrueColor;
        }

        return ColorSystem.EightBit;
    }

    private static Version? GetWindowsVersionInformation()
    {
#if NET6_0_OR_GREATER
        return Environment.OSVersion.Version;
#else
        var regex = new System.Text.RegularExpressions.Regex("Microsoft Windows (?'major'[0-9]*).(?'minor'[0-9]*).(?'build'[0-9]*)\\s*$");
        var match = regex.Match(RuntimeInformation.OSDescription);
        if (match.Success && int.TryParse(match.Groups["major"].Value, out var major) &&
            int.TryParse(match.Groups["build"].Value, out var build))
        {
            return new Version(major, 0, build);
        }

        return null;
#endif
    }
}
