// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO.Compression;
using Spectre.Console.Rx.ReleaseTools;
using TUnit.Assertions.Extensions;

namespace Tests;

/// <summary>Checks package layout without signing credentials.</summary>
public sealed class PackageLayoutTests
{
    /// <summary>The main runtime package ID.</summary>
    private const string RuntimeId = "Rx.Spectre.Console";

    /// <summary>The source generator package ID.</summary>
    private const string GeneratorId = "Rx.Spectre.Console.SourceGenerator";

    /// <summary>The version of the test packages.</summary>
    private const string ReleaseVersion = "3.0.0";

    /// <summary>The library folder for the test runtime package.</summary>
    private const string RuntimeFolder = "lib/net11.0";

    /// <summary>The analyzer folder for the source generator package.</summary>
    private const string AnalyzerFolder = "analyzers/dotnet/cs";

    /// <summary>Accepts the runtime and analyzer package layouts.</summary>
    /// <param name="id">The package ID.</param>
    /// <param name="folder">The folder containing the package assembly.</param>
    /// <returns>A task representing the test.</returns>
    [Test]
    [Arguments(RuntimeId, RuntimeFolder)]
    [Arguments(GeneratorId, AnalyzerFolder)]
    public async Task InspectAsync_AcceptsReleaseLayout(string id, string folder)
    {
        var directory = Directory.CreateTempSubdirectory("spectre-layout-tests-");
        try
        {
            var path = await CreatePackageAsync(directory.FullName, id, ReleaseVersion, folder, string.Empty, includeDependency: id == GeneratorId);
            var hash = await PackageLayout.InspectAsync(path, ReleaseVersion);
            if (id == GeneratorId)
            {
                await Assert.That(hash).IsNotNull();
            }
            else
            {
                await Assert.That(hash).IsNull();
            }
        }
        finally
        {
            directory.Delete(recursive: true);
        }
    }

    /// <summary>Rejects archives with incorrect metadata or misplaced binaries.</summary>
    /// <param name="id">The package ID.</param>
    /// <param name="manifestVersion">The version declared in the manifest.</param>
    /// <param name="folder">The folder containing the package assembly.</param>
    /// <param name="dependency">The dependency metadata.</param>
    /// <param name="errorMessage">The expected diagnostic text.</param>
    /// <returns>A task representing the test.</returns>
    [Test]
    [Arguments(RuntimeId, "2.0.7", RuntimeFolder, "", "NuGet identity does not match")]
    [Arguments(RuntimeId, ReleaseVersion, AnalyzerFolder, "", "Unexpected binary")]
    [Arguments(RuntimeId, ReleaseVersion, RuntimeFolder, """<dependency id="Rx.Spectre.Console.SourceGenerator" version="3.0.0" />""", "Unexpected runtime dependency")]
    [Arguments(RuntimeId, ReleaseVersion, RuntimeFolder, """<dependency id="Spectre.Console.Rx.Ansi" version="3.0.0" />""", "Unexpected legacy package dependency")]
    [Arguments(GeneratorId, ReleaseVersion, AnalyzerFolder, "", "Required assemblies are missing")]
    public async Task InspectAsync_RejectsInvalidReleaseLayout(string id, string manifestVersion, string folder, string dependency, string errorMessage)
    {
        var directory = Directory.CreateTempSubdirectory("spectre-layout-tests-");
        try
        {
            var path = await CreatePackageAsync(directory.FullName, id, manifestVersion, folder, dependency, includeDependency: false);
            var error = await Assert.That(() => PackageLayout.InspectAsync(path, ReleaseVersion)).Throws<InvalidOperationException>();
            await Assert.That(error?.Message ?? string.Empty).Contains(errorMessage);
        }
        finally
        {
            directory.Delete(recursive: true);
        }
    }

    /// <summary>Writes a minimal package archive for a layout test.</summary>
    /// <param name="directory">The temporary output folder.</param>
    /// <param name="id">The package ID.</param>
    /// <param name="manifestVersion">The version declared in the manifest.</param>
    /// <param name="folder">The assembly folder.</param>
    /// <param name="dependency">The dependency metadata.</param>
    /// <param name="includeDependency">Whether to include the generator's bundled dependency.</param>
    /// <returns>The path to the test package.</returns>
    private static async Task<string> CreatePackageAsync(string directory, string id, string manifestVersion, string folder, string dependency, bool includeDependency)
    {
        var path = Path.Combine(directory, $"{id}.{ReleaseVersion}.nupkg");
        await using var archive = await ZipFile.OpenAsync(path, ZipArchiveMode.Create);
        var manifest = archive.CreateEntry($"{id}.nuspec");
        await using (var writer = new StreamWriter(await manifest.OpenAsync()))
        {
            await writer.WriteAsync($"""
                <package xmlns="http://schemas.microsoft.com/packaging/2013/05/nuspec.xsd">
                  <metadata>
                    <id>{id}</id>
                    <version>{manifestVersion}</version>
                    <dependencies>{dependency}</dependencies>
                  </metadata>
                </package>
                """);
        }

        _ = archive.CreateEntry($"{folder}/Spectre.Console.Rx{id["Rx.Spectre.Console".Length..]}.dll");
        if (includeDependency)
        {
            _ = archive.CreateEntry($"{AnalyzerFolder}/System.Text.Json.dll");
        }

        return path;
    }
}
