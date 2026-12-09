namespace Spectre.Console.Rx.Ansi.Tests;

public sealed class StyleTests
{
    [Test]
    public async Task Should_Convert_From_Color_As_Expected()
    {
        // Given, When
        Style style = Color.Red;

        // Then
        await Assert.That(style.Foreground).IsEqualTo(Color.Red);
    }

    [Test]
    public async Task Should_Combine_Two_Styles_As_Expected()
    {
        // Given
        var first = new Style(Color.White, Color.Yellow, Decoration.Bold | Decoration.Italic);
        var other = new Style(Color.Green, Color.Silver, Decoration.Underline);

        // When
        var result = first.Combine(other);

        // Then
        await Assert.That(result.Foreground).IsEqualTo(Color.Green);
        await Assert.That(result.Background).IsEqualTo(Color.Silver);
        await Assert.That(result.Decoration).IsEqualTo(Decoration.Bold | Decoration.Italic | Decoration.Underline);
    }

    [Test]
    public async Task Should_Consider_Two_Identical_Styles_Equal()
    {
        // Given
        var first = new Style(Color.White, Color.Yellow, Decoration.Bold | Decoration.Italic);
        var second = new Style(Color.White, Color.Yellow, Decoration.Bold | Decoration.Italic);

        // When
        var result = first.Equals(second);

        // Then
        await Assert.That(result).IsTrue();
    }

    [Test]
    public async Task Should_Not_Consider_Two_Styles_With_Different_Foreground_Colors_Equal()
    {
        // Given
        var first = new Style(Color.White, Color.Yellow, Decoration.Bold | Decoration.Italic);
        var second = new Style(Color.Blue, Color.Yellow, Decoration.Bold | Decoration.Italic);

        // When
        var result = first.Equals(second);

        // Then
        await Assert.That(result).IsFalse();
    }

    [Test]
    public async Task Should_Not_Consider_Two_Styles_With_Different_Background_Colors_Equal()
    {
        // Given
        var first = new Style(Color.White, Color.Yellow, Decoration.Bold | Decoration.Italic);
        var second = new Style(Color.White, Color.Blue, Decoration.Bold | Decoration.Italic);

        // When
        var result = first.Equals(second);

        // Then
        await Assert.That(result).IsFalse();
    }

    [Test]
    public async Task Should_Not_Consider_Two_Styles_With_Different_Decorations_Equal()
    {
        // Given
        var first = new Style(Color.White, Color.Yellow, Decoration.Bold | Decoration.Italic);
        var second = new Style(Color.White, Color.Yellow, Decoration.Bold);

        // When
        var result = first.Equals(second);

        // Then
        await Assert.That(result).IsFalse();
    }

    public sealed class TheParseMethod
    {
        [Test]
        public async Task Default_Keyword_Should_Return_Default_Style()
        {
            // Given, When
            var result = Style.Parse("default");

            // Then
            await Assert.That(result.Foreground).IsEqualTo(Color.Default);
            await Assert.That(result.Background).IsEqualTo(Color.Default);
            await Assert.That(result.Decoration).IsEqualTo(Decoration.None);
        }

        [Test]
        [Arguments("bold", Decoration.Bold)]
        [Arguments("b", Decoration.Bold)]
        [Arguments("dim", Decoration.Dim)]
        [Arguments("i", Decoration.Italic)]
        [Arguments("italic", Decoration.Italic)]
        [Arguments("underline", Decoration.Underline)]
        [Arguments("u", Decoration.Underline)]
        [Arguments("invert", Decoration.Invert)]
        [Arguments("conceal", Decoration.Conceal)]
        [Arguments("slowblink", Decoration.SlowBlink)]
        [Arguments("rapidblink", Decoration.RapidBlink)]
        [Arguments("strikethrough", Decoration.Strikethrough)]
        [Arguments("s", Decoration.Strikethrough)]
        public async Task Should_Parse_Decoration(string text, Decoration decoration)
        {
            // Given, When
            var result = Style.Parse(text);

            // Then
            await Assert.That(result.Decoration).IsEqualTo(decoration);
        }

        [Test]
        public async Task Should_Parse_Background_If_Foreground_Is_Set_To_Default()
        {
            // Given, When
            var result = Style.Parse("default on green");

            // Then
            await Assert.That(result.Decoration).IsEqualTo(Decoration.None);
            await Assert.That(result.Foreground).IsEqualTo(Color.Default);
            await Assert.That(result.Background).IsEqualTo(Color.Green);
        }

        [Test]
        public async Task Should_Throw_If_Foreground_Is_Set_Twice()
        {
            await Assert.That(() => Style.Parse("green yellow"))
                .ThrowsExactly<InvalidOperationException>()
                .WithMessage("A foreground color has already been set.");
        }

        [Test]
        public async Task Should_Throw_If_Background_Is_Set_Twice()
        {
            await Assert.That(() => Style.Parse("green on blue yellow"))
                .ThrowsExactly<InvalidOperationException>()
                .WithMessage("A background color has already been set.");
        }

        [Test]
        public async Task Should_Throw_If_Color_Name_Could_Not_Be_Found()
        {
            await Assert.That(() => Style.Parse("bold lol"))
                .ThrowsExactly<InvalidOperationException>()
                .WithMessage("Could not find color or style 'lol'.");
        }

        [Test]
        public async Task Should_Throw_If_Background_Color_Name_Could_Not_Be_Found()
        {
            await Assert.That(() => Style.Parse("blue on lol"))
                .ThrowsExactly<InvalidOperationException>()
                .WithMessage("Could not find color 'lol'.");
        }

        [Test]
        public async Task Should_Parse_Colors_And_Decoration()
        {
            // Given, When
            var result = Style.Parse("bold underline blue on green");

            // Then
            await Assert.That(result.Decoration).IsEqualTo(Decoration.Bold | Decoration.Underline);
            await Assert.That(result.Foreground).IsEqualTo(Color.Blue);
            await Assert.That(result.Background).IsEqualTo(Color.Green);
        }

        [Test]
        [Arguments("#FF0000 on #0000FF")]
        [Arguments("#F00 on #00F")]
        public async Task Should_Parse_Hex_Colors_Correctly(string style)
        {
            // Given, When
            var result = Style.Parse(style);

            // Then
            await Assert.That(result.Foreground).IsEqualTo(Color.Red);
            await Assert.That(result.Background).IsEqualTo(Color.Blue);
        }

        [Test]
        [Arguments("#", "Invalid hex color '#'.")]
        [Arguments("#FF00FF00FF", "Invalid hex color '#FF00FF00FF'.")]
        [Arguments("#FOO", "Invalid hex color '#FOO'. Could not find any recognizable digits.")]
        public async Task Should_Return_Error_If_Hex_Color_Is_Invalid(string style, string expected)
        {
            await Assert.That(() => Style.Parse(style)).ThrowsException().WithMessage(expected);
        }

        [Test]
        [Arguments("rgb(255,0,0) on rgb(0,0,255)")]
        public async Task Should_Parse_Rgb_Colors_Correctly(string style)
        {
            // Given, When
            var result = Style.Parse(style);

            // Then
            await Assert.That(result.Foreground).IsEqualTo(Color.Red);
            await Assert.That(result.Background).IsEqualTo(Color.Blue);
        }

        [Test]
        [Arguments("12 on 24")]
        public async Task Should_Parse_Colors_Numbers_Correctly(string style)
        {
            // Given, When
            var result = Style.Parse(style);

            // Then
            await Assert.That(result.Foreground).IsEqualTo(Color.Blue);
            await Assert.That(result.Background).IsEqualTo(Color.DeepSkyBlue4_1);
        }

        [Test]
        [Arguments("-12", "Color number must be greater than or equal to 0 (was -12)")]
        [Arguments("256", "Color number must be less than or equal to 255 (was 256)")]
        public async Task Should_Return_Error_If_Color_Number_Is_Invalid(string style, string expected)
        {
            await Assert.That(() => Style.Parse(style)).ThrowsException().WithMessage(expected);
        }

        [Test]
        [Arguments("rgb()", "Invalid RGB color 'rgb()'.")]
        [Arguments("rgb(", "Invalid RGB color 'rgb('.")]
        [Arguments("rgb(255)", "Invalid RGB color 'rgb(255)'.")]
        [Arguments("rgb(255,255)", "Invalid RGB color 'rgb(255,255)'.")]
        [Arguments("rgb(255,255,255", "Invalid RGB color 'rgb(255,255,255'.")]
        [Arguments("rgb(A,B,C)", "Invalid RGB color 'rgb(A,B,C)'.")]
        public async Task Should_Return_Error_If_Rgb_Color_Is_Invalid(string style, string expected)
        {
            var exception = await Assert.That(() => Style.Parse(style)).ThrowsException();

            await Assert.That(exception?.Message ?? string.Empty).StartsWith(expected, StringComparison.OrdinalIgnoreCase);
        }
    }

    public sealed class TheTryParseMethod
    {
        [Test]
        public async Task Should_Return_True_If_Parsing_Succeeded()
        {
            // Given, When
            var result = Style.TryParse("bold", out var style);

            // Then
            await Assert.That(result).IsTrue();
            await Assert.That(style.Decoration).IsEqualTo(Decoration.Bold);
        }

        [Test]
        public async Task Should_Return_False_If_Parsing_Failed()
        {
            // Given, When
            var result = Style.TryParse("lol", out _);

            // Then
            await Assert.That(result).IsFalse();
        }
    }

    public sealed class TheToMarkupMethod
    {
        [Test]
        public async Task Should_Return_Expected_Markup_For_Style_With_Foreground_Color()
        {
            // Given
            var style = new Style(Color.Red);

            // When
            var result = style.ToMarkup();

            // Then
            await Assert.That(result).IsEqualTo("red");
        }

        [Test]
        public async Task Should_Return_Expected_Markup_For_Style_With_Foreground_And_Background_Color()
        {
            // Given
            var style = new Style(Color.Red, Color.Green);

            // When
            var result = style.ToMarkup();

            // Then
            await Assert.That(result).IsEqualTo("red on green");
        }

        [Test]
        public async Task Should_Return_Expected_Markup_For_Style_With_Foreground_And_Background_Color_And_Decoration()
        {
            // Given
            var style = new Style(Color.Red, Color.Green, Decoration.Bold | Decoration.Underline);

            // When
            var result = style.ToMarkup();

            // Then
            await Assert.That(result).IsEqualTo("bold underline red on green");
        }

        [Test]
        public async Task Should_Return_Expected_Markup_For_Style_With_Only_Background_Color()
        {
            // Given
            var style = new Style(background: Color.Green);

            // When
            var result = style.ToMarkup();

            // Then
            await Assert.That(result).IsEqualTo("default on green");
        }
    }
}
