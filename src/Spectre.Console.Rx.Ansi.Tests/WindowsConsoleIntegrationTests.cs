using System.Reflection;

namespace Spectre.Console.Rx.Ansi.Tests;

public sealed class WindowsConsoleIntegrationTests
{
    // Opt in only inside an isolated Windows terminal: this test changes its output mode.
    [Test]
    [NotInParallel]
    public async Task Detection_Upgrades_Native_Console_And_Preserves_Existing_Mode_Flags()
    {
        if (!OperatingSystem.IsWindows() || Environment.GetEnvironmentVariable("SPECTRE_TEST_WINDOWS_CONSOLE") != "1")
        {
            return;
        }

        var handle = GetStdHandle(-11);
        await Assert.That(GetConsoleMode(handle, out var original)).IsTrue();
        var conEmu = Environment.GetEnvironmentVariable("ConEmuANSI");
        try
        {
            Environment.SetEnvironmentVariable("ConEmuANSI", null);
            var legacyMode = original & ~4u;
            await Assert.That(SetConsoleMode(handle, legacyMode)).IsTrue();
            var result = AnsiDetector.Detect(System.Console.Out, AnsiSupport.Detect, false, false);
            await Assert.That(result).IsEqualTo((true, false));
            await Assert.That(GetConsoleMode(handle, out var upgraded)).IsTrue();
            await Assert.That(upgraded).IsEqualTo(legacyMode | 12u);
        }
        finally
        {
            SetConsoleMode(handle, original);
            Environment.SetEnvironmentVariable("ConEmuANSI", conEmu);
        }
    }

    private static readonly Type Windows = typeof(AnsiDetector).GetNestedType("Windows", BindingFlags.NonPublic)!;

    private static IntPtr GetStdHandle(int standardHandle) =>
        Windows.GetMethod("GetStdHandle", BindingFlags.Static | BindingFlags.NonPublic)!.CreateDelegate<Func<int, IntPtr>>()(standardHandle);

    private static bool GetConsoleMode(IntPtr handle, out uint mode) =>
        Windows.GetMethod("GetConsoleMode", BindingFlags.Static | BindingFlags.NonPublic)!.CreateDelegate<ReadMode>()(handle, out mode);

    private static bool SetConsoleMode(IntPtr handle, uint mode) =>
        Windows.GetMethod("SetConsoleMode", BindingFlags.Static | BindingFlags.NonPublic)!.CreateDelegate<Func<IntPtr, uint, bool>>()(handle, mode);

    private delegate bool ReadMode(IntPtr handle, out uint mode);
}
