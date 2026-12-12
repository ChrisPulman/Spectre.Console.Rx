// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using TUnit.Assertions.Extensions;

namespace Tests;

/// <summary>Verifies headings, footers, captions, and table presentation switches.</summary>
public sealed class TableTests
{
    /// <summary>Configured titles, footers, and multiline cells render with different border policies.</summary>
    /// <param name="unicode">Whether Unicode borders are available.</param>
    /// <param name="borders">Whether table borders are visible.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(true, true)]
    [Arguments(false, true)]
    [Arguments(true, false)]
    public async Task Render_WithTitlesAndFooters_PreservesText(bool unicode, bool borders)
    {
        const int width = 40;
        const int columnWidth = 12;
        const int span = 2;
        using var console = new TestConsole();
        console.Profile.Width = width;
        console.Profile.Capabilities.Unicode = unicode;
        var first = new TableColumn("initial").Header("First").Footer("footer");
        var second = new TableColumn(new Text("initial")).Header(new Text("Second")).Footer(new Text("ending"));
        first.Width = columnWidth;
        second.NoWrap = true;
        second.Alignment = Justify.Right;
        var table = new Table().AddColumns(first, second).Width(width).ShowHeaders().ShowFooters().ShowRowSeparators();
        table.Border = borders ? TableBorder.Square : TableBorder.None;
        _ = table.Title("heading", Color.Red).Caption("caption", Color.Blue);
        _ = table.AddRow("first\nsecond", "value").AddRow(new TableCell("combined").Span(span));
        console.Write(table);
        await Assert.That(console.Output).Contains("heading");
        await Assert.That(console.Output).Contains("footer");
        await Assert.That(console.Output).Contains("caption");
        _ = table.HideHeaders().HideFooters().HideRowSeparators().Width(null);
        _ = table.Title(new TableTitle("replacement").SetStyle("red")).Caption(new TableTitle("bottom").SetStyle((Style?)null));
        console.Clear();
        console.Write(table);
        await Assert.That(console.Output).Contains("replacement");
        await Assert.That(table.ShowHeaders).IsFalse();
        await Assert.That(table.ShowFooters).IsFalse();
        await Assert.That(table.ShowRowSeparators).IsFalse();
        await Assert.That(() => first.Header = new TableCell("bad").Span(span)).Throws<InvalidOperationException>();
        await Assert.That(() => first.Footer = new TableCell("bad").Span(span)).Throws<InvalidOperationException>();
        await Assert.That(static () => new TableTitle(null!)).Throws<ArgumentNullException>();
        await Assert.That(static () => new TableTitle("title").SetStyle((string)null!)).Throws<ArgumentNullException>();
    }
}
