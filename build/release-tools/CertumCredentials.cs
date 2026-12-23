// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;

namespace Spectre.Console.Rx.ReleaseTools;

/// <summary>Normalizes the Certum login secrets and describes them without revealing their values.</summary>
internal sealed class CertumCredentials
{
    /// <summary>The scheme and type of a TOTP enrollment URI.</summary>
    private const string TotpPrefix = "otpauth://totp/";

    /// <summary>Initializes a new instance of the <see cref="CertumCredentials"/> class.</summary>
    /// <param name="userId">The normalized SimplySign account.</param>
    /// <param name="otpUri">The normalized enrollment URI or shared secret.</param>
    /// <param name="summary">The description that is safe to log.</param>
    private CertumCredentials(string userId, string otpUri, string summary)
    {
        UserId = userId;
        OtpUri = otpUri;
        Summary = summary;
    }

    /// <summary>Gets the SimplySign account without surrounding whitespace.</summary>
    internal string UserId { get; }

    /// <summary>Gets the enrollment URI or shared secret without surrounding whitespace.</summary>
    internal string OtpUri { get; }

    /// <summary>Gets the TOTP settings and account comparison, without any secret values.</summary>
    internal string Summary { get; }

    /// <summary>Reads the login secrets.</summary>
    /// <param name="userId">The CERTUM_USER_ID value.</param>
    /// <param name="otpUri">The CERTUM_OTP_URI value.</param>
    /// <returns>The normalized credentials.</returns>
    /// <exception cref="InvalidOperationException">The enrollment URI is not a TOTP URI with a shared secret.</exception>
    internal static CertumCredentials Parse(string userId, string otpUri)
    {
        var user = userId.Trim();
        var otp = otpUri.Trim();
        if (!otp.Contains("://", StringComparison.Ordinal))
        {
            return new(user, otp, "CERTUM_OTP_URI is a bare shared secret; SafeSign uses SHA256, 6 digits, 30 seconds.");
        }

        if (!otp.StartsWith(TotpPrefix, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("CERTUM_OTP_URI must be an otpauth://totp/ URI or a bare shared secret.");
        }

        var queryStart = otp.IndexOf('?', StringComparison.Ordinal);
        var query = queryStart < 0 ? string.Empty : otp[(queryStart + 1)..];
        if (string.IsNullOrWhiteSpace(FindParameter(query, "secret")))
        {
            throw new InvalidOperationException("CERTUM_OTP_URI does not contain a secret parameter.");
        }

        var label = Uri.UnescapeDataString(queryStart < 0 ? otp[TotpPrefix.Length..] : otp[TotpPrefix.Length..queryStart]);
        var account = label[(label.LastIndexOf(':') + 1)..].Trim();
        var matches = account.Equals(user, StringComparison.OrdinalIgnoreCase) ? "matches" : "does not match";
        var algorithm = FindParameter(query, "algorithm") switch
        {
            null => "not specified (SafeSign uses SHA256)",
            var value when value.ToUpperInvariant() is "SHA1" or "SHA256" or "SHA512" => value.ToUpperInvariant(),
            _ => "unsupported",
        };
        var digits = DescribeNumber(FindParameter(query, "digits"), "6");
        var period = DescribeNumber(FindParameter(query, "period"), "30");
        return new(user, otp, $"CERTUM_OTP_URI algorithm: {algorithm}; digits: {digits}; period: {period}; its account label {matches} CERTUM_USER_ID.");
    }

    /// <summary>Finds an enrollment URI parameter.</summary>
    /// <param name="query">The query string.</param>
    /// <param name="name">The parameter name.</param>
    /// <returns>The decoded value, or null when the parameter is absent.</returns>
    private static string? FindParameter(string query, string name)
    {
        foreach (var pair in query.Split('&'))
        {
            var separator = pair.IndexOf('=', StringComparison.Ordinal);
            if (separator > 0 && pair.AsSpan(0, separator).Equals(name, StringComparison.OrdinalIgnoreCase))
            {
                return Uri.UnescapeDataString(pair[(separator + 1)..]);
            }
        }

        return null;
    }

    /// <summary>Describes a numeric setting without echoing malformed text.</summary>
    /// <param name="value">The configured value.</param>
    /// <param name="fallback">The SafeSign default.</param>
    /// <returns>The number, its default, or a marker for invalid text.</returns>
    private static string DescribeNumber(string? value, string fallback)
    {
        if (value is null)
        {
            return $"{fallback} (default)";
        }

        return byte.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out var number)
            ? number.ToString(CultureInfo.InvariantCulture)
            : "invalid";
    }
}
