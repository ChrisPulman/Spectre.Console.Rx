// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Text;
using Spectre.Console.Rx.SourceGenerator.Colors;
using Spectre.Console.Rx.SourceGenerator.Emojis;
using Spectre.Console.Rx.SourceGenerator.Spinners;

namespace Spectre.Console.Rx.SourceGenerator.Tests;

/// <summary>Tests source generators and their supporting value types.</summary>
public class GeneratorTests
{
    /// <summary>The color input filename.</summary>
    private const string ColorsFile = "colors.json";

    /// <summary>The emoji input filename.</summary>
    private const string EmojiFile = "emoji.json";

    /// <summary>The default spinner input filename.</summary>
    private const string DefaultSpinnersFile = "spinners_default.json";

    /// <summary>The additional spinner input filename.</summary>
    private const string AdditionalSpinnersFile = "spinners_sindresorhus.json";

    /// <summary>The expected contents of a populated array.</summary>
    private static readonly string[] ExpectedItems = ["a", "b"];

    /// <summary>Verifies generation from the shipped data files.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RealDataEmitsAllGeneratedFiles()
    {
        var data = Path.Combine(AppContext.BaseDirectory, "Data");
        var colors = Run(new ColorGenerator(), (ColorsFile, await File.ReadAllTextAsync(Path.Combine(data, ColorsFile))));
        var emojis = Run(new EmojiGenerator(), (EmojiFile, await File.ReadAllTextAsync(Path.Combine(data, EmojiFile))));
        var spinners = Run(
            new SpinnerGenerator(),
            (DefaultSpinnersFile, await File.ReadAllTextAsync(Path.Combine(data, DefaultSpinnersFile))),
            (AdditionalSpinnersFile, await File.ReadAllTextAsync(Path.Combine(data, AdditionalSpinnersFile))));
        const int expectedColorSources = 3;
        await Assert.That(colors.GeneratedSources.Length).IsEqualTo(expectedColorSources);
        await Assert.That(emojis.GeneratedSources.Length).IsEqualTo(1);
        await Assert.That(spinners.GeneratedSources.Length).IsEqualTo(1);
        foreach (var result in new[] { colors, emojis, spinners })
        {
            await Assert.That(result.Exception).IsNull();
            foreach (var source in result.GeneratedSources)
            {
                foreach (var diagnostic in source.SyntaxTree.GetDiagnostics())
                {
                    await Assert.That(diagnostic.Severity == DiagnosticSeverity.Error).IsFalse();
                }
            }
        }
    }

    /// <summary>Verifies missing and unreadable inputs.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MissingAndUnreadableFilesAreHandled()
    {
        foreach (var generator in new IIncrementalGenerator[] { new ColorGenerator(), new EmojiGenerator(), new SpinnerGenerator() })
        {
            await Assert.That(Run(generator, ("ignored.json", "{}")).GeneratedSources.Length).IsEqualTo(0);
        }

        foreach (var (generator, path) in new (IIncrementalGenerator, string)[]
        {
            (new ColorGenerator(), ColorsFile), (new EmojiGenerator(), EmojiFile),
            (new SpinnerGenerator(), DefaultSpinnersFile), (new SpinnerGenerator(), AdditionalSpinnersFile),
        })
        {
            await Assert.That(Run(generator, (path, null)).Exception).IsNotNull();
        }

        await Assert.That(Run(new SpinnerGenerator(), (DefaultSpinnersFile, "{}")).GeneratedSources.Length).IsEqualTo(0);
        await Assert.That(Run(new SpinnerGenerator(), (AdditionalSpinnersFile, "{}")).GeneratedSources.Length).IsEqualTo(0);
    }

    /// <summary>Verifies duplicate color names, aliases and inputs.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DuplicateColorNamesAliasesAndFilesAreDeterministic()
    {
        const string json = """[{"number":0,"name":"Red","rgb":{"r":1,"g":2,"b":3},"aliases":["Alias","Red"]},{"number":8,"name":"Blue","rgb":{"r":4,"g":5,"b":6}},{"number":16,"name":"Green","rgb":{"r":7,"g":8,"b":9}}]""";
        var result = Run(new ColorGenerator(), ("COLORS.JSON", json), ("other/colors.json", "[]"));
        await Assert.That(result.Diagnostics.Single().Id).IsEqualTo("SPECINTERNALCOL001");
        var source = result.GeneratedSources.Single(static s => s.HintName == "Color.Generated.g.cs").SourceText.ToString();
        await Assert.That(source.Contains("Color Red_1")).IsTrue();
        await Assert.That(source.Contains("CA1707")).IsTrue();
        var table = result.GeneratedSources.Single(static s => s.HintName == "ColorTable.Generated.g.cs").SourceText.ToString();
        await Assert.That(table.Contains("\"alias\", 0")).IsTrue();
        var palette = result.GeneratedSources.Single(static s => s.HintName == "ColorPalette.Generated.g.cs").SourceText.ToString();
        await Assert.That(palette.Contains("GenerateLegacyPalette()")).IsTrue();
    }

    /// <summary>Verifies invalid color and emoji values fail generation.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task InvalidColorAndEmojiValuesReportGeneratorFailure()
    {
        foreach (var json in new[] { """[{"number":0,"name":null}]""", """[{"number":0,"name":"Red","rgb":{"r":0,"g":0,"b":0},"aliases":[null]}]""" })
        {
            await Assert.That(Run(new ColorGenerator(), (ColorsFile, json)).Exception).IsNotNull();
        }

        foreach (var json in new[] { """[{"label":null}]""", """[{"label":"a","hexcode":null}]""", """[{"label":"a","hexcode":"0041","emoji":null}]""" })
        {
            await Assert.That(Run(new EmojiGenerator(), (EmojiFile, json)).Exception).IsNotNull();
        }
    }

    /// <summary>Verifies emoji names and presentation are transformed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EmojiNamesPresentationAndDuplicateInputsAreTransformed()
    {
        var json = System.Text.Json.JsonSerializer.Serialize(new[]
        {
            new { label = string.Empty, hexcode = "0041", emoji = "A" },
            new { label = " boy's girl’s & # * :,.!()“”⊛ - ' ’ 1st 2nd 3rd /", hexcode = "1F600", emoji = "😀" },
            new { label = "chess", hexcode = "1FA00", emoji = "♟" },
            new { label = "xiangqi", hexcode = "1FA60", emoji = "♟" },
            new { label = "pointing", hexcode = "1FAF0", emoji = "🫰" },
            new { label = "combined", hexcode = "0041-0042", emoji = "AB" },
        });
        var result = Run(new EmojiGenerator(), ("EMOJI.JSON", json), ("other/emoji.json", "[]"));
        await Assert.That(result.Diagnostics.Single().Id).IsEqualTo("SPECINTERNALEMOJI001");
        var source = result.GeneratedSources.Single().SourceText.ToString();
        await Assert.That(source.Contains("\\U00000041\\uFE0F")).IsTrue();
        await Assert.That(source.Contains("BoysGirlsAndHashStarFirstSecondThird")).IsTrue();
        await Assert.That(source.Contains("Combined")).IsFalse();
    }

    /// <summary>Verifies spinner filtering, names and escaping.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SpinnerFilteringNamesAndEscapingAreApplied()
    {
        const string defaults = """
            {"Ascii":{"interval":50,"unicode":false,"frames":["\\","|"]},"Empty":{"interval":1,"frames":[]},
            "Single":{"interval":1,"frames":["a"]},"Same":{"interval":1,"frames":["a","a"]}}
            """;
        const string additional = """{"a-b 2":{"interval":70,"unicode":true,"frames":["a","b"]},"":{"interval":1,"frames":["c","d"]}}""";
        var result = Run(new SpinnerGenerator(), (DefaultSpinnersFile, defaults), (AdditionalSpinnersFile, additional));
        await Assert.That(result.Exception).IsNull();
        var source = result.GeneratedSources.Single().SourceText.ToString();
        await Assert.That(source.Contains("AB2Spinner")).IsTrue();
        await Assert.That(source.Contains("IsUnicode => false")).IsTrue();
        await Assert.That(source.Contains("SameSpinner")).IsFalse();
        await Assert.That(Run(new SpinnerGenerator(), (DefaultSpinnersFile, "{}"), (AdditionalSpinnersFile, "{}")).GeneratedSources.Length).IsEqualTo(0);
        await Assert.That(Run(new SpinnerGenerator(), (DefaultSpinnersFile, """{"Bad":{"interval":1,"frames":[null]}}"""), (AdditionalSpinnersFile, "{}")).Exception).IsNotNull();
    }

    /// <summary>Verifies structural array equality, enumeration and hashing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task StructuralArraysCompareEnumerateAndHashByContent()
    {
        var type = typeof(ColorGenerator).Assembly.GetType("Spectre.Console.Rx.SourceGenerator.EquatableArray`1")!.MakeGenericType(typeof(string));
        object Make(params string[] items) => Activator.CreateInstance(type, [items.AsEnumerable()])!;
        var first = Make("a", "b");
        var equal = Make("a", "b");
        var unequal = Make("a", "c");
        var empty = Make();
        var unset = Activator.CreateInstance(type)!;
        var genericEnumerator = (IDisposable)type.GetMethod("GetEnumerator", Type.EmptyTypes)!.Invoke(first, null)!;
        genericEnumerator.Dispose();
        var nongenericEnumerator = ((IEnumerable)first).GetEnumerator();
        await Assert.That(nongenericEnumerator.MoveNext()).IsTrue();
        await Assert.That(first.Equals(equal)).IsTrue();
        await Assert.That(first.Equals(unequal)).IsFalse();
        await Assert.That(first.Equals(empty)).IsFalse();
        await Assert.That(first.Equals(unset)).IsFalse();
        await Assert.That(unset.Equals(Activator.CreateInstance(type))).IsTrue();
        await Assert.That(first.Equals("other")).IsFalse();
        await Assert.That(first.GetHashCode()).IsEqualTo(equal.GetHashCode());
        await Assert.That(unset.GetHashCode()).IsEqualTo(0);
        await Assert.That(type.GetProperty("Count")!.GetValue(first)).IsEqualTo((object)ExpectedItems.Length);
        await Assert.That(type.GetProperty("Count")!.GetValue(unset)).IsEqualTo((object)0);
        await Assert.That(type.GetProperty("Item")!.GetValue(first, [1])).IsEqualTo((object)"b");
        var items = new List<string>();
        foreach (string item in (IEnumerable)first)
        {
            items.Add(item);
        }

        await Assert.That(items).IsEquivalentTo(ExpectedItems);
        var emptyItems = new List<string>();
        foreach (string item in (IEnumerable)unset)
        {
            emptyItems.Add(item);
        }

        await Assert.That(emptyItems.Count).IsEqualTo(0);
        await Assert.That((bool)type.GetMethod("op_Equality")!.Invoke(null, [first, equal])!).IsTrue();
        await Assert.That((bool)type.GetMethod("op_Inequality")!.Invoke(null, [first, unequal])!).IsTrue();
        const int nullItemHash = 527;
        await Assert.That(Make((string)null!).GetHashCode()).IsEqualTo(nullItemHash);
    }

    /// <summary>Runs a generator over supplied files.</summary>
    /// <param name="generator">The generator to run.</param>
    /// <param name="files">The additional files.</param>
    /// <returns>The generator result.</returns>
    private static GeneratorRunResult Run(IIncrementalGenerator generator, params (string Path, string? Content)[] files)
    {
        var additionalFiles = new List<AdditionalText>();
        foreach (var file in files)
        {
            additionalFiles.Add(new TextFile(file.Path, file.Content));
        }

        GeneratorDriver driver = CSharpGeneratorDriver.Create([generator.AsSourceGenerator()], additionalFiles, new(LanguageVersion.Preview));
        return driver.RunGenerators(CSharpCompilation.Create("Fixture")).GetRunResult().Results.Single();
    }

    /// <summary>Provides an in-memory additional file.</summary>
    /// <param name="path">The additional file path.</param>
    /// <param name="content">The file content, or null when unreadable.</param>
    private sealed class TextFile(string path, string? content) : AdditionalText
    {
        public override string Path => path;

        public override SourceText? GetText(CancellationToken cancellationToken = default) => content is null ? null : SourceText.From(content);
    }
}
