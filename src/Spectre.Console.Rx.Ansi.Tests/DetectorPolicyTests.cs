namespace Spectre.Console.Rx.Ansi.Tests;

public sealed class DetectorPolicyTests
{
    [Test]
    [Arguments(false, false, false, null, ColorSystem.EightBit)]
    [Arguments(false, false, false, "TRUECOLOR", ColorSystem.TrueColor)]
    [Arguments(true, false, false, "24BIT", ColorSystem.TrueColor)]
    [Arguments(true, false, false, " truecolor ", ColorSystem.EightBit)]
    [Arguments(true, false, false, "256color", ColorSystem.EightBit)]
    [Arguments(true, true, false, "truecolor", ColorSystem.NoColors)]
    [Arguments(true, true, true, "truecolor", ColorSystem.NoColors)]
    [Arguments(false, false, true, "truecolor", ColorSystem.EightBit)]
    public async Task Color_Environment_Policy_Preserves_Precedence(bool ansi, bool noColor, bool windows, string? term, ColorSystem expected)
    {
        await Assert.That(ColorSystemDetector.Detect(ansi, noColor, windows, new Version(11, 0, 1), term)).IsEqualTo(expected);
    }

    [Test]
    [Arguments(6, 99999, ColorSystem.EightBit)]
    [Arguments(10, 15062, ColorSystem.EightBit)]
    [Arguments(10, 15063, ColorSystem.TrueColor)]
    [Arguments(10, 20000, ColorSystem.TrueColor)]
    [Arguments(11, 1, ColorSystem.TrueColor)]
    public async Task Windows_TrueColor_Support_Respects_Version_Boundary(int major, int build, ColorSystem expected)
    {
        await Assert.That(ColorSystemDetector.Detect(true, false, true, new Version(major, 0, build), "truecolor")).IsEqualTo(expected);
    }

    [Test]
    public async Task Unknown_Windows_Version_Falls_Back_To_EightBit()
    {
        await Assert.That(ColorSystemDetector.Detect(true, false, true, null, "truecolor")).IsEqualTo(ColorSystem.EightBit);
    }
    [Test]
    public async Task Default_Color_Converts_To_Unspecified_Console_Color()
    {
        await Assert.That(Color.ToConsoleColor(Color.Default)).IsEqualTo((ConsoleColor)(-1));
        await Assert.That((Color)(ConsoleColor)(-1)).IsEqualTo(Color.Default);
    }
}
