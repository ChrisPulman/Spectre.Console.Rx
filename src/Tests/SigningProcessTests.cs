// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.ComponentModel;
using System.Diagnostics;
using TUnit.Assertions.Extensions;

namespace Tests;

/// <summary>Verifies signing preflight without credentials or contacting Certum.</summary>
public sealed class SigningProcessTests
{
    /// <summary>The maximum time allowed for signing preflight.</summary>
    private const int PreflightTimeoutSeconds = 30;

    /// <summary>The hexadecimal length of a SHA-256 fingerprint.</summary>
    private const int FingerprintLength = 64;

    /// <summary>The native error code for a missing executable.</summary>
    private const int FileNotFoundError = 2;

    /// <summary>Checks that preflight preserves the enrollment settings for SafeSign.</summary>
    /// <param name="otpUri">A synthetic enrollment URI or shared secret.</param>
    /// <returns>A task representing the test.</returns>
    [Test]
    [Arguments("otpauth://totp/Test?secret=AAAA")]
    [Arguments("otpauth://totp/Test?secret=AAAA&digits=8&period=60")]
    [Arguments("otpauth://totp/Test?secret=AAAA&algorithm=SHA1")]
    [Arguments("otpauth://totp/Test?secret=AAAA&algorithm=SHA256")]
    [Arguments("otpauth://totp/Test?secret=AAAA&algorithm=SHA512")]
    [Arguments("AAAA")]
    public async Task Preflight_PreservesOtpEnrollment(string otpUri)
    {
        var packages = Directory.CreateTempSubdirectory("spectre-sign-test-");
        try
        {
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(PreflightTimeoutSeconds));
            using var process = new Process { StartInfo = GetStartInfo(packages.FullName, otpUri) };
            try
            {
                await Assert.That(process.Start()).IsTrue();
            }
            catch (Win32Exception exception) when (exception.NativeErrorCode == FileNotFoundError)
            {
                Skip.Unless(false, "Requires PowerShell 7 (pwsh), as used by the Windows signing job.");
                return;
            }

            try
            {
                var output = process.StandardOutput.ReadToEndAsync(timeout.Token);
                var error = process.StandardError.ReadToEndAsync(timeout.Token);
#if NET11_0_OR_GREATER
                var exitStatus = await process.WaitForExitStatusAsync(timeout.Token);
                await Assert.That(exitStatus.Signal).IsNull();
                var exitCode = exitStatus.ExitCode;
#else
                await process.WaitForExitAsync(timeout.Token);
                var exitCode = process.ExitCode;
#endif
                await Assert.That(await error).IsEmpty();
                await Assert.That(exitCode).IsEqualTo(0);
                await Assert.That((await output).Trim()).IsEqualTo(otpUri);
            }
            finally
            {
                if (!process.HasExited)
                {
                    process.Kill(entireProcessTree: true);
                }
            }
        }
        finally
        {
            packages.Delete();
        }
    }

    /// <summary>Configures isolated signing preflight with synthetic credentials.</summary>
    /// <param name="packageDirectory">The empty package directory.</param>
    /// <param name="otpUri">The enrollment settings to preserve.</param>
    /// <returns>The PowerShell process configuration.</returns>
    private static ProcessStartInfo GetStartInfo(string packageDirectory, string otpUri)
    {
        var startInfo = new ProcessStartInfo { FileName = "pwsh", UseShellExecute = false, RedirectStandardOutput = true, RedirectStandardError = true };
        startInfo.ArgumentList.Add("-NoProfile");
        startInfo.ArgumentList.Add("-NonInteractive");
        startInfo.ArgumentList.Add("-Command");
        startInfo.ArgumentList.Add("""
            try {
                & $env:SIGNING_SCRIPT -PackageDirectory $env:PACKAGE_DIRECTORY -PackageVersion '1.0.0'
                throw 'Expected empty-package preflight to fail.'
            }
            catch {
                if ($_.Exception.Message -notlike 'No NuGet packages found in *') {
                    throw
                }
            }
            Write-Output $env:CERTUM_OTP_URI
            """);
        startInfo.Environment["SIGNING_SCRIPT"] = Path.Combine(AppContext.BaseDirectory, "Sign-NuGetPackages.ps1");
        startInfo.Environment["PACKAGE_DIRECTORY"] = packageDirectory;
        startInfo.Environment["CERTUM_USER_ID"] = "test@example.invalid";
        startInfo.Environment["CERTUM_OTP_URI"] = otpUri;
        startInfo.Environment["CERTUM_CERT_FINGERPRINT"] = new('A', FingerprintLength);
        startInfo.Environment["GITHUB_ACTIONS"] = "false";
        return startInfo;
    }
}
