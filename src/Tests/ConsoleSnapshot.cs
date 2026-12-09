// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace Tests;

/// <summary>Compares captured console output with the checked-in text snapshots.</summary>
internal static class ConsoleSnapshot
{
    /// <summary>Checks the output against the snapshot for the calling test.</summary>
    /// <typeparam name="TTest">The test class that owns the snapshot.</typeparam>
    /// <param name="output">The captured console output.</param>
    /// <param name="testName">The name of the calling test.</param>
    /// <returns>A task representing the snapshot comparison.</returns>
    internal static async Task AssertMatchesAsync<TTest>(string output, [CallerMemberName] string testName = "")
    {
        var path = Path.Combine(AppContext.BaseDirectory, $"{typeof(TTest).Name}.{testName}.verified.txt");
        var expected = await File.ReadAllTextAsync(path);
        var actual = output.ReplaceLineEndings("\n");
        if (!actual.EndsWith('\n'))
        {
            actual += "\n";
        }

        await Assert.That(actual).IsEqualTo(expected.ReplaceLineEndings("\n"));
    }
}
