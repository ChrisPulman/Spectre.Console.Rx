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

/// <summary>Checks partial metadata and hidden stack frames.</summary>
public sealed class ExceptionMetadataTests
{
    /// <summary>Supplies a hidden method without inlining flags.</summary>
    [StackTraceHidden]
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static void HiddenMethod() => GC.KeepAlive(null);

    /// <summary>Malformed state machine suffixes preserve the supplied names.</summary>
    /// <param name="type">The generated declaring type.</param>
    /// <returns>The assertion task.</returns>
    [Test]
    [Arguments("Ns.Type+<Run>wrong")]
    [Arguments("Ns.Type+<Run>>d__0")]
    public async Task StateMachine_UnbalancedOrUnknownSuffixPreservesNames(string type)
    {
        var declaringType = (string?)type;
        var name = "MoveNext";
        await Assert.That(ExceptionRenderableBuilder.TryResolveStateMachine(ref declaringType, ref name)).IsFalse();
        await Assert.That(declaringType).IsEqualTo(type);
        await Assert.That(name).IsEqualTo("MoveNext");
    }

    /// <summary>A native frame with no offset renders only its method.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task MetadataFrame_UnknownOffsetOmitsLocation()
    {
        var builder = new StringBuilder();
        await Assert.That(ExceptionRenderableBuilder.TryAppendFrame(builder, new NamedFrame(), true, new(), new())).IsTrue();
        using var console = new TestConsole();
        console.Write(new Markup(builder.ToString()));
        await Assert.That(console.Output).IsEqualTo("Example.Run()");
    }

    /// <summary>Method and type attributes each hide nonterminal frames.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task ReflectedFrames_RespectHiddenMethodAndType()
    {
        var method = typeof(ExceptionMetadataTests).GetMethod(nameof(HiddenMethod))!;
        var typeMethod = typeof(HiddenType).GetMethod(nameof(HiddenType.Run))!;
        await Assert.That(ExceptionRenderableBuilder.TryAppendFrame(new(), new ReflectedFrame(method), false, new(), new())).IsFalse();
        await Assert.That(ExceptionRenderableBuilder.TryAppendFrame(new(), new ReflectedFrame(typeMethod), false, new(), new())).IsFalse();
    }

    /// <summary>Tuple metadata with missing names still preserves every element type.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task Parameter_PartialTupleNamesPreserveRemainingTypes()
    {
        var resolver = new ExceptionInfoResolver();
        await Assert.That(resolver.GetParameterName(CreateTupleParameter(["First"]))).IsEqualTo("(int First, string)");
        await Assert.That(resolver.GetParameterName(CreateTupleParameter([]))).IsEqualTo("ValueTuple<int, string>");
    }

    /// <summary>Builds a real reflected parameter with metadata the C# compiler would fill in.</summary>
    /// <param name="names">The tuple names to write to the parameter metadata.</param>
    /// <returns>The parameter from the loaded method.</returns>
    private static ParameterInfo CreateTupleParameter(string[] names)
    {
        var assembly = AssemblyBuilder.DefineDynamicAssembly(new("TupleFixture"), AssemblyBuilderAccess.RunAndCollect);
        var type = assembly.DefineDynamicModule("Tests").DefineType("TupleFixture");
        const string methodName = "AcceptTuple";
        var method = type.DefineMethod(methodName, MethodAttributes.Public | MethodAttributes.Static, typeof(void), [typeof((int First, string Second))]);
        var constructor = typeof(TupleElementNamesAttribute).GetConstructor([typeof(string[])])!;
        method.DefineParameter(1, ParameterAttributes.None, "value").SetCustomAttribute(new(constructor, [names]));
        method.GetILGenerator().Emit(OpCodes.Ret);
        return type.CreateType().GetMethod(methodName)!.GetParameters()[0];
    }

    /// <summary>Supplies a type-level hidden frame.</summary>
    [StackTraceHidden]
    private static class HiddenType
    {
        /// <summary>Supplies a reflected method.</summary>
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void Run() => GC.KeepAlive(null);
    }

    /// <summary>Supplies an unknown native offset.</summary>
    private sealed class NamedFrame : StackFrame
    {
        public override MethodBase? GetMethod() => null;

        public override int GetNativeOffset() => OFFSET_UNKNOWN;

        public override string ToString() => "Example.Run() at offset 0 in file:line:column <filename unknown>:0:0\n";
    }

    /// <summary>Supplies a reflected frame.</summary>
    /// <param name="method">The reflected method.</param>
    private sealed class ReflectedFrame(MethodBase method) : StackFrame
    {
        public override MethodBase GetMethod() => method;
    }
}
