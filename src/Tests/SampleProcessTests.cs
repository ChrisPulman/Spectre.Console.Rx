// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Reflection;
using System.Text.RegularExpressions;
using TUnit.Assertions.Extensions;

namespace Tests;

/// <summary>Verifies that each example can run its workflow and exit with redirected console streams.</summary>
public sealed partial class SampleProcessTests
{
    /// <summary>The maximum time allowed for a sample process to exit and close its streams.</summary>
    private const int SampleTimeoutSeconds = 30;

    /// <summary>Runs an example and checks the workflow output and exit status.</summary>
    /// <param name="sample">The sample project name.</param>
    /// <param name="smokeTest">Whether to pass the smoke mode argument.</param>
    /// <param name="expectedOutput">Output from the workflow that must appear before exit.</param>
    /// <returns>A task representing the test.</returns>
    [Test]
    [Arguments("BenchmarkSuite1", true, "BenchmarkSuite1 initialized.")]
    [Arguments("CombinedExample", true, "Combined demo complete")]
    [Arguments("LiveExample", true, "Star Wars Movies")]
    [Arguments("LiveTableExample", true, "Exchange rate")]
    [Arguments("ProgressExample", true, "Done!")]
    [Arguments("ProgressThreadExample", true, "Done!")]
    [Arguments("ReactiveUIConsoleExample", true, "Welcome, demo [user]")]
    [Arguments("StatusExample", true, "Cruising at Warp 9.8")]
    [Arguments("UsingSpectreConsole", true, "STUDENTS")]
    [Arguments("ReactiveUIConsoleExample", false, "requires an interactive terminal")]
    [Arguments("UsingSpectreConsole", false, "STUDENTS")]
    public async Task Run_WithRedirectedConsole_ExitsSuccessfully(string sample, bool smokeTest, string expectedOutput)
    {
        var assemblyPath = GetSampleAssemblyPath(sample);
        await Assert.That(File.Exists(assemblyPath)).IsTrue();

        var startInfo = new ProcessStartInfo
        {
            FileName = Environment.GetEnvironmentVariable("DOTNET_HOST_PATH") ?? "dotnet",
            WorkingDirectory = Path.GetDirectoryName(assemblyPath),
            UseShellExecute = false,
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
        };
        startInfo.ArgumentList.Add(assemblyPath);
        if (smokeTest)
        {
            startInfo.ArgumentList.Add("--smoke-test");
        }

        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(SampleTimeoutSeconds));
        using var process = new Process { StartInfo = startInfo };
        await Assert.That(process.Start()).IsTrue();

        try
        {
            process.StandardInput.Close();
            var standardOutput = process.StandardOutput.ReadToEndAsync(timeout.Token);
            var standardError = process.StandardError.ReadToEndAsync(timeout.Token);
#if NET11_0_OR_GREATER
            var exitStatus = await process.WaitForExitStatusAsync(timeout.Token);
            await Assert.That(exitStatus.Signal).IsNull();
            var exitCode = exitStatus.ExitCode;
#else
            await process.WaitForExitAsync(timeout.Token);
            var exitCode = process.ExitCode;
#endif

            await Assert.That(await standardError).IsEmpty();
            await Assert.That(exitCode).IsEqualTo(0);
            var output = AnsiControlSequence().Replace(await standardOutput, string.Empty);
            await Assert.That(output).Contains(expectedOutput);
            if (smokeTest)
            {
                await Assert.That(output).Contains($"{sample} initialized.");
            }
        }
        finally
        {
            if (!process.HasExited)
            {
                process.Kill(entireProcessTree: true);
            }
        }
    }

    /// <summary>Checks that terminal formatting does not obscure sample output.</summary>
    /// <param name="output">The captured console output.</param>
    /// <param name="expected">The visible output.</param>
    /// <returns>A task representing the test.</returns>
    [Test]
    [Arguments("Welcome, demo [user]", "Welcome, demo [user]")]
    [Arguments("\u001b[2JWelcome, \u001b[38;5;11mdemo [user]\u001b[0m", "Welcome, demo [user]")]
    [Arguments("\u001b[?25lDone!\u001b[?25h", "Done!")]
    public async Task StripAnsiControlSequences_PreservesVisibleText(string output, string expected) =>
        await Assert.That(AnsiControlSequence().Replace(output, string.Empty)).IsEqualTo(expected);

    /// <summary>Matches ANSI control sequences in captured sample output.</summary>
    /// <returns>The control sequence matcher.</returns>
    [GeneratedRegex(@"\x1B\[[0-?]*[ -/]*[@-~]", RegexOptions.None, 1000)]
    private static partial Regex AnsiControlSequence();

    /// <summary>Finds the executable produced by the sample project reference.</summary>
    /// <param name="sample">The sample project name.</param>
    /// <returns>The absolute path to the sample assembly.</returns>
    /// <exception cref="InvalidOperationException">The sample path is missing from the test assembly.</exception>
    private static string GetSampleAssemblyPath(string sample)
    {
        foreach (var metadata in typeof(SampleProcessTests).Assembly.GetCustomAttributes<AssemblyMetadataAttribute>())
        {
            if (string.Equals(metadata.Key, sample, StringComparison.Ordinal) && metadata.Value is { } path)
            {
                return path;
            }
        }

        throw new InvalidOperationException($"The build did not provide an executable path for {sample}.");
    }
}
