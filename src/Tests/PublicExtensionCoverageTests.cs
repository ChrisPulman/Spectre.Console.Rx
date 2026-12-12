// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Runtime.CompilerServices;
using Spectre.Console.Rx.Rendering;
using TUnit.Assertions.Extensions;
using Calendar = Spectre.Console.Rx.Calendar;

namespace Tests;

/// <summary>Exercises public value types and fluent configuration contracts.</summary>
public sealed class PublicExtensionCoverageTests
{
    /// <summary>Culture name used by the calendar tests.</summary>
    private const string BritishCulture = "en-GB";

    /// <summary>Year displayed by the calendar tests.</summary>
    private const int CalendarYear = 2026;

    /// <summary>Month displayed by the calendar tests.</summary>
    private const int CalendarMonth = 12;

    /// <summary>Locale identifier for American English.</summary>
    private const int AmericanCultureId = 1033;

    /// <summary>Tree overloads preserve supplied nodes and append each input sequence.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task TreeOverloads_AppendNodes()
    {
        const int expectedNodeCount = 10;
        var tree = new Tree("root");
        var node = new TreeNode(new Text("node"));
        await Assert.That(tree.AddNode(node)).IsSameReferenceAs(node);
        _ = tree.AddNode("markup");
        _ = tree.AddNode((IRenderable)new Text("text"));
        tree.AddNodes("one", "two");
        tree.AddNodes((IEnumerable<string>)["three"]);
        tree.AddNodes((IRenderable[])[new Text("four")]);
        tree.AddNodes((IEnumerable<IRenderable>)[new Text("five")]);
        tree.AddNodes(new TreeNode(new Text("six")));
        tree.AddNodes((IEnumerable<TreeNode>)[new TreeNode(new Text("seven"))]);
        await Assert.That(tree.Nodes.Count).IsEqualTo(expectedNodeCount);
    }

    /// <summary>Every tree overload rejects a missing receiver and missing input.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task TreeOverloads_RejectNulls()
    {
        var tree = new Tree("root");
        Tree missing = null!;
        Action[] missingReceivers = [
            () => missing.AddNode("x"),
            () => missing.AddNode((IRenderable)new Text("x")),
            () => missing.AddNode(new TreeNode(new Text("x"))),
            () => missing.AddNodes((string[])[]),
            () => missing.AddNodes((IEnumerable<string>)(string[])[]),
            () => missing.AddNodes((IRenderable[])[]),
            () => missing.AddNodes((IEnumerable<IRenderable>)(IRenderable[])[]),
            () => missing.AddNodes((TreeNode[])[]),
            () => missing.AddNodes((IEnumerable<TreeNode>)(TreeNode[])[]),
        ];
        Action[] missingInputs = [
            () => tree.AddNode((string)null!),
            () => tree.AddNode((IRenderable)null!),
            () => tree.AddNode((TreeNode)null!),
            () => tree.AddNodes((string[])null!),
            () => tree.AddNodes((IEnumerable<string>)null!),
            () => tree.AddNodes((IRenderable[])null!),
            () => tree.AddNodes((IEnumerable<IRenderable>)null!),
            () => tree.AddNodes((TreeNode[])null!),
            () => tree.AddNodes((IEnumerable<TreeNode>)null!),
        ];
        foreach (var action in missingReceivers)
        {
            await Assert.That(action).Throws<ArgumentNullException>();
        }

        foreach (var action in missingInputs)
        {
            await Assert.That(action).Throws<ArgumentNullException>();
        }
    }

    /// <summary>Border and culture helpers set the requested values fluently.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task FluentConfiguration_UpdatesValues()
    {
        var panel = new Panel("content");
        await Assert.That(panel.SafeBorder()).IsSameReferenceAs(panel);
        await Assert.That(panel.UseSafeBorder).IsTrue();
        _ = panel.NoSafeBorder();
        await Assert.That(panel.UseSafeBorder).IsFalse();
        _ = panel.BorderColor(Color.Red);
        await Assert.That(panel.BorderStyle).IsEqualTo(Style.Plain.Foreground(Color.Red));
        _ = panel.BorderStyle(Style.Plain).BorderColor(Color.Blue);
        await Assert.That(panel.BorderStyle).IsEqualTo(Style.Plain.Foreground(Color.Blue));
        var calendar = new Calendar(CalendarYear, CalendarMonth);
        _ = calendar.Culture(BritishCulture);
        await Assert.That(calendar.Culture!.Name).IsEqualTo(BritishCulture);
        _ = calendar.Culture(CultureInfo.InvariantCulture);
        await Assert.That(calendar.Culture).IsSameReferenceAs(CultureInfo.InvariantCulture);
        _ = calendar.Culture(AmericanCultureId);
        await Assert.That(calendar.Culture!.Name).IsEqualTo("en-US");
        var column = new TableColumn("column");
        _ = column.Alignment(Justify.Center);
        await Assert.That(column.Alignment).IsEqualTo(Justify.Center);
        var text = new Text("text");
        _ = HasJustificationExtensions.Centered(text);
        await Assert.That(text.Justification).IsEqualTo(Justify.Center);
        var node = new Layout("visible");
        await Assert.That(node.Invisible()).IsSameReferenceAs(node);
        await Assert.That(node.IsVisible).IsFalse();
        _ = node.Visible();
        await Assert.That(node.IsVisible).IsTrue();
    }

    /// <summary>Fluent helpers reject absent objects and culture arguments.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task FluentConfiguration_RejectsNulls()
    {
        Panel panel = null!;
        Calendar calendar = null!;
        TableColumn column = null!;
        Text text = null!;
        Layout node = null!;
        var present = new Calendar(CalendarYear, CalendarMonth);
        Action[] actions = [
            () => panel.SafeBorder(),
            () => panel.NoSafeBorder(),
            () => panel.BorderStyle(Style.Plain),
            () => panel.BorderColor(Color.Red),
            () => calendar.Culture(BritishCulture),
            () => calendar.Culture(CultureInfo.InvariantCulture),
            () => calendar.Culture(AmericanCultureId),
            () => present.Culture((string)null!),
            () => present.Culture((CultureInfo)null!),
            () => column.Alignment(Justify.Left),
            () => text.RightJustified(),
            () => node.Invisible(),
            () => node.Visible(),
        ];
        foreach (var action in actions)
        {
            await Assert.That(action).Throws<ArgumentNullException>();
        }
    }

    /// <summary>Value equality agrees with operators and hashing.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task ValueTypes_RespectEquality()
    {
        const double weight = 2;
        const double otherWeight = 3;
        const int left = 1;
        const int top = 2;
        const int right = 3;
        const int bottom = 4;
        const int widthSum = left + right;
        const int heightSum = top + bottom;
        var width = new ProportionalWidth(weight);
        await Assert.That(width.Equals((object)new ProportionalWidth(weight))).IsTrue();
        await Assert.That(width.Equals("other")).IsFalse();
        await Assert.That(width == new ProportionalWidth(weight)).IsTrue();
        await Assert.That(width != new ProportionalWidth(otherWeight)).IsTrue();
        await Assert.That(width.GetHashCode()).IsEqualTo(weight.GetHashCode());
        var padding = new Padding(left, top, right, bottom);
        await Assert.That(padding.Equals((object)new Padding(left, top, right, bottom))).IsTrue();
        await Assert.That(padding.Equals("other")).IsFalse();
        await Assert.That(padding == new Padding(left, top, right, bottom)).IsTrue();
        await Assert.That(padding != new Padding(0)).IsTrue();
        await Assert.That(padding.GetHashCode()).IsEqualTo(new Padding(left, top, right, bottom).GetHashCode());
        await Assert.That(padding.GetWidth()).IsEqualTo(widthSum);
        await Assert.That(padding.GetHeight()).IsEqualTo(heightSum);
        Padding? optional = padding;
        await Assert.That(optional.GetLeftSafe()).IsEqualTo(1);
        await Assert.That(optional.GetTopSafe()).IsEqualTo(top);
        await Assert.That(optional.GetRightSafe()).IsEqualTo(right);
        await Assert.That(optional.GetBottomSafe()).IsEqualTo(bottom);
        optional = null;
        await Assert.That(optional.GetLeftSafe() + optional.GetTopSafe() + optional.GetRightSafe() + optional.GetBottomSafe()).IsEqualTo(0);
        await Assert.That(new Padding(top, right).GetHeight()).IsEqualTo(heightSum);
    }

    /// <summary>Emoji parsing preserves unknown tags and handles remapped tags.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task EmojiReplacement_HandlesMixedInput()
    {
        const string tag = "coverage_public_extension_custom";
        Emoji.Remap($":{tag}:", ":custom:");
        await Assert.That(Emoji.Replace($"prefix :{tag}: suffix")).IsEqualTo("prefix custom suffix");
        await Assert.That(Emoji.Replace($":{tag.ToUpperInvariant()}:")).IsEqualTo("custom");
        await Assert.That(Emoji.Replace("unknown :coverage_nonexistent: tail:")).IsEqualTo("unknown :coverage_nonexistent: tail:");
        await Assert.That(Emoji.Replace("plain")).IsEqualTo("plain");
        await Assert.That(Emoji.Replace(":grinning_face:")).IsEqualTo(Emoji.Known.GrinningFace);
        await Assert.That(static () => Emoji.Remap(null!, "x")).Throws<ArgumentNullException>();
        await Assert.That(static () => Emoji.Remap("x", null!)).Throws<ArgumentNullException>();
    }

    /// <summary>Cursor convenience methods forward their direction and count.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task CursorMethods_ForwardCalls()
    {
        const int upSteps = 2;
        const int downSteps = 3;
        const int leftSteps = 4;
        const int rightSteps = 5;
        var cursor = new RecordingCursor();
        cursor.Show();
        await Assert.That(cursor.IsShown).IsTrue();
        cursor.Hide();
        await Assert.That(cursor.IsShown).IsFalse();
        cursor.MoveUp();
        cursor.MoveUp(upSteps);
        cursor.MoveDown();
        cursor.MoveDown(downSteps);
        cursor.MoveLeft();
        cursor.MoveLeft(leftSteps);
        cursor.MoveRight();
        cursor.MoveRight(rightSteps);
        (CursorDirection Direction, int Steps)[] expectedMoves =
        [
            (CursorDirection.Up, 1),
            (CursorDirection.Up, upSteps),
            (CursorDirection.Down, 1),
            (CursorDirection.Down, downSteps),
            (CursorDirection.Left, 1),
            (CursorDirection.Left, leftSteps),
            (CursorDirection.Right, 1),
            (CursorDirection.Right, rightSteps),
        ];
        await Assert.That(cursor.Moves.Count).IsEqualTo(expectedMoves.Length);
        for (var index = 0; index < expectedMoves.Length; index++)
        {
            await Assert.That(cursor.Moves[index]).IsEqualTo(expectedMoves[index]);
        }

        IAnsiConsoleCursor missing = null!;
        Action[] actions = [
            () => missing.Show(),
            () => missing.Hide(),
            () => missing.MoveUp(),
            () => missing.MoveUp(upSteps),
            () => missing.MoveDown(),
            () => missing.MoveDown(upSteps),
            () => missing.MoveLeft(),
            () => missing.MoveLeft(upSteps),
            () => missing.MoveRight(),
            () => missing.MoveRight(upSteps),
        ];
        foreach (var action in actions)
        {
            await Assert.That(action).Throws<ArgumentNullException>();
        }
    }

    /// <summary>Records cursor operations for assertions.</summary>
    private sealed class RecordingCursor : IAnsiConsoleCursor
    {
        /// <summary>Gets whether the cursor is shown.</summary>
        public bool IsShown { get; private set; }

        /// <summary>Gets the recorded movements.</summary>
        public List<(CursorDirection Direction, int Steps)> Moves { get; } = [];

        /// <inheritdoc/>
        public void Show(bool show) => IsShown = show;

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void SetPosition(int column, int line) => Moves.Add((CursorDirection.Right, column + line));

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Move(CursorDirection direction, int steps) => Moves.Add((direction, steps));
    }
}
