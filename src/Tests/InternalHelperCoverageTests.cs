// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections;
using System.Globalization;
using TUnit.Assertions.Extensions;

namespace Tests;

/// <summary>Regression tests for shared console data structures and formatting helpers.</summary>
public sealed class InternalHelperCoverageTests
{
    /// <summary>Every supported prefix retains its unit and scale.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task FileSize_PrefixesPreserveScaleAndSuffix()
    {
        string[] binary = ["bytes", "KiB", "MiB", "GiB", "TiB", "PiB", "EiB", "ZiB", "YiB"];
        string[] decimalUnits = ["bytes", "KB", "MB", "GB", "TB", "PB", "EB", "ZB", "YB"];
        string[] binaryBits = ["bits", "Kibit", "Mibit", "Gibit", "Tibit", "Pibit", "Eibit", "Zibit", "Yibit"];
        string[] decimalBits = ["bits", "Kbit", "Mbit", "Gbit", "Tbit", "Pbit", "Ebit", "Zbit", "Ybit"];
        foreach (var prefix in Enum.GetValues<FileSizePrefix>())
        {
            var index = (int)prefix;
            var bytes = new FileSize(Math.Pow((int)FileSizeBase.Binary, index), prefix);
            await Assert.That(bytes.Suffix).IsEqualTo(index == 0 ? "byte" : binary[index]);
            await Assert.That(bytes.Format()).IsEqualTo(index == 0 ? "1" : "1.0");
            await VerifySuffixes(prefix, index, false, binary, decimalUnits, binaryBits, decimalBits);
            await VerifySuffixes(prefix, index, true, binary, decimalUnits, binaryBits, decimalBits);
        }

        const int kilo = 1024;
        await Assert.That(new FileSize(kilo).ToString()).IsEqualTo("1.0 KiB");
        await Assert.That(new FileSize(kilo, FileSizeBase.Binary).ToString(false, CultureInfo.GetCultureInfo("fr-FR"))).IsEqualTo("1,0");
        await Assert.That(new FileSize(1, FileSizeBase.Decimal, true).ToString()).IsEqualTo("8 bit");
        await Assert.That(new FileSize(double.PositiveInfinity).Prefix).IsEqualTo(FileSizePrefix.None);
        await Assert.That(new FileSize(kilo, FileSizeBase.Binary, true).Format()).IsEqualTo("8.0");
    }

    /// <summary>Callbacks follow successful collection mutations and copy operations.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task ListWithCallback_PreservesCollectionContract()
    {
        var calls = 0;
        var list = new ListWithCallback<string>(() => calls++);
        list.Add("a");
        list.Insert(0, "b");
        list[0] = "c";
        await Assert.That(list[0]).IsEqualTo("c");
        const int expectedCount = 2;
        await Assert.That(list.Count).IsEqualTo(expectedCount);
        await Assert.That(list.IsReadOnly).IsFalse();
        await Assert.That(list.Contains("a")).IsTrue();
        await Assert.That(list.IndexOf("a")).IsEqualTo(1);
        var copy = new string[list.Count];
        list.CopyTo(copy, 0);
        await Assert.That(string.Join(',', copy)).IsEqualTo("c,a");
        var enumerated = new List<string>();
        foreach (string item in (IEnumerable)list)
        {
            enumerated.Add(item);
        }

        await Assert.That(string.Join(',', enumerated)).IsEqualTo("c,a");
        await Assert.That(list.Remove("missing")).IsFalse();
        await Assert.That(list.Remove("c")).IsTrue();
        list.RemoveAt(0);
        list.Clear();
        const int expectedCalls = 6;
        await Assert.That(calls).IsEqualTo(expectedCalls);
        await Assert.That(static () => new ListWithCallback<int>(null!)).Throws<ArgumentNullException>();
    }

    /// <summary>Wrapped buffers retain logical order after inserts, removes, and cloning.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task CircularBuffer_WrappedMutationsMatchLogicalList()
    {
        const int capacity = 5;
        for (var rotations = 0; rotations < capacity; rotations++)
        {
            for (var insertion = 0; insertion <= capacity; insertion++)
            {
                var removed = new List<int>();
                var buffer = new CircularBuffer<int>(capacity);
                buffer.ItemRemovedForCapacity += removed.Add;
                var expected = new List<int>();
                for (var value = 0; value < capacity + rotations; value++)
                {
                    buffer.Add(value);
                    expected.Add(value);
                    if (expected.Count > capacity)
                    {
                        expected.RemoveAt(0);
                    }
                }

                const int inserted = 99;
                buffer.Insert(insertion, inserted);
                expected.Insert(insertion, inserted);
                expected.RemoveAt(0);
                await Assert.That(string.Join(',', buffer.ToArray())).IsEqualTo(string.Join(',', expected));
                var clone = buffer.Clone();
                clone[0] = inserted;
                await Assert.That(clone[0]).IsEqualTo(inserted);
                await Assert.That(buffer.Contains(expected[0])).IsTrue();
                await Assert.That(buffer.IndexOf(-1)).IsEqualTo(-1);
                buffer.RemoveAt(0);
                expected.RemoveAt(0);
                buffer.Insert(0, inserted);
                expected.Insert(0, inserted);
                await Assert.That(string.Join(',', Enumerate((IEnumerable)buffer))).IsEqualTo(string.Join(',', expected));
                var copied = new int[capacity];
                buffer.CopyTo(copied, 0);
                await Assert.That(string.Join(',', copied)).IsEqualTo(string.Join(',', expected));
                await Assert.That(removed.Count > 0).IsTrue();
                await Assert.That(buffer.IsFull).IsTrue();
                await Assert.That(buffer.IsFixedSize).IsTrue();
                await Assert.That(buffer.IsSynchronized).IsFalse();
                await Assert.That(buffer.IsReadOnly).IsFalse();
                await Assert.That(buffer.SyncRoot).IsSameReferenceAs(buffer.SyncRoot);
                buffer.Clear();
                await Assert.That(buffer.IsEmpty).IsTrue();
                await Assert.That(buffer.ToArray().Length).IsEqualTo(0);
            }
        }

        var empty = new CircularBuffer<int>(capacity);
        empty.Insert(0, 1);
        await Assert.That(() => empty.CopyTo([], 0)).Throws<ArgumentException>();
        await Assert.That(() => empty[capacity]).Throws<InvalidOperationException>();
        await Assert.That(() => empty.Remove(1)).Throws<NotImplementedException>();
        await Assert.That(static () => new CircularBuffer<int>(0)).Throws<ArgumentException>();
    }

    /// <summary>Text buffers signal end of input and report unexpected characters.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task StringBuffer_HandlesEndOfInputAndExpectations()
    {
        using var buffer = new StringBuffer("ab");
        await Assert.That(buffer.Peek()).IsEqualTo('a');
        await Assert.That(buffer.Expect('a')).IsEqualTo('a');
        await Assert.That(() => buffer.Expect('c')).Throws<InvalidOperationException>();
        await Assert.That(buffer.Eof).IsTrue();
        await Assert.That(buffer.Read()).IsEqualTo('\0');
        await Assert.That(buffer.Peek()).IsEqualTo('\0');
        using var empty = new StringBuffer(null!);
        await Assert.That(empty.Eof).IsTrue();
        await Assert.That(static () => ResourceReader.ReadManifestData("absent-resource")).Throws<InvalidOperationException>();
        await Assert.That(static () => ResourceReader.ReadManifestData(null!)).Throws<ArgumentNullException>();
        const int wideCellLength = 2;
        await Assert.That(Cell.GetCellLength('\n')).IsEqualTo(1);
        await Assert.That(Cell.GetCellLength('界')).IsEqualTo(wideCellLength);
        await Assert.That(Cell.GetCellLength('界')).IsEqualTo(wideCellLength);
        await Assert.That(Cell.GetCellLength("界".AsSpan())).IsEqualTo(wideCellLength);
    }

    /// <summary>Ratios honor fixed sizes, minimums and remaining space.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task Ratio_ResolvesAndRedistributesSpace()
    {
        const int total = 10;
        const int two = 2;
        const int four = 4;
        const int eight = 8;
        await Assert.That(string.Join(',', Ratio.Resolve(total, [new Edge(1, 1, two), new Edge(1, null, 0)]))).IsEqualTo("2,8");
        await Assert.That(string.Join(',', Ratio.Resolve(1, [new Edge(1, two, 0), new Edge(1, null, 0)]))).IsEqualTo("2,1");
        await Assert.That(string.Join(',', Ratio.Resolve(total, [new Edge(1, null, eight), new Edge(1, null, 0)]))).IsEqualTo("8,2");
        await Assert.That(string.Join(',', Ratio.Resolve(total, [new Edge(1, null, 0), new Edge(two, null, 0)]))).IsEqualTo("3,7");
        await Assert.That(string.Join(',', Ratio.Reduce(two, [1, 1, 0], [two, two, 0], [four, four, four]))).IsEqualTo("3,3,4");
        await Assert.That(string.Join(',', Ratio.Reduce(two, [0], [0], [four]))).IsEqualTo("4");
        await Assert.That(string.Join(',', Ratio.Distribute(total, [1, 1]))).IsEqualTo("5,5");
        await Assert.That(string.Join(',', Ratio.Distribute(total, [1, 1, 1], [1, 1, 0]))).IsEqualTo("5,5,0");
        var equalShare = new Edge(1, null, 0);
        var rounded = Ratio.Resolve(total, [equalShare, equalShare, equalShare, equalShare, equalShare, equalShare, equalShare]);
        await Assert.That(string.Join(',', rounded)).IsEqualTo("1,1,2,1,2,1,2");
    }

    /// <summary>Exclusivity rejects nested operations and releases the gate after failures.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task Exclusivity_RejectsNestedOperationsAndRecovers()
    {
        var mode = new DefaultExclusivityMode();
        await Assert.That(() => mode.Run(() => mode.Run(static () => true))).Throws<InvalidOperationException>();
        await Assert.That(mode.Run(static () => true)).IsTrue();
        await Assert.That(async () => await mode.RunAsync(() => mode.RunAsync(static () => Task.FromResult(true)))).Throws<InvalidOperationException>();
        await Assert.That(await mode.RunAsync(static () => Task.FromResult(true))).IsTrue();
        await Assert.That(ConsoleHelper.GetSafeWidth() > 0).IsTrue();
        await Assert.That(ConsoleHelper.GetSafeHeight() > 0).IsTrue();
    }

    /// <summary>Conversions respect explicit culture and return failure for invalid inputs.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task TypeConversion_PreservesCultureAndReportsInvalidInput()
    {
        const int number = 42;
        await Assert.That(TypeConverterHelper.ConvertToString(number)).IsEqualTo("42");
        await Assert.That(TypeConverterHelper.TryConvertFromString<int>("42", out var parsed)).IsTrue();
        await Assert.That(parsed).IsEqualTo(number);
        await Assert.That(TypeConverterHelper.TryConvertFromString<int>("invalid", out _)).IsFalse();
        await Assert.That(TypeConverterHelper.TryConvertFromStringWithCulture<int>("42", null, out var invariant)).IsTrue();
        await Assert.That(invariant).IsEqualTo(number);
        await Assert.That(TypeConverterHelper.TryConvertFromStringWithCulture<decimal>("1,5", CultureInfo.GetCultureInfo("fr-FR"), out var localized)).IsTrue();
        const decimal expected = 1.5M;
        await Assert.That(localized).IsEqualTo(expected);
        await Assert.That(TypeConverterHelper.TryConvertFromStringWithCulture<int>("invalid", CultureInfo.InvariantCulture, out _)).IsFalse();
    }

    /// <summary>Checks byte and bit suffixes for a prefix.</summary>
    /// <param name="prefix">The prefix.</param>
    /// <param name="index">The index of the prefix.</param>
    /// <param name="bits">Whether to format bits.</param>
    /// <param name="binary">Binary byte suffixes.</param>
    /// <param name="decimalUnits">Decimal byte suffixes.</param>
    /// <param name="binaryBits">Binary bit suffixes.</param>
    /// <param name="decimalBits">Decimal bit suffixes.</param>
    /// <returns>The assertion task.</returns>
    private static async Task VerifySuffixes(FileSizePrefix prefix, int index, bool bits, string[] binary, string[] decimalUnits, string[] binaryBits, string[] decimalBits)
    {
        const int bitAmount = 2;
        var amount = bits ? bitAmount : 1;
        var binarySize = new FileSize(amount, prefix, FileSizeBase.Binary, bits);
        var decimalSize = new FileSize(amount, prefix, FileSizeBase.Decimal, bits);
        var binarySuffix = index == 0 ? "byte" : binary[index];
        var decimalSuffix = index == 0 ? "byte" : decimalUnits[index];
        await Assert.That(binarySize.Suffix).IsEqualTo(bits ? binaryBits[index] : binarySuffix);
        await Assert.That(decimalSize.Suffix).IsEqualTo(bits ? decimalBits[index] : decimalSuffix);
    }

    /// <summary>Enumerates the non-generic buffer contract.</summary>
    /// <param name="source">The collection to enumerate.</param>
    /// <returns>The enumerated values.</returns>
    private static List<int> Enumerate(IEnumerable source)
    {
        var result = new List<int>();
        foreach (int item in source)
        {
            result.Add(item);
        }

        return result;
    }

    /// <summary>A size specification for ratio resolution.</summary>
    /// <param name="ratio">The flexible ratio.</param>
    /// <param name="size">The fixed size.</param>
    /// <param name="minimumSize">The lower size bound.</param>
    private sealed class Edge(int ratio, int? size, int minimumSize) : IRatioResolvable
    {
        /// <inheritdoc/>
        public int Ratio { get; } = ratio;

        /// <inheritdoc/>
        public int? Size { get; } = size;

        /// <inheritdoc/>
        public int MinimumSize { get; } = minimumSize;
    }
}
