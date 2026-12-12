// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Spectre.Console.Rx.Json;
using Spectre.Console.Rx.Rendering;
using TUnit.Assertions.Extensions;

namespace Tests;

/// <summary>Verifies optional package configuration and error behavior.</summary>
public sealed class OptionalPackageCoverageTests
{
    /// <summary>Verifies test console helpers preserve the configured profile.</summary>
    /// <returns>The test task.</returns>
    [Test]
    public async Task TestConsoleHelpers_ConfigureProfileAndInput()
    {
        const int width = 41;
        const int height = 19;
        const int expectedLines = 2;
        using var console = new TestConsole().Colors(ColorSystem.Standard).SupportsAnsi(false).SupportsUnicode(false).Interactive().Size(new(width, height));
        await Assert.That(console.Profile.Width).IsEqualTo(width);
        await Assert.That(console.Profile.Height).IsEqualTo(height);
        await Assert.That(console.Profile.Capabilities.ColorSystem).IsEqualTo(ColorSystem.Standard);
        await Assert.That(console.Profile.Capabilities.Interactive).IsTrue();
        await Assert.That(console.Profile.Capabilities.Unicode).IsFalse();
        await Assert.That(console.Profile.Capabilities.Ansi).IsFalse();
        await Assert.That(console.Height(height)).IsSameReferenceAs(console);
        console.Cursor.Move(CursorDirection.Left, 1);
        console.Cursor.SetPosition(0, 0);
        console.Cursor.Show(false);
        await Assert.That(console.ExclusivityMode.Run(static () => true)).IsTrue();
        await Assert.That(await console.ExclusivityMode.RunAsync(static () => Task.FromResult(true))).IsTrue();
        console.Write(new Text("first\nsecond"));
        await Assert.That(console.Lines.Count).IsEqualTo(expectedLines);
        var key = new ConsoleKeyInfo('x', ConsoleKey.X, false, false, false);
        console.Input.PushKey(key);
        await Assert.That(console.Input.ReadKey(false)).IsEqualTo(key);
        console.Input.PushKey(key);
        await Assert.That(await console.Input.ReadKeyAsync(false, CancellationToken.None)).IsEqualTo(key);
        await Assert.ThrowsAsync<InvalidOperationException>(() => Task.Run(() => console.Input.ReadKey(false)));
        using var canceled = new CancellationTokenSource();
        await canceled.CancelAsync();
        await Assert.That(await console.Input.ReadKeyAsync(false, canceled.Token)).IsNull();
        var caps = new TestCapabilities { Links = true, Legacy = true, AlternateBuffer = true };
        await Assert.That(caps.CreateRenderContext(console)).IsNotNull();
        await Assert.That(caps.Links && caps.Legacy && caps.AlternateBuffer).IsTrue();
    }

    /// <summary>Verifies an empty asynchronous input read waits until canceled.</summary>
    /// <returns>The test task.</returns>
    [Test]
    public async Task TestConsoleInput_EmptyAsyncReadWaitsForCancellation()
    {
        var input = new TestConsoleInput();
        using var cancellation = new CancellationTokenSource();
        var read = input.ReadKeyAsync(false, cancellation.Token);
        await Assert.That(read.IsCompleted).IsFalse();
        await cancellation.CancelAsync();
        await Assert.ThrowsAsync<TaskCanceledException>(async () => await read);
    }

    /// <summary>Verifies zero and negative zero remain intact when rendered as JSON numbers.</summary>
    /// <returns>The test task.</returns>
    [Test]
    public async Task JsonRendering_PreservesZeroNumbers()
    {
        using var console = new TestConsole();
        console.Write(new JsonText("[0,-0,-0.5,101,1.023e-4,2E+05]"));
        await Assert.That(console.Output).Contains("  0,");
        await Assert.That(console.Output).Contains("-0.5");
        await Assert.That(console.Output).Contains("-0,");
        await Assert.That(console.Output).Contains("101");
        await Assert.That(console.Output).Contains("1.023e-4");
        await Assert.That(console.Output).Contains("2E+05");
    }

    /// <summary>Verifies text and style helpers return their documented values.</summary>
    /// <returns>The test task.</returns>
    [Test]
    public async Task TestingExtensions_NormalizeAndChain()
    {
        const string expected = "value";
        await Assert.That("a  \r\nb\r".TrimLines()).IsEqualTo("a\nb");
        await Assert.That(Spectre.Console.Rx.Testing.StringExtensions.TrimLines(null!)).IsEqualTo(string.Empty);
        await Assert.That(Spectre.Console.Rx.Testing.StringExtensions.NormalizeLineEndings(null!)).IsEqualTo(string.Empty);
        var observed = string.Empty;
        await Assert.That(expected.And(value => observed = value)).IsEqualTo(expected);
        await Assert.That(observed).IsEqualTo(expected);
        await Assert.That(Style.Plain.SetColor(Color.Red, true).Foreground).IsEqualTo(Color.Red);
        await Assert.That(Style.Plain.SetColor(Color.Blue, false).Background).IsEqualTo(Color.Blue);
    }

    /// <summary>Verifies every JSON style helper is reflected in the renderable.</summary>
    /// <returns>The test task.</returns>
    [Test]
    public async Task JsonHelpers_ConfigureAllTokenStyles()
    {
        var style = new Style(Color.Red);
        var json = new JsonText("{\"items\":[null,false,-12.3e+4,0.25,\"escaped\\ntext\"]}")
            .BracesStyle(style).BracketStyle(style).MemberStyle(style).ColonStyle(style).CommaStyle(style)
            .StringStyle(style).NumberStyle(style).BooleanStyle(style).NullStyle(style)
            .BracesColor(Color.Blue).BracketColor(Color.Blue).MemberColor(Color.Blue).ColonColor(Color.Blue)
            .CommaColor(Color.Blue).StringColor(Color.Blue).NumberColor(Color.Blue).BooleanColor(Color.Blue).NullColor(Color.Blue).Indentation(" ");
        using var console = new TestConsole();
        console.Write(json);
        json.Parser = null;
        console.Write(json);
        await Assert.That(console.Output).Contains("null");
        await Assert.That(json.NullStyle!.Value.Foreground).IsEqualTo(Color.Blue);
        await Assert.That(json.Indentation).IsEqualTo(" ");
    }

    /// <summary>Verifies malformed JSON is rejected consistently.</summary>
    /// <param name="json">The malformed input.</param>
    /// <returns>The test task.</returns>
    [Test]
    [Arguments("")]
    [Arguments("[")]
    [Arguments("{x:1}")]
    [Arguments("{\"x\" 1}")]
    [Arguments("[null")]
    [Arguments("]")]
    [Arguments("invalid")]
    [Arguments("@")]
    [Arguments("\"unterminated")]
    [Arguments("\"escape\\")]
    [Arguments("\"bad\\q\"")]
    [Arguments("-x")]
    [Arguments("01")]
    [Arguments("[01]")]
    [Arguments("-01")]
    [Arguments("1.")]
    [Arguments("1.e2")]
    [Arguments("1e")]
    [Arguments("1e+")]
    [Arguments("1e-")]
    [Arguments("1\u0662")]
    [Arguments("\u0662")]
    [Arguments("true false")]
    public async Task JsonRendering_RejectsMalformedInput(string json)
    {
        using var console = new TestConsole();
        await Assert.ThrowsAsync<InvalidOperationException>(() => Task.Run(() => console.Write(new JsonText(json))));
    }

    /// <summary>Verifies images loaded from files support configuration and empty renders.</summary>
    /// <returns>The test task.</returns>
    [Test]
    public async Task ImageHelpers_ConfigureAndRenderFile()
    {
        const string png = "iVBORw0KGgoAAAANSUhEUgAAAAIAAAACCAYAAABytg0kAAAAHUlEQVR4AQESAO3/AP8AAP8AAAAAAAAA//8AAAAAKegD/RzeF3wAAAAASUVORK5CYII=";
        const int sourceWidth = 2;
        var path = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        try
        {
            await File.WriteAllBytesAsync(path, Convert.FromBase64String(png));
            using var image = new CanvasImage(path).MaxWidth(1).NoMaxWidth().BicubicResampler().BilinearResampler().Mutate(static value => value.Flip());
            using var console = new TestConsole();
            IRenderable renderable = image;
            var options = RenderOptions.Create(console);
            await Assert.That(renderable.Measure(options, sourceWidth).Max).IsEqualTo(sourceWidth);
            Segment[] segments = [.. renderable.Render(options, 0)];
            await Assert.That(segments.Length).IsEqualTo(0);
            await Assert.That(image.Resampler).IsEqualTo(ImageMagick.FilterType.Triangle);
        }
        finally
        {
            File.Delete(path);
        }
    }
}
