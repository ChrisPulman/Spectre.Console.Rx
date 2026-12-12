// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using TUnit.Assertions.Extensions;

namespace Tests;

/// <summary>Verifies tree traversal, expansion, and cycle detection.</summary>
public sealed class TreeTests
{
    /// <summary>Expanded branches render multiline children and respect collapsed nodes.</summary>
    /// <param name="unicode">Whether Unicode guides are enabled.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(true)]
    [Arguments(false)]
    public async Task Render_WithNestedNodes_TraversesExpandedBranches(bool unicode)
    {
        using var console = new TestConsole();
        console.Profile.Capabilities.Unicode = unicode;
        var tree = new Tree(new Text("Root")).Style(Color.Red).Guide(TreeGuide.Line);
        var first = new TreeNode(new Text("First\ncontinued"));
        first.Nodes.Add(new(new Text("Descendant")));
        tree.Nodes.Add(first);
        tree.Nodes.Add(new(new Text("Last\ncontinued")));
        console.Write(tree);
        await Assert.That(console.Output).Contains("Descendant");
        _ = first.Collapse();
        await Assert.That(first.Expanded).IsFalse();
        _ = first.Expand();
        await Assert.That(first.Expanded).IsTrue();
        tree.Expanded = false;
        await Assert.That(tree.Expanded).IsFalse();
        using var collapsed = new TestConsole();
        collapsed.Profile.Capabilities.Unicode = unicode;
        collapsed.Write(tree);
        await Assert.That(collapsed.Output).Contains("Root");
        await Assert.That(collapsed.Output).DoesNotContain("First");
        tree.Expanded = true;
        await Assert.That(tree.Expanded).IsTrue();
        await Assert.That(static () => TreeExtensions.Style(null!, null)).Throws<ArgumentNullException>();
        await Assert.That(static () => TreeExtensions.Guide(null!, TreeGuide.Line)).Throws<ArgumentNullException>();
        await Assert.That(static () => TreeNodeExtensions.Expand(null!)).Throws<ArgumentNullException>();
    }

    /// <summary>Repeated node identities are rejected rather than traversed forever.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Render_WithRepeatedNode_ThrowsCircularTreeException()
    {
        using var console = new TestConsole();
        var tree = new Tree("Root");
        var node = new TreeNode(new Text("Child"));
        tree.Nodes.Add(node);
        node.Nodes.Add(node);
        await Assert.That(() => console.Write(tree)).Throws<CircularTreeException>();
    }
}
