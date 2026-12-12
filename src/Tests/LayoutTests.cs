// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using TUnit.Assertions.Extensions;

namespace Tests;

/// <summary>Exercises named nested console layouts.</summary>
public sealed class LayoutTests
{
    /// <summary>The name of an invisible layout.</summary>
    private const string HiddenName = "hidden";

    /// <summary>Nested layouts resolve names and render visible children in both directions.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SplitRows_WithNestedColumns_RendersVisibleChildren()
    {
        const int width = 40;
        const int height = 12;
        const int ratio = 2;
        const int size = 6;
        using var console = new TestConsole();
        console.Profile.Width = width;
        console.Profile.Height = height;
        var left = new Layout("left", new Text("Left"));
        var right = new Layout(new Text("Right")) { Name = "right" };
        var hidden = new Layout(HiddenName, new Text("Hidden")) { IsVisible = false };
        var top = new Layout("top").SplitColumns(left, right, hidden);
        var bottom = new Layout("bottom").Ratio(ratio).MinimumSize(1).Size(size);
        var layout = new Layout("root").SplitRows(top, bottom);
        console.Write(layout);
        await Assert.That(console.Output).Contains("Left");
        await Assert.That(console.Output).Contains("Right");
        await Assert.That(console.Output.Contains("Hidden", StringComparison.Ordinal)).IsFalse();
        await Assert.That(layout["LEFT"]).IsSameReferenceAs(left);
        await Assert.That(layout.GetLayout("root")).IsSameReferenceAs(layout);
        await Assert.That(bottom.Ratio).IsEqualTo(ratio);
        await Assert.That(bottom.MinimumSize).IsEqualTo(1);
        await Assert.That(bottom.Size).IsEqualTo(size);
        await Assert.That(() => layout.GetLayout("missing")).Throws<InvalidOperationException>();
        await Assert.That(() => layout.GetLayout(string.Empty)).Throws<ArgumentException>();
        await Assert.That(() => layout.SplitRows(left)).Throws<InvalidOperationException>();
        await Assert.That(() => bottom.Ratio = 0).Throws<InvalidOperationException>();
        await Assert.That(() => bottom.MinimumSize = 0).Throws<InvalidOperationException>();
        await Assert.That(() => bottom.Size = 0).Throws<InvalidOperationException>();
        bottom.Size = null;
        _ = bottom.Update(new Text("Replacement"));
        console.Clear();
        console.Write(layout);
        await Assert.That(console.Output).Contains("Replacement");
    }

    /// <summary>Unnamed leaf placeholders and a completely hidden split remain renderable.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Update_WithNull_RestoresPlaceholder()
    {
        const int width = 30;
        const int height = 8;
        using var console = new TestConsole();
        console.Profile.Width = width;
        console.Profile.Height = height;
        var layout = new Layout();
        _ = layout.Update(null!);
        console.Write(layout);
        await Assert.That(console.Output).IsNotEmpty();
        _ = layout.SplitColumns(new Layout(HiddenName) { IsVisible = false });
        console.Write(layout);
        await Assert.That(layout[HiddenName].IsVisible).IsFalse();
        await Assert.That(static () => new Layout().SplitRows(null!)).Throws<ArgumentNullException>();
        await Assert.That(static () => LayoutExtensions.Ratio(null!, 1)).Throws<ArgumentNullException>();
        await Assert.That(static () => LayoutExtensions.Size(null!, 1)).Throws<ArgumentNullException>();
        await Assert.That(static () => LayoutExtensions.MinimumSize(null!, 1)).Throws<ArgumentNullException>();
    }
}
