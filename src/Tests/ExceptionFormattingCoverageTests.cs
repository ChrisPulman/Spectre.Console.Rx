// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Reflection;
using TUnit.Assertions.Extensions;

namespace Tests;

/// <summary>Checks graceful handling of unusual runtime stack frame text.</summary>
public sealed class ExceptionFormattingCoverageTests
{
    /// <summary>Provides representative parameter metadata for the resolver.</summary>
    /// <param name="reference">The reference parameter.</param>
    /// <param name="output">The output parameter.</param>
    /// <param name="input">The input parameter.</param>
    /// <param name="named">The named tuple.</param>
    /// <param name="unnamed">The unnamed tuple.</param>
    /// <param name="values">The variable arguments.</param>
    public static void ParameterShapes(ref int reference, out int output, in int input, (int Left, string Right) named, (int Item1, string Item2) unnamed, params string[] values) =>
        output = reference + input + named.Left + unnamed.Item1 + values.Length;

    /// <summary>Malformed suffixes remain visible instead of being silently truncated.</summary>
    /// <param name="text">The method text.</param>
    /// <param name="expected">The preserved method name.</param>
    /// <returns>The assertion task.</returns>
    [Test]
    [Arguments("", "")]
    [Arguments("Method + 0x", "Method + 0x")]
    [Arguments("Method + 0xZZ", "Method + 0xZZ")]
    [Arguments("Method)", "Method)")]
    [Arguments("(Method)", "(Method)")]
    [Arguments("Method>>", "Method>>")]
    public async Task StackFrameText_MalformedSuffixesRemainVisible(string text, string expected)
    {
        var parsed = StackFrameText.Parse(text);
        await Assert.That(parsed.Name).IsEqualTo(expected);
        await Assert.That(parsed.HasMethod).IsTrue();
        await Assert.That(parsed.IsSynthetic).IsFalse();
    }

    /// <summary>Invalid generated type names never alter the original frame identity.</summary>
    /// <param name="type">The generated type name.</param>
    /// <returns>The assertion task.</returns>
    [Test]
    [Arguments("Type")]
    [Arguments("Type>other")]
    [Arguments("Type>d")]
    [Arguments("<Run>d")]
    [Arguments("TypeX<Run>d")]
    public async Task StateMachine_InvalidNamesRemainUnchanged(string type)
    {
        var declaringType = (string?)type;
        var method = "MoveNext";
        await Assert.That(ExceptionRenderableBuilder.TryResolveStateMachine(ref declaringType, ref method)).IsFalse();
        await Assert.That(declaringType).IsEqualTo(type);
        await Assert.That(method).IsEqualTo("MoveNext");
    }

    /// <summary>Reflected parameter names retain direction and tuple element names.</summary>
    /// <returns>The assertion task.</returns>
    [Test]
    public async Task Resolver_FormatsParameterDirectionsAndTuples()
    {
        var resolver = new ExceptionInfoResolver();
        var method = typeof(ExceptionFormattingCoverageTests).GetMethod(nameof(ParameterShapes), BindingFlags.Public | BindingFlags.Static)!;
        var parameters = method.GetParameters();
        var names = new string[parameters.Length];
        for (var index = 0; index < parameters.Length; index++)
        {
            names[index] = resolver.GetParameterName(parameters[index]);
        }

        await Assert.That(string.Join(';', names)).IsEqualTo("ref int;out int;in int;(int Left, string Right);(int Item1, string Item2);params string[]");
        await Assert.That(resolver.GetMethodName(method)).Contains(nameof(ParameterShapes));
    }
}
