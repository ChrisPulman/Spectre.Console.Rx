namespace Spectre.Console.Rx.Ansi.Tests;

public sealed class WindowsModeNegotiationTests
{
    [Test]
    [Arguments(4u, false, true, true, false, false)]
    [Arguments(4u, true, true, true, false, false)]
    [Arguments(1u, false, true, false, true, false)]
    [Arguments(1u, true, false, false, true, true)]
    [Arguments(1u, true, true, true, false, true)]
    public async Task Mode_Negotiation_Preserves_Flags_And_Only_Upgrades_When_Requested(
        uint mode, bool upgrade, bool setSucceeds, bool ansi, bool legacy, bool expectedWrite)
    {
        uint? written = null;
        var result = AnsiDetector.NegotiateWindowsMode(upgrade, () => mode,
            value => { written = value; return setSucceeds; },
            () => throw new InvalidOperationException("A valid console mode must not use TERM."));
        await Assert.That(result).IsEqualTo((ansi, legacy));
        await Assert.That(written.HasValue).IsEqualTo(expectedWrite);
        if (expectedWrite)
        {
            await Assert.That(written).IsEqualTo((uint?)(mode | 12u));
        }
    }

    [Test]
    [Arguments(true, false)]
    [Arguments(false, true)]
    public async Task Missing_Mode_Uses_Term_Without_Reporting_Unsupported_Term_As_Legacy(bool ansi, bool termLegacy)
    {
        var result = AnsiDetector.NegotiateWindowsMode(true, () => null,
            _ => throw new InvalidOperationException("Missing mode cannot be upgraded."), () => (ansi, termLegacy));
        await Assert.That(result).IsEqualTo((ansi, false));
    }

    [Test]
    public async Task Native_Failures_Return_Last_Known_Legacy_State()
    {
        var readFailure = AnsiDetector.NegotiateWindowsMode(true, () => throw new IOException(), _ => true, () => (true, false));
        var writeFailure = AnsiDetector.NegotiateWindowsMode(true, () => 0u, _ => throw new IOException(), () => (true, false));
        await Assert.That(readFailure).IsEqualTo((false, false));
        await Assert.That(writeFailure).IsEqualTo((false, true));
    }
}
