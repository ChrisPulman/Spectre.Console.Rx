// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Reflection;
using System.Text;
using TUnit.Assertions.Extensions;

namespace Tests;

/// <summary>Tests for the rendering of reflected and metadata-only exception frames.</summary>
public sealed class ExceptionFormattingTests
{
    /// <summary>A width that keeps stack frames on one line.</summary>
    private const int WideConsoleWidth = 2048;

    /// <summary>The native offset used in test frames.</summary>
    private const int NativeOffset = 0x28;

    /// <summary>The compiler's entry point into an async state machine.</summary>
    private const string StateMachineMethod = "MoveNext";

    /// <summary>Metadata-only frames render in the expected shape for both runtime formats.</summary>
    /// <param name="method">The method text reported by the frame.</param>
    /// <param name="expected">The expected terminal output.</param>
    /// <returns>A task that completes after checking the frame.</returns>
    [Test]
    [Arguments("MyApp.Boom.Level2[T](Int32, T&, String[]) + 0x28", "MyApp.Boom.Level2<T>(Int32, T&, String[]) + 0x28")]
    [Arguments("MyApp.Boom.Level2<T>", "MyApp.Boom.Level2<T>(…) + 0x28")]
    [Arguments("MyApp.Boom.Level0() + 0x28", "MyApp.Boom.Level0() + 0x28")]
    [Arguments("MyApp.Boom+<ThrowAsync>d__0.MoveNext() + 0x28", "MyApp.Boom.ThrowAsync(…) + 0x28")]
    [Arguments("MyApp!<BaseAddress>+0x1a2b", "MyApp!<BaseAddress>+0x1a2b")]
    [Arguments("<unknown>", "<unknown>")]
    public async Task MetadataOnlyFrames_RenderAcrossRuntimeFormats(string method, string expected)
    {
        var frame = new MetadataOnlyFrame(method, NativeOffset);
        var builder = new StringBuilder();

        var included = ExceptionRenderableBuilder.TryAppendFrame(builder, frame, true, new(), new());

        await Assert.That(included).IsTrue();
        await Assert.That(Render(builder)).IsEqualTo(expected);
    }

    /// <summary>Metadata-only frames honor source location and shortening options.</summary>
    /// <returns>A task that completes after checking the shortened output.</returns>
    [Test]
    public async Task MetadataOnlyFrames_ApplyShorteningAndSourceLocation()
    {
        const int sourceLine = 42;
        var frame = new MetadataOnlyFrame("MyApp.Boom.Level2[T](String[]) + 0x28", NativeOffset, "/src/project/Program.cs", sourceLine);
        var builder = new StringBuilder();

        var settings = new ExceptionSettings { Format = ExceptionFormats.ShortenMethods | ExceptionFormats.ShortenPaths };
        var included = ExceptionRenderableBuilder.TryAppendFrame(builder, frame, true, new(), settings);

        await Assert.That(included).IsTrue();
        await Assert.That(Render(builder)).IsEqualTo("Level2<T>(String[]) in Program.cs:42");
    }

    /// <summary>Runtime plumbing is filtered except when it is the last frame.</summary>
    /// <returns>A task that completes after checking both positions.</returns>
    [Test]
    public async Task MetadataOnlyFrames_HideRuntimePlumbingExceptLastFrame()
    {
        var frame = new MetadataOnlyFrame("System.Runtime.CompilerServices.TaskAwaiter.GetResult() + 0x28", NativeOffset);

        var hidden = ExceptionRenderableBuilder.TryAppendFrame(new(), frame, false, new(), new());
        var last = ExceptionRenderableBuilder.TryAppendFrame(new(), frame, true, new(), new());

        await Assert.That(hidden).IsFalse();
        await Assert.That(last).IsTrue();
    }

    /// <summary>A stack frame without a method can be skipped safely.</summary>
    /// <returns>A task that completes after checking the skipped frame.</returns>
    [Test]
    public async Task MetadataOnlyFrames_SkipMissingMethod()
    {
        var frame = new MetadataOnlyFrame("<null>", StackFrame.OFFSET_UNKNOWN);
        var included = ExceptionRenderableBuilder.TryAppendFrame(new(), frame, false, new(), new());

        await Assert.That(included).IsFalse();
    }

    /// <summary>Nested generated declaring types resolve to their original method names.</summary>
    /// <param name="type">The generated declaring type.</param>
    /// <param name="expected">The expected method text.</param>
    /// <returns>A task that completes after checking the method.</returns>
    [Test]
    [Arguments("Ns.Outer+<<Run>g__Local|0_1>d", "Ns.Outer.<Run>g__Local|0_1(…)")]
    [Arguments("Ns.Outer+<>c+<<Run>b__0_0>d", "Ns.Outer.<>c.<Run>b__0_0(…)")]
    public async Task MetadataMethods_ResolveNestedStateMachineNames(string type, string expected)
    {
        var builder = new StringBuilder();
        ExceptionRenderableBuilder.AppendMetadataMethod(builder, type, StateMachineMethod, StackFrameText.Parse(StateMachineMethod), new());

        await Assert.That(Render(builder)).IsEqualTo(expected);
    }

    /// <summary>A reflected async frame renders the source method and return type.</summary>
    /// <returns>A task that completes after checking the rendered trace.</returns>
    [Test]
    public async Task AsyncStackTrace_ResolvesSourceMethodAndReturnType()
    {
        Exception? exception = null;
        try
        {
            await ThrowFromSourceAsync();
        }
        catch (InvalidOperationException caught)
        {
            exception = caught;
        }

        using var console = new TestConsole().Width(WideConsoleWidth);
        console.Write(exception!.GetRenderable(new ExceptionSettings { Format = ExceptionFormats.ShortenMethods | ExceptionFormats.ShortenPaths }));

        await Assert.That(console.Output).Contains("async Task ThrowFromSourceAsync()");
        await Assert.That(console.Output.Contains(StateMachineMethod, StringComparison.Ordinal)).IsFalse();
    }

    /// <summary>Throws from a genuine asynchronous state machine.</summary>
    /// <returns>A faulted task.</returns>
    /// <exception cref="InvalidOperationException">The exception displayed by the test.</exception>
    private static async Task ThrowFromSourceAsync()
    {
        await Task.Yield();
        throw new InvalidOperationException("Async failure");
    }

    /// <summary>Renders frame markup without escape sequences.</summary>
    /// <param name="builder">The frame markup.</param>
    /// <returns>The visible frame text.</returns>
    private static string Render(StringBuilder builder)
    {
        using var console = new TestConsole().Width(WideConsoleWidth);
        console.Write(new Markup(builder.ToString()));
        return console.Output;
    }

    /// <summary>A frame with the metadata available without reflection.</summary>
    /// <param name="method">The method text in the stack frame.</param>
    /// <param name="offset">The native instruction offset.</param>
    /// <param name="file">The file path, if available.</param>
    /// <param name="line">The source line, if available.</param>
    private sealed class MetadataOnlyFrame(string method, int offset, string? file = null, int line = 0) : StackFrame
    {
        public override MethodBase? GetMethod() => null;

        public override int GetNativeOffset() => offset;

        public override int GetILOffset() => OFFSET_UNKNOWN;

        public override string? GetFileName() => file;

        public override int GetFileLineNumber() => line;

        public override string ToString() => method == "<null>"
            ? "<null>\n"
            : $"{method} at offset 40 in file:line:column <filename unknown>:0:0\n";
    }
}
