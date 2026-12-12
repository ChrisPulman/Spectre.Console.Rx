// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using TUnit.Assertions.Extensions;

namespace Tests;

/// <summary>Verifies plain text metadata and formatting properties.</summary>
public sealed class TextTests
{
    /// <summary>Text reports its logical lines and preserves configured alignment and overflow.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Properties_WithMultilineText_ReturnLogicalMetadata()
    {
        const int length = 3;
        const int lines = 2;
        var text = new Text("a\nb") { Justification = Justify.Center, Overflow = Overflow.Crop };
        await Assert.That(text.Length).IsEqualTo(length);
        await Assert.That(text.Lines).IsEqualTo(lines);
        await Assert.That(text.Justification).IsEqualTo(Justify.Center);
        await Assert.That(text.Overflow).IsEqualTo(Overflow.Crop);
        await Assert.That(Text.NewLine.Lines).IsEqualTo(lines);
    }
}
