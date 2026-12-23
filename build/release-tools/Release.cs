#!/usr/bin/env dotnet
#:package System.Security.Cryptography.Pkcs
#:include CertumCredentials.cs
#:include PackageLayout.cs

using System.Buffers.Binary;
using System.Diagnostics;
using System.Globalization;
using System.IO.Compression;
using System.Reflection.PortableExecutable;
using System.Security.Cryptography;
using System.Security.Cryptography.Pkcs;
using Spectre.Console.Rx.ReleaseTools;
using static ReleaseProcess;

try
{
    switch (args)
    {
        case ["version", var bump, var channel, var floor]:
            Console.WriteLine(await ReleaseVersion.ResolveAsync(bump, channel, floor));
            break;
        case ["verify-layout", var directory, var version]:
            var packages = FindPackages(directory);
            foreach (var package in packages)
            {
                await PackageLayout.InspectAsync(package, version);
            }

            Console.WriteLine($"Verified the layout and identity of {packages.Length} unsigned NuGet packages.");
            break;
        case ["sign", var directory, var version, var safeSign]:
            await PackageSigning.SignAsync(directory, version, safeSign);
            break;
        default:
            throw new InvalidOperationException(
                "Expected version <bump> <channel> <floor>, verify-layout <directory> <version>, or sign <directory> <version> <safesign>.");
    }

    return 0;
}
catch (Exception exception)
{
    await Console.Error.WriteLineAsync(exception.Message);
    return 1;
}

internal static class ReleaseVersion
{
    internal static async Task<string> ResolveAsync(string bump, string channel, string floor)
    {
        if (!Version.TryParse(floor, out var minimum) || minimum.Build >= 0 || minimum.ToString(2) != floor)
        {
            throw new InvalidOperationException("The MinVer release floor must use Major.Minor format.");
        }

        var tags = (await RunAsync("git", ["tag", "--list"])).Split('\n', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        var latest = new Version(0, 0, 0);
        foreach (var tag in tags)
        {
            if (Version.TryParse(tag, out var stable) && stable.Build >= 0 && stable.ToString(3) == tag && stable > latest)
            {
                latest = stable;
            }
        }

        var baseline = new Version(minimum.Major, minimum.Minor, 0);
        var next = bump switch
        {
            "major" => new Version(latest.Major + 1, 0, 0),
            "minor" => new Version(latest.Major, latest.Minor + 1, 0),
            "patch" => new Version(latest.Major, latest.Minor, latest.Build + 1),
            _ => throw new InvalidOperationException("The release level must be major, minor, or patch."),
        };

        var version = (next < baseline ? baseline : next).ToString(3);
        if (channel is "alpha" or "beta" or "rc")
        {
            var prefix = $"{version}-{channel}.";
            var highest = 0;
            foreach (var tag in tags)
            {
                if (tag.StartsWith(prefix, StringComparison.Ordinal) &&
                    int.TryParse(tag.AsSpan(prefix.Length), NumberStyles.None, CultureInfo.InvariantCulture, out var sequence) &&
                    tag == prefix + sequence.ToString(CultureInfo.InvariantCulture))
                {
                    highest = Math.Max(highest, sequence);
                }
            }

            version = prefix + checked(highest + 1).ToString(CultureInfo.InvariantCulture);
        }
        else if (channel != "none")
        {
            throw new InvalidOperationException("The release channel must be none, alpha, beta, or rc.");
        }

        if (tags.Contains(version, StringComparer.Ordinal))
        {
            throw new InvalidOperationException($"Release tag {version} already exists.");
        }

        return version;
    }
}

internal static class PackageSigning
{
    internal static async Task SignAsync(string directory, string version, string safeSign)
    {
        var credentials = CertumCredentials.Parse(RequireVariable("CERTUM_USER_ID"), RequireVariable("CERTUM_OTP_URI"));
        var fingerprint = string.Concat(RequireVariable("CERTUM_CERT_FINGERPRINT")
            .Where(character => !char.IsWhiteSpace(character) && character != ':')).ToUpperInvariant();
        if (fingerprint.Length != 64 || !fingerprint.All(Uri.IsHexDigit))
        {
            throw new InvalidOperationException("CERTUM_CERT_FINGERPRINT must be a SHA-256 certificate fingerprint.");
        }

        if (Environment.GetEnvironmentVariable("GITHUB_ACTIONS") == "true")
        {
            Console.WriteLine($"::add-mask::{fingerprint}");
            Console.WriteLine($"::add-mask::{credentials.UserId}");
            Console.WriteLine($"::add-mask::{credentials.OtpUri}");
        }

        Console.WriteLine(credentials.Summary);
        var packages = FindPackages(directory);
        var signTool = FindSignTool();
        var scratch = Directory.CreateTempSubdirectory("spectre-sign-");
        try
        {
            var dependencyHashes = new Dictionary<string, string?>(StringComparer.Ordinal);
            foreach (var package in packages)
            {
                dependencyHashes.Add(package, await PackageLayout.InspectAsync(package, version, verifySignature:
                    (entry, owned) => VerifyBinaryAsync(entry, owned, signTool, scratch.FullName, signer: null)));
            }

            // SafeSign signs unsigned PE entries before signing the containing archive.
            // Pass the account explicitly: SafeSign reads a "username" variable before CERTUM_USER_ID,
            // and on Windows that matches USERNAME, so it would log in as the runner account.
            var output = await RunAsync(safeSign, ["sign", .. packages, "--provider", "certum", "--hash", "SHA256",
                "--timestamp-url", "http://time.certum.pl", "--provider-option", $"email={credentials.UserId}"],
                new()
                {
                    ["CERTUM_OTP_URI"] = credentials.OtpUri,
                    ["CERTUM_CERT_FINGERPRINT"] = fingerprint,
                });
            Console.Write(output);

            foreach (var package in packages)
            {
                var dependencyHash = await PackageLayout.InspectAsync(package, version, signed: true,
                    (entry, owned) => VerifyBinaryAsync(entry, owned, signTool, scratch.FullName, fingerprint));
                if (dependencyHash != dependencyHashes[package])
                {
                    throw new InvalidOperationException($"The third-party binary changed in {Path.GetFileName(package)}.");
                }

                var verification = await RunAsync("dotnet", ["nuget", "verify", package, "--all",
                    "--certificate-fingerprint", fingerprint, "--verbosity", "detailed"]);
                Console.Write(verification);
                if (verification.Contains("NU3027", StringComparison.Ordinal) || verification.Contains("NU3028", StringComparison.Ordinal))
                {
                    throw new InvalidOperationException($"NuGet timestamp verification failed for {Path.GetFileName(package)}.");
                }
            }
        }
        finally
        {
            scratch.Delete(recursive: true);
        }
    }

    static async Task VerifyBinaryAsync(ZipArchiveEntry entry, bool owned, string signTool, string scratch, string? signer)
    {
        var extracted = Path.Combine(scratch, $"{Guid.NewGuid():N}{Path.GetExtension(entry.Name)}");
        try
        {
            await entry.ExtractToFileAsync(extracted);
            _ = await RunAsync(signTool, owned ? ["verify", "/pa", "/tw", extracted] : ["verify", "/pa", extracted]);
            if (owned)
            {
                VerifySigner(extracted, signer!, entry.FullName);
            }
        }
        finally
        {
            File.Delete(extracted);
        }
    }

    static void VerifySigner(string file, string expected, string description)
    {
        using var stream = File.OpenRead(file);
        using var pe = new PEReader(stream, PEStreamOptions.LeaveOpen);
        var table = pe.PEHeaders.PEHeader?.CertificateTableDirectory ?? default;
        if (table.RelativeVirtualAddress <= 0 || table.Size <= 8)
        {
            throw new InvalidOperationException($"Missing Authenticode signature on {description}.");
        }

        stream.Position = table.RelativeVirtualAddress;
        Span<byte> header = stackalloc byte[8];
        stream.ReadExactly(header);
        var size = BinaryPrimitives.ReadInt32LittleEndian(header);
        var type = BinaryPrimitives.ReadUInt16LittleEndian(header[6..]);
        if (size <= header.Length || size > table.Size || size - header.Length > stream.Length - stream.Position || type != 2)
        {
            throw new InvalidOperationException($"Invalid Authenticode certificate table on {description}.");
        }

        var signature = new byte[size - header.Length];
        stream.ReadExactly(signature);
        var cms = new SignedCms();
        cms.Decode(signature);
        var certificate = cms.SignerInfos.Count == 1 ? cms.SignerInfos[0].Certificate : null;
        using (certificate)
        {
            if (certificate?.GetCertHashString(HashAlgorithmName.SHA256) != expected)
            {
                throw new InvalidOperationException($"Unexpected Authenticode signer on {description}.");
            }
        }
    }

    static string FindSignTool()
    {
        var sdk = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), "Windows Kits", "10", "bin");
        return Directory.EnumerateDirectories(sdk)
            .Select(path => (Path: path, Version: Version.TryParse(Path.GetFileName(path), out var version) ? version : null))
            .Where(item => item.Version is not null)
            .OrderByDescending(item => item.Version)
            .Select(item => Path.Combine(item.Path, "x64", "signtool.exe"))
            .FirstOrDefault(File.Exists) ?? throw new InvalidOperationException("SignTool was not found in the Windows SDK.");
    }

    static string RequireVariable(string name) =>
        Environment.GetEnvironmentVariable(name) is { } value && !string.IsNullOrWhiteSpace(value)
            ? value
            : throw new InvalidOperationException($"Missing {name} in the release signing environment.");
}

internal static class ReleaseProcess
{
    internal static string[] FindPackages(string directory)
    {
        var packages = Directory.GetFiles(Path.GetFullPath(directory), "*.nupkg").Order(StringComparer.Ordinal).ToArray();
        return packages.Length > 0 ? packages : throw new InvalidOperationException($"No NuGet packages found in {directory}.");
    }

    internal static async Task<string> RunAsync(string executable, string[] arguments, Dictionary<string, string>? environment = null)
    {
        var info = new ProcessStartInfo(executable)
        {
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
        };
        foreach (var argument in arguments)
        {
            info.ArgumentList.Add(argument);
        }

        foreach (var (name, value) in environment ?? [])
        {
            info.Environment[name] = value;
        }

        using var process = Process.Start(info) ?? throw new InvalidOperationException($"Could not start {executable}.");
        var standardOutput = process.StandardOutput.ReadToEndAsync();
        var standardError = process.StandardError.ReadToEndAsync();
        await process.WaitForExitAsync();
        var output = await standardOutput + await standardError;
        if (process.ExitCode != 0)
        {
            throw new InvalidOperationException($"{Path.GetFileName(executable)} exited with code {process.ExitCode}.\n{output}");
        }

        return output;
    }
}
