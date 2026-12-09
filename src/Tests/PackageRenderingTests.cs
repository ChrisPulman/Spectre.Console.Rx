// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Spectre.Console.Rx.Json;
using TUnit.Assertions.Extensions;

namespace Tests;

/// <summary>Tests that the console and its add-on packages render together.</summary>
public sealed class PackageRenderingTests
{
    /// <summary>Verifies that a package can load its embedded default Figlet font.</summary>
    /// <returns>A task representing the test.</returns>
    [Test]
    public async Task WriteFigletText_UsesEmbeddedDefaultFont()
    {
        using var console = new TestConsole();

        console.Write(new FigletText("Rx"));

        await Assert.That(console.Output).IsNotEmpty();
    }

    /// <summary>Verifies that the JSON add-on renders through the matching console package.</summary>
    /// <returns>A task representing the test.</returns>
    [Test]
    public async Task WriteJsonText_RendersMemberAndValue()
    {
        using var console = new TestConsole();

        console.Write(new JsonText("""{"ready":true}"""));

        await Assert.That(console.Output).Contains("\"ready\"");
        await Assert.That(console.Output).Contains("true");
    }
}
