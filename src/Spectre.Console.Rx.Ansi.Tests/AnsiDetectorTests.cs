namespace Spectre.Console.Rx.Ansi.Tests;

public sealed class AnsiDetectorTests
{
    [Test]
    [Arguments("foot", true)]
    [Arguments("foot-extra", true)]
    [Arguments("wezterm", true)]
    [Arguments("xterm-256color", true)]
    [Arguments("dumb", false)]
    [Arguments("unrelated-foot", false)]
    public async Task IsAnsiTerminal_TermValue_RecognizesSupportedTerminals(string term, bool expected)
    {
        await Assert.That(AnsiDetector.IsAnsiTerminal(term)).IsEqualTo(expected);
    }
}
