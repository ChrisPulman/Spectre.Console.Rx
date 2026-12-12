// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using System.Text;
using TUnit.Assertions.Extensions;

namespace Tests;

/// <summary>Exercises exception type names and source metadata.</summary>
public sealed class ExceptionTypeCoverageTests
{
    /// <summary>Supplies an open generic signature.</summary>
    /// <typeparam name="T">The parameter type.</typeparam>
    /// <param name="value">The value.</param>
    /// <returns>The supplied value.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static T GenericMethod<T>(T value) => value;

    /// <summary>Supplies a generic collection parameter.</summary>
    /// <param name="value">The collection.</param>
    /// <returns>The unchanged input collection.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static List<int> CollectionMethod(List<int> value) => value;

    /// <summary>Supplies an iterator state machine.</summary>
    /// <returns>The iterator values.</returns>
    public static IEnumerable<int> IteratorMethod()
    {
        yield return 0;
    }

    /// <summary>Supplies a hidden method.</summary>
    [StackTraceHidden]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void HiddenMethod() => GC.KeepAlive(null);

    /// <summary>Checks nullable, array, nested and open generic type names.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task TypeNames_PreserveShapes()
    {
        await Assert.That(TypeNameHelper.GetTypeDisplayName(typeof(int?))).IsEqualTo("int?");
        const int arrayRank = 2;
        await Assert.That(TypeNameHelper.GetTypeDisplayName(typeof(string).MakeArrayType(arrayRank).MakeArrayType())).IsEqualTo("string[][,]");
        await Assert.That(TypeNameHelper.GetTypeDisplayName(typeof(Dictionary<int, int>).GetGenericTypeDefinition(), includeGenericParameterNames: false)).IsEqualTo("Dictionary<,>");
        await Assert.That(TypeNameHelper.GetTypeDisplayName(typeof(Dictionary<string, int>), fullName: true)).IsEqualTo("System.Collections.Generic.Dictionary<string, int>");
        await Assert.That(TypeNameHelper.GetTypeDisplayName(typeof(Outer<int>.Inner<string>), fullName: true)).Contains("Outer<int>+Inner<string>");
        await Assert.That(TypeNameHelper.GetTypeDisplayName(typeof(Outer<int>.Leaf), fullName: true)).Contains("Outer<int>+Leaf");
        await Assert.That(TypeNameHelper.GetTypeDisplayName(typeof(DateTime))).IsEqualTo("DateTime");
        await Assert.That(TypeNameHelper.GetTypeDisplayName(typeof(DateTime), fullName: true, includeSystemNamespace: true)).IsEqualTo("System.DateTime");
        await Assert.That(TypeNameHelper.GetTypeDisplayName(typeof(ExceptionTypeCoverageTests), fullName: true)).IsEqualTo("Tests.ExceptionTypeCoverageTests");
    }

    /// <summary>Recognizes the FSharp display aliases from assembly metadata.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task TypeNames_RecognizeFSharpAliases()
    {
        var assembly = AssemblyBuilder.DefineDynamicAssembly(new("FSharp.Core.dll"), AssemblyBuilderAccess.Run);
        var module = assembly.DefineDynamicModule("Aliases");
        var unit = module.DefineType("Microsoft.FSharp.Core.Unit").CreateType()!;
        var option = module.DefineType("Microsoft.FSharp.Core.FSharpOption`1");
        _ = option.DefineGenericParameters("T");
        await Assert.That(TypeNameHelper.GetTypeDisplayName(unit)).IsEqualTo("void");
        await Assert.That(TypeNameHelper.GetTypeDisplayName(option.CreateType()!.MakeGenericType(typeof(int)))).IsEqualTo("Option<int>");
    }

    /// <summary>Formats tuples without names and ordinary generic parameters.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task Resolver_FormatsUnannotatedGenericParameters()
    {
        var method = new DynamicMethod("TupleMethod", typeof(void), [typeof((int Left, string Right))]);
        var resolver = new ExceptionInfoResolver();
        await Assert.That(resolver.GetParameterName(method.GetParameters()[0])).IsEqualTo("(int, string)");
        var collection = typeof(ExceptionTypeCoverageTests).GetMethod(nameof(CollectionMethod))!;
        await Assert.That(resolver.GetParameterName(collection.GetParameters()[0])).IsEqualTo("List<int>");
        await Assert.That(resolver.GetMethodName(method)).IsEqualTo("TupleMethod");
    }

    /// <summary>Checks source path conversion and rendering with optional links.</summary>
    /// <param name="path">The source path.</param>
    /// <param name="valid">Whether it is an absolute URI.</param>
    /// <returns>The assertion task.</returns>
    [Test]
    [Arguments("relative.cs", false)]
    [Arguments("https://example.com/source.cs", true)]
    [Arguments("file:///C:/source.cs", true)]
    public async Task SourcePaths_RenderLinks(string path, bool valid)
    {
        await Assert.That(path.TryGetUri(out var uri)).IsEqualTo(valid);
        await Assert.That(uri is not null).IsEqualTo(valid);
        var builder = new StringBuilder();
        var frame = new ReflectedFrame(typeof(ExceptionTypeCoverageTests).GetMethod(nameof(GenericMethod))!, path);
        await Assert.That(ExceptionRenderableBuilder.TryAppendFrame(builder, frame, true, new(), new() { Format = ExceptionFormats.ShowLinks })).IsTrue();
        await Assert.That(builder.ToString()).Contains(".cs");
    }

    /// <summary>Renders inner exceptions even when stack traces are disabled.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task Exceptions_IncludeInnerMessage()
    {
        using var console = new TestConsole();
        console.WriteException(new InvalidOperationException("outer", new ArgumentException("inner")), new ExceptionSettings { Format = ExceptionFormats.NoStackTrace });
        console.WriteException(new InvalidOperationException("plain"), ExceptionFormats.ShortenTypes);
        await Assert.That(console.Output).Contains("inner");
        await Assert.That(console.Output).Contains("outer");
        await Assert.That(console.Output).Contains("plain");
    }

    /// <summary>Checks generic method names and optional IL offsets.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task Frames_RenderGenericMethodsAndOffsets()
    {
        const string offsetSwitch = "Switch.System.Diagnostics.StackTrace.ShowILOffsets";
        _ = AppContext.TryGetSwitch(offsetSwitch, out var previous);
        try
        {
            AppContext.SetSwitch(offsetSwitch, true);
            var builder = new StringBuilder();
            var method = typeof(ExceptionTypeCoverageTests).GetMethod(nameof(GenericMethod))!;
            await Assert.That(new ExceptionInfoResolver().GetMethodName(method)).Contains("GenericMethod<T>");
            await Assert.That(ExceptionRenderableBuilder.TryAppendFrame(builder, new ReflectedFrame(method), true, new(), new())).IsTrue();
            await Assert.That(builder.ToString()).Contains(":token ");
            var unknownOffset = new StringBuilder();
            await Assert.That(ExceptionRenderableBuilder.TryAppendFrame(unknownOffset, new ReflectedFrame(method, instructionOffset: StackFrame.OFFSET_UNKNOWN), true, new(), new())).IsTrue();
            await Assert.That(unknownOffset.ToString().Contains(":token ", StringComparison.Ordinal)).IsFalse();
        }
        finally
        {
            AppContext.SetSwitch(offsetSwitch, previous);
        }
    }

    /// <summary>Filters hidden reflection frames and resolves iterators.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task Frames_FilterHiddenAndResolveIterator()
    {
        var hidden = typeof(ExceptionTypeCoverageTests).GetMethod(nameof(HiddenMethod))!;
        await Assert.That(ExceptionRenderableBuilder.TryAppendFrame(new(), new ReflectedFrame(hidden), false, new(), new())).IsFalse();
        var iterator = typeof(ExceptionTypeCoverageTests).GetMethod(nameof(IteratorMethod))!;
        var attribute = iterator.GetCustomAttribute<IteratorStateMachineAttribute>()!;
        var moveNext = attribute.StateMachineType.GetInterfaceMap(typeof(System.Collections.IEnumerator)).TargetMethods[0];
        var builder = new StringBuilder();
        await Assert.That(ExceptionRenderableBuilder.TryAppendFrame(builder, new ReflectedFrame(moveNext), true, new(), new())).IsTrue();
        await Assert.That(builder.ToString()).Contains(nameof(IteratorMethod));
        var constructor = typeof(InvalidOperationException).GetConstructor(Type.EmptyTypes)!;
        await Assert.That(ExceptionRenderableBuilder.TryAppendFrame(new(), new ReflectedFrame(constructor), true, new(), new())).IsTrue();
    }

    /// <summary>Supplies nested generic metadata.</summary>
    /// <typeparam name="T">The outer type argument.</typeparam>
    private static class Outer<T>
    {
        /// <summary>Supplies nested generic metadata.</summary>
        /// <typeparam name="TValue">The inner type argument.</typeparam>
        public static class Inner<TValue>
        {
            /// <summary>Gets the metadata type.</summary>
            public static Type Argument { get; } = typeof(TValue);
        }

        /// <summary>Supplies a nongeneric nested type.</summary>
        public static class Leaf
        {
            /// <summary>Gets the outer metadata type.</summary>
            public static Type Argument { get; } = typeof(T);
        }
    }

    /// <summary>Supplies reflected method and source metadata.</summary>
    /// <param name="method">The method.</param>
    /// <param name="path">The source path.</param>
    /// <param name="instructionOffset">The IL offset, if available.</param>
    private sealed class ReflectedFrame(MethodBase method, string? path = null, int instructionOffset = 0) : StackFrame
    {
        public override MethodBase GetMethod() => method;

        public override string? GetFileName() => path;

        public override int GetFileLineNumber() => 0;

        public override int GetILOffset() => instructionOffset;
    }
}
