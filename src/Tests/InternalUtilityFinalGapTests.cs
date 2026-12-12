// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using TUnit.Assertions.Extensions;

namespace Tests;

/// <summary>Checks externally observable utility edge cases.</summary>
public sealed class InternalUtilityFinalGapTests
{
    /// <summary>Array types retain the specific converter when descriptor lookup is disabled.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    [NotInParallel]
    public async Task IntrinsicArrayConverter_IsMoreSpecificThanCollectionConverter()
    {
        const string switchName = "Spectre.Console.Rx.TypeConverterHelper.IsGetConverterSupported";
        var hadSwitch = AppContext.TryGetSwitch(switchName, out var previous);
        AppContext.SetSwitch(switchName, false);
        try
        {
            await Assert.That(TypeConverterHelper.GetTypeConverter<int[]>().GetType()).IsEqualTo(typeof(ArrayConverter));
        }
        finally
        {
            AppContext.SetSwitch(switchName, !hadSwitch || previous);
        }
    }

    /// <summary>A converter that cannot produce text reports the conversion failure.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task NullConverterOutput_ReportsMeaningfulFailure() =>
        await Assert.That(static () => TypeConverterHelper.ConvertToString(new NullTextValue("value")))
            .Throws<InvalidOperationException>();

    /// <summary>Display widths and unscaled byte formatting retain their contracts.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task DisplayHelpers_PreserveWidthsAndByteSuffixes()
    {
        const int wideWidth = 2;
        await Assert.That('界'.GetCellWidth()).IsEqualTo(wideWidth);
        await Assert.That("界".GetCellWidth()).IsEqualTo(wideWidth);
        object size = new FileSize(wideWidth);
        await Assert.That(size.ToString()).IsEqualTo("2 bytes");
    }

    /// <summary>Reference items removed by insertion leave no stale logical entries.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task CircularBuffer_InsertionRemovesUniqueReference()
    {
        const int capacity = 3;
        var buffer = new CircularBuffer<string>(capacity);
        buffer.Add("first");
        buffer.Add("second");
        buffer.Add("third");
        buffer.Insert(1, "inserted");
        await Assert.That(string.Join(',', buffer)).IsEqualTo("inserted,second,third");
        await Assert.That(buffer.Contains("first")).IsFalse();
    }

    /// <summary>The advertised debugger proxy exposes the buffer in logical order.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task CircularBuffer_DebuggerProxyDescribesWrappedBuffer()
    {
        const int capacity = 2;
        var buffer = new CircularBuffer<string>(capacity);
        buffer.Add("alpha");
        buffer.Add("beta");
        buffer.Add("gamma");
        var attribute = typeof(CircularBuffer<string>).GetCustomAttribute<DebuggerTypeProxyAttribute>()!;
        var proxyType = Type.GetType(attribute.ProxyTypeName, throwOnError: true)!.MakeGenericType(typeof(string));
        var proxy = Activator.CreateInstance(proxyType, buffer);
        var items = (string[])proxyType.GetProperty("Items")!.GetValue(proxy)!;
        await Assert.That(string.Join(',', items)).IsEqualTo("beta,gamma");
        await Assert.That((int)proxyType.GetProperty("Capacity")!.GetValue(proxy)!).IsEqualTo(capacity);
        await Assert.That((int)proxyType.GetProperty("Start")!.GetValue(proxy)!).IsEqualTo(1);
        await Assert.That((int)proxyType.GetProperty("End")!.GetValue(proxy)!).IsEqualTo(1);
    }

    /// <summary>Accumulated floating point fractions preserve the requested total.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task RatioResolution_RoundsAccumulatedFraction()
    {
        const int total = 10;
        IRatioResolvable[] edges = [new FlexibleEdge(), new FlexibleEdge(), new FlexibleEdge()];
        await Assert.That(string.Join(',', Ratio.Resolve(total, edges))).IsEqualTo("3,3,4");
    }

    /// <summary>Exercises a legitimate component model converter returning null text.</summary>
    public sealed class NullTextConverter : TypeConverter
    {
        /// <inheritdoc/>
        public override object? ConvertTo(ITypeDescriptorContext? context, CultureInfo? culture, object? value, Type destinationType) => null;
    }

    /// <summary>An equal share without a fixed or minimum size.</summary>
    private sealed class FlexibleEdge : IRatioResolvable
    {
        /// <inheritdoc/>
        public int Ratio => 1;

        /// <inheritdoc/>
        public int? Size => null;

        /// <inheritdoc/>
        public int MinimumSize => 0;
    }

    /// <summary>A value whose converter intentionally has no textual representation.</summary>
    /// <param name="Text">The source content.</param>
    [TypeConverter(typeof(NullTextConverter))]
    [DebuggerDisplay("{Text}")]
    public sealed record NullTextValue(string Text);
}
