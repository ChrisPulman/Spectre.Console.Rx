// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections;
using Spectre.Console.Rx.Rendering;
using TUnit.Assertions.Extensions;

namespace Tests;

/// <summary>Checks segment shaping, clipping and enumeration contracts.</summary>
public sealed class SegmentCoverageTests
{
    /// <summary>A two-cell shape or width.</summary>
    private const int TwoCells = 2;

    /// <summary>A three-cell shape or width.</summary>
    private const int ThreeCells = 3;

    /// <summary>A four-cell shape or width.</summary>
    private const int FourCells = 4;

    /// <summary>The available width for default measurement.</summary>
    private const int AvailableWidth = 7;

    /// <summary>A width that leaves the short test input unclipped.</summary>
    private const int UnclippedWidth = 10;

    /// <summary>An offset beyond the end of the test segment.</summary>
    private const int BeyondSegmentWidth = 20;

    /// <summary>A width wide enough to retain each multiline segment.</summary>
    private const int MultilineWidth = 40;

    /// <summary>Guides provide consistently sized branches and safe terminal fallbacks.</summary>
    /// <returns>A task representing the assertions.</returns>
    [Test]
    public async Task TreeGuides_ProvideEveryBranch()
    {
        TreeGuide[] guides = [TreeGuide.Ascii, TreeGuide.Line, TreeGuide.DoubleLine, TreeGuide.BoldLine];
        foreach (var guide in guides)
        {
            foreach (var part in Enum.GetValues<TreeGuidePart>())
            {
                await Assert.That(new Segment(guide.GetPart(part)).CellCount()).IsEqualTo(FourCells);
            }

            await Assert.That(guide.GetSafeTreeGuide(false)).IsSameReferenceAs(guide);
            await Assert.That(guide.GetSafeTreeGuide(true)).IsSameReferenceAs(guide.SafeTreeGuide ?? guide);
            await Assert.That(() => guide.GetPart((TreeGuidePart)int.MaxValue)).Throws<ArgumentOutOfRangeException>();
        }
    }

    /// <summary>Merging combines adjacent text and control codes without losing boundaries.</summary>
    /// <returns>A task representing the assertions.</returns>
    [Test]
    public async Task Merge_CombinesCompatibleNeighbors()
    {
        Segment[] input = [Segment.Control("one"), Segment.Control("two"), Segment.LineBreak, new("a"), new("b"), new("c", new(Color.Red))];
        var merged = new List<Segment>(Segment.Merge(input));
        await Assert.That(GetText(merged)).IsEquivalentTo(["onetwo", Segment.LineBreak.Text, "ab", "c"]);
        await Assert.That(merged[0].IsControlCode).IsTrue();
        await Assert.That(merged[1].IsLineBreak).IsTrue();
        await Assert.That(CountSegments(Segment.Merge([]))).IsEqualTo(0);
    }

    /// <summary>Splits preserve grapheme clusters and unchanged segments retain identity.</summary>
    /// <returns>A task representing the assertions.</returns>
    [Test]
    public async Task Splitting_PreservesClustersAndMetadata()
    {
        var segment = new Segment("界abc", new(Color.Red));
        await Assert.That(segment.Split(-1).First).IsSameReferenceAs(segment);
        await Assert.That(segment.Split(BeyondSegmentWidth).First).IsSameReferenceAs(segment);
        await Assert.That(segment.Split(0).First.Text).IsEqualTo(string.Empty);
        var split = segment.Split(TwoCells);
        await Assert.That(split.First.Text).IsEqualTo("界");
        await Assert.That(split.Second!.Text).IsEqualTo("abc");
        await Assert.That(split.First.Style).IsEqualTo(segment.Style);
        await Assert.That(new Segment("a\r\n").StripLineEndings().Text).IsEqualTo("a");
        await Assert.That(Segment.Control("code").CellCount()).IsEqualTo(0);
        await Assert.That(Segment.LineBreak.Clone().IsLineBreak).IsTrue();
    }

    /// <summary>Multiline splitting honors explicit breaks, wrapping and requested height.</summary>
    /// <returns>A task representing the assertions.</returns>
    [Test]
    public async Task Lines_RespectWrappingAndHeight()
    {
        var lines = Segment.SplitLines([new Segment("ab\n\ncd\nef"), Segment.LineBreak, Segment.LineBreak], MultilineWidth);
        await Assert.That(string.Join("|", GetLineText(lines))).IsEqualTo("ab|cd|ef|");
        await Assert.That(Segment.SplitLines([new Segment("abcdef")], TwoCells, TwoCells).Count).IsEqualTo(TwoCells);
        await Assert.That(Segment.SplitLines([new Segment("a")], TwoCells, ThreeCells).Count).IsEqualTo(ThreeCells);
        await Assert.That(Segment.SplitLines([new Segment("\n")]).Count).IsEqualTo(0);
        await Assert.That(Segment.SplitLines([new Segment("abc"), new Segment("def")], ThreeCells).Count).IsEqualTo(TwoCells);
    }

    /// <summary>Overflow strategies produce bounded output for narrow and wide graphemes.</summary>
    /// <returns>A task representing the assertions.</returns>
    [Test]
    public async Task Overflow_StrategiesHandleNarrowWidths()
    {
        var segment = new Segment("abcdef");
        await Assert.That(GetText(Segment.SplitOverflow(segment, null, ThreeCells))).IsEquivalentTo(["abc", "def"]);
        await Assert.That(Segment.SplitOverflow(segment, Overflow.Crop, 0)[0].Text).IsEqualTo(string.Empty);
        await Assert.That(Segment.SplitOverflow(segment, Overflow.Crop, ThreeCells)[0].Text).IsEqualTo("abc");
        await Assert.That(Segment.SplitOverflow(segment, Overflow.Ellipsis, 1)[0].Text).IsEqualTo("…");
        await Assert.That(Segment.SplitOverflow(segment, Overflow.Ellipsis, ThreeCells)[0].Text).IsEqualTo("ab…");
        await Assert.That(Segment.SplitOverflow(new("界"), Overflow.Crop, 1)[0].Text).IsEqualTo(string.Empty);
        await Assert.That(Segment.SplitOverflow(new("界"), Overflow.Fold, 1)[0].Text).IsEqualTo("…");
        await Assert.That(Segment.Truncate((Segment?)null, 1)).IsNull();
        await Assert.That(Segment.Truncate(new Segment("界"), 1)).IsNull();
        await Assert.That(Segment.Truncate([segment], ThreeCells)[0].Text).IsEqualTo("abc");
        await Assert.That(Segment.Truncate([segment], 0).Count).IsEqualTo(0);
        await Assert.That(Segment.TruncateWithEllipsis([segment], 0).Count).IsEqualTo(0);
        await Assert.That(string.Concat(GetText(Segment.TruncateWithEllipsis([segment], FourCells)))).IsEqualTo("abc…");
        await Assert.That(Segment.TruncateWithEllipsis([segment], UnclippedWidth)[0]).IsSameReferenceAs(segment);
        await Assert.That(Segment.TrimEnd([new Segment(" "), new Segment("a"), new Segment(" ")]).Count).IsEqualTo(TwoCells);
    }

    /// <summary>Shaping pads each cell to a common size.</summary>
    /// <returns>A task representing the assertions.</returns>
    [Test]
    public async Task Shape_PadsWidthAndHeight()
    {
        using var console = new TestConsole();
        var options = RenderOptions.Create(console);
        var lines = new List<SegmentLine> { new([new Segment("a")]) };
        var shape = SegmentShape.Calculate(options, lines).Inflate(new(ThreeCells, ThreeCells));
        shape.Apply(options, ref lines);
        await Assert.That(lines.Count).IsEqualTo(ThreeCells);
        await Assert.That(lines.TrueForAll(static line => line.CellCount() == ThreeCells)).IsTrue();
        await Assert.That(Segment.MakeWidth(FourCells, lines).TrueForAll(static line => line.CellCount() == FourCells)).IsTrue();
        await Assert.That(Segment.MakeSameHeight(TwoCells, [new()])[0].Count).IsEqualTo(TwoCells);
    }

    /// <summary>Iterators insert breaks, skip empty lines and restart after reset.</summary>
    /// <returns>A task representing the assertions.</returns>
    [Test]
    public async Task Iterator_ResetAndEmptyLinesAreSupported()
    {
        var line = new SegmentLine([new("b")]);
        line.Prepend(new("a"));
        var enumerable = new SegmentLineEnumerator([line, new(), new([Segment.LineBreak]), new()]);
        await Assert.That(CountSegments(enumerable)).IsEqualTo(ThreeCells);
        using var iterator = new SegmentLineIterator([line]);
        await Assert.That(iterator.MoveNext()).IsTrue();
        await Assert.That(((IEnumerator)iterator).Current).IsSameReferenceAs(line[0]);
        iterator.Reset();
        await Assert.That(iterator.Current).IsSameReferenceAs(Segment.Empty);
        await Assert.That(iterator.MoveNext()).IsTrue();
        await Assert.That(((IEnumerable)enumerable).GetEnumerator().MoveNext()).IsTrue();
    }

    /// <summary>Measurements compare both bounds and hash equal values consistently.</summary>
    /// <returns>A task representing the assertions.</returns>
    [Test]
    public async Task Measurement_UsesValueEquality()
    {
        var value = new Measurement(1, ThreeCells);
        await Assert.That(value.Equals((object)new Measurement(1, ThreeCells))).IsTrue();
        await Assert.That(value.Equals("other")).IsFalse();
        await Assert.That(value == new Measurement(1, ThreeCells)).IsTrue();
        await Assert.That(value != new Measurement(TwoCells, ThreeCells)).IsTrue();
        await Assert.That(value.GetHashCode()).IsEqualTo(new Measurement(1, ThreeCells).GetHashCode());
    }

    /// <summary>The default renderable measurement requests all available space.</summary>
    /// <returns>A task representing the assertions.</returns>
    [Test]
    public async Task Renderable_DefaultMeasurementUsesAvailableWidth()
    {
        using var console = new TestConsole();
        IRenderable renderable = new EmptyRenderable();
        await Assert.That(renderable.Measure(RenderOptions.Create(console), AvailableWidth)).IsEqualTo(new(AvailableWidth, AvailableWidth));
    }

    /// <summary>Collects segment text while retaining order.</summary>
    /// <param name="segments">The segments to enumerate.</param>
    /// <returns>The segment strings in their original order.</returns>
    private static List<string> GetText(IEnumerable<Segment> segments)
    {
        List<string> text = [];
        foreach (var segment in segments)
        {
            text.Add(segment.Text);
        }

        return text;
    }

    /// <summary>Collects each line's text while retaining empty lines.</summary>
    /// <param name="lines">The lines to enumerate.</param>
    /// <returns>The unstyled content of each line.</returns>
    private static List<string> GetLineText(IEnumerable<SegmentLine> lines)
    {
        List<string> text = [];
        foreach (var line in lines)
        {
            text.Add(string.Concat(GetText(line)));
        }

        return text;
    }

    /// <summary>Counts iterator output without changing its enumeration behavior.</summary>
    /// <param name="segments">The segments to enumerate.</param>
    /// <returns>The number of yielded segments.</returns>
    private static int CountSegments(IEnumerable<Segment> segments)
    {
        var count = 0;
        foreach (var segment in segments)
        {
            count++;
        }

        return count;
    }

    /// <summary>Provides an empty renderable with default measurement behavior.</summary>
    private sealed class EmptyRenderable : Renderable
    {
        /// <inheritdoc/>
        protected override IEnumerable<Segment> Render(RenderOptions options, int maxWidth) => [];
    }
}
