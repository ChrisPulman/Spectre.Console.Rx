// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections;
using System.ComponentModel;
using System.Globalization;
using System.Text;
using Spectre.Console.Rx.Rendering;
using TUnit.Assertions.Extensions;

namespace Tests;

/// <summary>Exercises utility contracts that are shared by console renderers.</summary>
public sealed class InternalUtilityGapTests
{
    /// <summary>String alignment accounts for cell width and asymmetric center padding.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task Alignment_PreservesContentAndPadsDisplayCells()
    {
        const int width = 5;
        await Assert.That(Aligner.Align("界", null, width)).IsEqualTo("界");
        await Assert.That(Aligner.Align("界", Justify.Left, width)).IsEqualTo("界");
        await Assert.That(Aligner.Align("界", Justify.Right, width)).IsEqualTo("   界");
        await Assert.That(Aligner.Align("界", Justify.Center, width)).IsEqualTo(" 界  ");
        await Assert.That(Aligner.Align("longer", Justify.Center, width)).IsEqualTo("longer");
        await Assert.That(static () => Aligner.Align("x", (Justify)(-1), width)).Throws<NotSupportedException>();
        var segments = new List<Segment> { new("x") };
        await Assert.That(() => Aligner.Align(segments, (Justify)(-1), width)).Throws<NotSupportedException>();
        await Assert.That(() => Aligner.AlignHorizontally(segments, (HorizontalAlignment)(-1), width)).Throws<NotSupportedException>();
    }

    /// <summary>Decoration aliases resolve without changing canonical markup names.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task Decorations_ResolveAliasesAndCombinedNames()
    {
        await Assert.That(DecorationTable.GetDecoration("B")).IsEqualTo(Decoration.Bold);
        await Assert.That(DecorationTable.GetDecoration("reverse")).IsEqualTo(Decoration.Invert);
        await Assert.That(DecorationTable.GetDecoration("unknown")).IsNull();
        await Assert.That(string.Join(',', DecorationTable.GetMarkupNames(Decoration.Bold | Decoration.Italic))).IsEqualTo("bold,italic");
        await Assert.That(DecorationTable.GetMarkupNames(Decoration.None).Count).IsEqualTo(0);
    }

    /// <summary>Sequence helpers preserve order, counts and empty sequence semantics.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task SequenceHelpers_PreserveOrderAndCounts()
    {
        const int two = 2;
        const int three = 3;
        IEnumerable<int> source = [1, two, three];
        await Assert.That(string.Join(',', EnumerableExtensions.Repeat(source, two))).IsEqualTo("1,2,3,1,2,3");
        using var empty = EnumerableExtensions.Repeat(source, 0).GetEnumerator();
        await Assert.That(empty.MoveNext()).IsFalse();
        await Assert.That(source.None(static item => item < 0)).IsTrue();
        await Assert.That(EnumerableExtensions.IndexOf(source, two)).IsEqualTo(1);
        await Assert.That(EnumerableExtensions.IndexOf(source, 0)).IsEqualTo(-1);
        await Assert.That(EnumerableExtensions.GetCount(source)).IsEqualTo(three);
        await Assert.That(EnumerableExtensions.GetCount(EnumeratePair())).IsEqualTo(two);
        var list = new List<int>();
        list.AddOrReplaceLast(1);
        list.AddOrReplaceLast(two);
        await Assert.That(list[0]).IsEqualTo(two);
        var pair = new KeyValuePair<string, int>("key", two);
        DictionaryExtensions.Deconstruct(pair, out var key, out var value);
        await Assert.That(key).IsEqualTo("key");
        await Assert.That(value).IsEqualTo(two);
        await Assert.That(string.Join(',', source.SelectIndex(static (item, index) => item + index))).IsEqualTo("1,3,5");
        await Assert.That('7'.IsDigit('8')).IsFalse();
        await Assert.That('8'.IsDigit('8')).IsTrue();
        await Assert.That('x'.IsDigit()).IsFalse();
    }

    /// <summary>Text helpers handle missing text, culture and span appends.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task TextHelpers_HandleMissingAndLocalizedText()
    {
        const string? missing = null;
        await Assert.That(missing.CapitalizeFirstLetter()).IsEqualTo(string.Empty);
        await Assert.That("istanbul".CapitalizeFirstLetter(CultureInfo.GetCultureInfo("tr-TR"))).IsEqualTo("İstanbul");
        var builder = new StringBuilder();
        _ = builder.AppendWithStyle(null, "plain");
        builder.AppendSpan(" span".AsSpan());
        await Assert.That(builder.ToString()).IsEqualTo("plain span");
        await Assert.That(System.Console.Out.IsStandardOut()).IsTrue();
        await Assert.That(System.Console.Error.IsStandardError()).IsTrue();
        await using var writer = new StringWriter(CultureInfo.InvariantCulture);
        await Assert.That(writer.IsStandardOut()).IsFalse();
        await Assert.That(writer.IsStandardError()).IsFalse();
    }

    /// <summary>Partially filled wrapped buffers preserve logical insertion and removal order.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task CircularBuffer_PartialWrappedMutationsMatchList()
    {
        const int capacity = 5;
        const int inserted = 99;
        for (var rotation = 0; rotation < capacity; rotation++)
        {
            for (var removedIndex = 0; removedIndex < capacity; removedIndex++)
            {
                for (var insertion = 0; insertion < capacity; insertion++)
                {
                    var buffer = new CircularBuffer<int>(capacity);
                    var expected = new List<int>();
                    for (var value = 0; value < capacity + rotation; value++)
                    {
                        buffer.Add(value);
                        expected.Add(value);
                        if (expected.Count > capacity)
                        {
                            expected.RemoveAt(0);
                        }
                    }

                    buffer.RemoveAt(removedIndex);
                    expected.RemoveAt(removedIndex);
                    buffer.Insert(insertion, inserted);
                    expected.Insert(insertion, inserted);
                    await Assert.That(string.Join(',', buffer)).IsEqualTo(string.Join(',', expected));
                }
            }
        }

        var references = new CircularBuffer<string>(1);
        references.Add("first");
        references.Add("second");
        await Assert.That(references.UniqueRemovedCheck).IsTrue();
        await Assert.That(references[0]).IsEqualTo("second");
        var bits = new FileSize(1, FileSizeBase.Binary, true);
        await Assert.That(bits.Format()).IsEqualTo("8");
        await Assert.That(new FileSize(double.NaN).Prefix).IsEqualTo(FileSizePrefix.None);
    }

    /// <summary>Intrinsic converters remain available when descriptor lookup is disabled.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    [NotInParallel]
    public async Task TypeConverters_ResolveIntrinsicTypesWithFeatureSwitchDisabled()
    {
        const string switchName = "Spectre.Console.Rx.TypeConverterHelper.IsGetConverterSupported";
        var hadSwitch = AppContext.TryGetSwitch(switchName, out var previous);
        AppContext.SetSwitch(switchName, false);
        try
        {
            TypeConverter[] converters =
            [
                TypeConverterHelper.GetTypeConverter<bool>(), TypeConverterHelper.GetTypeConverter<byte>(),
                TypeConverterHelper.GetTypeConverter<sbyte>(), TypeConverterHelper.GetTypeConverter<char>(),
                TypeConverterHelper.GetTypeConverter<double>(), TypeConverterHelper.GetTypeConverter<string>(),
                TypeConverterHelper.GetTypeConverter<int>(), TypeConverterHelper.GetTypeConverter<short>(),
                TypeConverterHelper.GetTypeConverter<long>(), TypeConverterHelper.GetTypeConverter<float>(),
                TypeConverterHelper.GetTypeConverter<ushort>(), TypeConverterHelper.GetTypeConverter<uint>(),
                TypeConverterHelper.GetTypeConverter<ulong>(), TypeConverterHelper.GetTypeConverter<object>(),
                TypeConverterHelper.GetTypeConverter<CultureInfo>(), TypeConverterHelper.GetTypeConverter<DateTime>(),
                TypeConverterHelper.GetTypeConverter<DateTimeOffset>(), TypeConverterHelper.GetTypeConverter<decimal>(),
                TypeConverterHelper.GetTypeConverter<TimeSpan>(), TypeConverterHelper.GetTypeConverter<Guid>(),
                TypeConverterHelper.GetTypeConverter<Uri>(), TypeConverterHelper.GetTypeConverter<int[]>(),
                TypeConverterHelper.GetTypeConverter<ICollection>(), TypeConverterHelper.GetTypeConverter<DayOfWeek>(),
                TypeConverterHelper.GetTypeConverter<Int128>(), TypeConverterHelper.GetTypeConverter<Half>(),
                TypeConverterHelper.GetTypeConverter<UInt128>(), TypeConverterHelper.GetTypeConverter<DateOnly>(),
                TypeConverterHelper.GetTypeConverter<TimeOnly>(), TypeConverterHelper.GetTypeConverter<Version>(),
                TypeConverterHelper.GetTypeConverter<InternalUtilityGapTests>(),
            ];
            foreach (var converter in converters)
            {
                await Assert.That(converter).IsNotNull();
            }

            await Assert.That(TypeConverterHelper.TryConvertFromString<int>("42", out var value)).IsTrue();
            const int expected = 42;
            await Assert.That(value).IsEqualTo(expected);
            await Assert.That(TypeConverterHelper.TryConvertFromString<DayOfWeek>("Monday", out var day)).IsTrue();
            await Assert.That(day).IsEqualTo(DayOfWeek.Monday);
        }
        finally
        {
            AppContext.SetSwitch(switchName, !hadSwitch || previous);
        }
    }

    /// <summary>Produces values without implementing a list interface.</summary>
    /// <returns>Two values.</returns>
    private static IEnumerable<int> EnumeratePair()
    {
        yield return 0;
        yield return 1;
    }
}
