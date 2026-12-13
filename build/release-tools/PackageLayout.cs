// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO.Compression;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace Spectre.Console.Rx.ReleaseTools;

/// <summary>Validates package manifests and assemblies before and after signing.</summary>
internal static partial class PackageLayout
{
    /// <summary>The ID of the analyzer-only package.</summary>
    private const string GeneratorId = "Spectre.Console.Rx.SourceGenerator";

    /// <summary>The archive folder for source generator assemblies.</summary>
    private const string AnalyzerPath = "analyzers/dotnet/cs/";

    /// <summary>Checks package layout and optionally verifies its assembly signatures.</summary>
    /// <param name="path">The package archive.</param>
    /// <param name="version">The expected NuGet version.</param>
    /// <param name="signed">Whether the package must contain a NuGet signature.</param>
    /// <param name="verifySignature">The verifier for owned assemblies and the bundled dependency.</param>
    /// <returns>The SHA-256 hash of the bundled dependency, when present.</returns>
    /// <exception cref="InvalidOperationException">The archive has an unexpected NuGet signature or layout.</exception>
    internal static async Task<string?> InspectAsync(string path, string version, bool signed = false, Func<ZipArchiveEntry, bool, Task>? verifySignature = null)
    {
        var name = Path.GetFileName(path);
        var id = ReadPackageId(name, version);
        await using var archive = await ZipFile.OpenReadAsync(path);
        await CheckManifestAsync(archive, id, version, name);

        var hasSignature = archive.GetEntry(".signature.p7s") is not null;
        if (hasSignature != signed)
        {
            throw new InvalidOperationException($"Unexpected NuGet signature state in {name}.");
        }

        string? dependencyHash = null;
        foreach (var (entry, owned) in ReadBinaries(archive, id, name))
        {
            if (!owned)
            {
                await using var stream = await entry.OpenAsync();
                dependencyHash = Convert.ToHexString(await SHA256.HashDataAsync(stream));
            }

            if (verifySignature is not null && (!owned || signed))
            {
                await verifySignature(entry, owned);
            }
        }

        return dependencyHash;
    }

    /// <summary>Extracts the package ID from the expected filename.</summary>
    /// <param name="name">The archive filename.</param>
    /// <param name="version">The expected NuGet version.</param>
    /// <returns>The package ID.</returns>
    /// <exception cref="InvalidOperationException">The filename does not match an expected package ID and version.</exception>
    private static string ReadPackageId(string name, string version)
    {
        var suffix = $".{version}.nupkg";
        if (!name.EndsWith(suffix, StringComparison.Ordinal)
            || !PackageIdPattern().IsMatch(name[..^suffix.Length]))
        {
            throw new InvalidOperationException($"Unexpected package filename for version {version}: {name}.");
        }

        return name[..^suffix.Length];
    }

    /// <summary>Checks the manifest identity and excludes generator runtime dependencies.</summary>
    /// <param name="archive">The package archive.</param>
    /// <param name="id">The expected package ID.</param>
    /// <param name="version">The expected NuGet version.</param>
    /// <param name="name">The archive filename.</param>
    /// <returns>A task representing the validation.</returns>
    /// <exception cref="InvalidOperationException">The manifest is missing or declares an invalid identity or dependency.</exception>
    private static async Task CheckManifestAsync(ZipArchive archive, string id, string version, string name)
    {
        var manifest = archive.GetEntry($"{id}.nuspec") ?? throw new InvalidOperationException($"Missing {id}.nuspec in {name}.");
        await using var manifestStream = await manifest.OpenAsync();
        var document = await XDocument.LoadAsync(manifestStream, LoadOptions.None, CancellationToken.None);
        var root = document.Root;
        var metadata = root?.Element(root.Name.Namespace + "metadata");
        if (metadata is null
            || (string?)metadata.Element(metadata.Name.Namespace + nameof(id)) != id
            || (string?)metadata.Element(metadata.Name.Namespace + nameof(version)) != version)
        {
            throw new InvalidOperationException($"NuGet identity does not match the filename of {name}.");
        }

        foreach (var dependency in metadata.Descendants(metadata.Name.Namespace + "dependency"))
        {
            if (string.Equals((string?)dependency.Attribute(nameof(id)), GeneratorId, StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException($"Unexpected runtime dependency on the source generator in {name}.");
            }
        }
    }

    /// <summary>Checks the packaged binaries and identifies the owned assemblies.</summary>
    /// <param name="archive">The package archive.</param>
    /// <param name="id">The expected package ID.</param>
    /// <param name="name">The archive filename.</param>
    /// <returns>The validated entries and their ownership.</returns>
    /// <exception cref="InvalidOperationException">The package contains an unexpected binary or lacks a required assembly.</exception>
    private static List<(ZipArchiveEntry Entry, bool Owned)> ReadBinaries(ZipArchive archive, string id, string name)
    {
        var isGenerator = id == GeneratorId;
        var hasOwnedBinary = false;
        var hasDependency = false;
        var entries = new List<(ZipArchiveEntry, bool)>();
        var binaryPaths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var entry in archive.Entries)
        {
            if (!IsBinary(entry))
            {
                continue;
            }

            var owned = IsOwnedBinary(entry, id, isGenerator);
            var dependency = isGenerator && entry.FullName == $"{AnalyzerPath}System.Text.Json.dll";
            if (!(owned || dependency) || !binaryPaths.Add(entry.FullName))
            {
                throw new InvalidOperationException($"Unexpected binary {entry.FullName} in {name}.");
            }

            hasOwnedBinary |= owned;
            hasDependency |= dependency;
            entries.Add((entry, owned));
        }

        if (!hasOwnedBinary || (isGenerator && !hasDependency))
        {
            throw new InvalidOperationException($"Required assemblies are missing from {name}.");
        }

        return entries;
    }

    /// <summary>Identifies DLLs and executables that could be signed.</summary>
    /// <param name="entry">The package entry.</param>
    /// <returns>Whether the entry is a binary.</returns>
    private static bool IsBinary(ZipArchiveEntry entry)
    {
        var extension = Path.GetExtension(entry.Name);
        return extension.Equals(".dll", StringComparison.OrdinalIgnoreCase)
            || extension.Equals(".exe", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>Checks whether a binary belongs to the package and is in its designated folder.</summary>
    /// <param name="entry">The package entry.</param>
    /// <param name="id">The package ID.</param>
    /// <param name="isGenerator">Whether the package contains the source generator.</param>
    /// <returns>Whether the entry is an owned binary.</returns>
    private static bool IsOwnedBinary(ZipArchiveEntry entry, string id, bool isGenerator) =>
        entry.Name == $"{id}.dll" && (isGenerator
            ? entry.FullName == $"{AnalyzerPath}{id}.dll"
            : RuntimePathPattern().IsMatch(entry.FullName));

    /// <summary>Matches supported package IDs.</summary>
    /// <returns>The package ID pattern.</returns>
    [GeneratedRegex(@"\ASpectre\.Console\.Rx(?:\.[A-Za-z]+)*\z", RegexOptions.CultureInvariant)]
    private static partial Regex PackageIdPattern();

    /// <summary>Matches runtime assembly paths.</summary>
    /// <returns>The runtime path pattern.</returns>
    [GeneratedRegex(@"\Alib/[^/]+/[^/]+\z", RegexOptions.CultureInvariant)]
    private static partial Regex RuntimePathPattern();
}
