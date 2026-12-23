// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Spectre.Console.Rx.ReleaseTools;
using TUnit.Assertions.Extensions;

namespace Tests;

/// <summary>Checks the release login secrets are normalized and described safely.</summary>
public sealed class CertumCredentialsTests
{
    /// <summary>The test account.</summary>
    private const string User = "release@example.com";

    /// <summary>A placeholder shared secret.</summary>
    private const string Seed = "GEZDGNBVGY3TQOJQ";

    /// <summary>An enrollment URI that leaves the algorithm unspecified.</summary>
    private const string EnrollmentUri = $"otpauth://totp/Certum:{User}?secret={Seed}";

    /// <summary>Removes line breaks pasted with the secrets.</summary>
    /// <returns>A task representing the test.</returns>
    [Test]
    public async Task Parse_TrimsSurroundingWhitespace()
    {
        var credentials = CertumCredentials.Parse($" {User}\r\n", $"{EnrollmentUri}\n");

        await Assert.That(credentials.UserId).IsEqualTo(User);
        await Assert.That(credentials.OtpUri).IsEqualTo(EnrollmentUri);
    }

    /// <summary>Reports the TOTP settings without the account or shared secret.</summary>
    /// <param name="otpUri">The enrollment URI or shared secret.</param>
    /// <param name="user">The configured account.</param>
    /// <param name="expected">The expected diagnostic text.</param>
    /// <returns>A task representing the test.</returns>
    [Test]
    [Arguments(EnrollmentUri, User, "algorithm: not specified")]
    [Arguments($"{EnrollmentUri}&algorithm=sha1&digits=8", User, "algorithm: SHA1; digits: 8; period: 30 (default)")]
    [Arguments($"{EnrollmentUri}&algorithm={Seed}", User, "algorithm: unsupported")]
    [Arguments($"{EnrollmentUri}&digits={Seed}", User, "digits: invalid")]
    [Arguments(EnrollmentUri, User, "label matches")]
    [Arguments($"otpauth://totp/release%40example.com?secret={Seed}", User, "label matches")]
    [Arguments(EnrollmentUri, "other@example.com", "label does not match")]
    [Arguments(Seed, User, "bare shared secret")]
    public async Task Parse_DescribesSettingsWithoutSecrets(string otpUri, string user, string expected)
    {
        var summary = CertumCredentials.Parse(user, otpUri).Summary;

        await Assert.That(summary).Contains(expected);
        await Assert.That(summary).DoesNotContain(Seed);
        await Assert.That(summary).DoesNotContain(user);
    }

    /// <summary>Rejects unusable enrollment URIs before contacting Certum.</summary>
    /// <param name="otpUri">The invalid enrollment URI.</param>
    /// <param name="expected">The expected diagnostic text.</param>
    /// <returns>A task representing the test.</returns>
    [Test]
    [Arguments("otpauth://hotp/Certum?secret=GEZDGNBVGY3TQOJQ", "must be an otpauth://totp/ URI")]
    [Arguments("otpauth://totp/Certum?algorithm=SHA1", "does not contain a secret parameter")]
    public async Task Parse_RejectsUnusableUri(string otpUri, string expected)
    {
        var error = await Assert.That(() => CertumCredentials.Parse(User, otpUri)).Throws<InvalidOperationException>();

        await Assert.That(error?.Message ?? string.Empty).Contains(expected);
    }
}
