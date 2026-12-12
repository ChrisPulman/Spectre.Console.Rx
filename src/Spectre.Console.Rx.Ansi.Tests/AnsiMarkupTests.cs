namespace Spectre.Console.Rx.Ansi.Tests;

public sealed class AnsiMarkupTests
{
    public sealed class TheParseMethod
    {
        [Test]
        public async Task AutoLink_WithNestedStyles_UsesTheFullUrlForEverySegment()
        {
            var segments = AnsiMarkup.Parse("[link]https://[bold]example[/].com[/]").ToArray();

            await Assert.That(segments.Length).IsEqualTo(3);
            await Assert.That(segments[0].Link?.Url).IsEqualTo("https://example.com");
            await Assert.That(ReferenceEquals(segments[0].Link, segments[1].Link)).IsTrue();
            await Assert.That(ReferenceEquals(segments[0].Link, segments[2].Link)).IsTrue();
        }

        [Test]
        [Arguments("[yellow]Hello[", "Encountered malformed markup tag at position 14.")]
        [Arguments("[yellow]Hello[/", "Encountered malformed markup tag at position 15.")]
        [Arguments("[yellow]Hello[/foo", "Encountered malformed markup tag at position 15.")]
        [Arguments("[yellow Hello", "Encountered malformed markup tag at position 13.")]
        [Arguments("[yellow[green]]Hello", "Encountered malformed markup tag at position 7.")]
        public async Task Should_Throw_If_Encounters_Malformed_Tag(string markup, string expected)
        {
            await Assert.That(() => AnsiMarkup.Parse(markup))
                .ThrowsExactly<InvalidOperationException>()
                .WithMessage(expected);
        }

        [Test]
        public async Task Should_Throw_If_Tags_Are_Unbalanced()
        {
            await Assert.That(() => AnsiMarkup.Parse("[yellow][blue]Hello[/]"))
                .ThrowsExactly<InvalidOperationException>()
                .WithMessage("Unbalanced markup stack. Did you forget to close a tag?");
        }

        [Test]
        public async Task Should_Throw_If_Encounters_Closing_Tag()
        {
            await Assert.That(() => AnsiMarkup.Parse("Hello[/]World"))
                .ThrowsExactly<InvalidOperationException>()
                .WithMessage("Encountered closing tag when none was expected near position 5.");
        }
    }

    public sealed class TheEscapeMethod
    {
        [Test]
        [Arguments("Hello World", "Hello World")]
        [Arguments("Hello World [", "Hello World [[")]
        [Arguments("Hello World ]", "Hello World ]]")]
        [Arguments("Hello [World]", "Hello [[World]]")]
        [Arguments("Hello [[World]]", "Hello [[[[World]]]]")]
        public async Task Should_Escape_Markup_As_Expected(string input, string expected)
        {
            // Given, When
            var result = AnsiMarkup.Escape(input);

            // Then
            await Assert.That(result).IsEqualTo(expected);
        }
    }

    public sealed class TheRemoveMethod
    {
        [Test]
        [Arguments("Hello World", "Hello World")]
        [Arguments("Hello [blue]World", "Hello World")]
        [Arguments("Hello [blue]World[/]", "Hello World")]
        [Arguments("[grey][[grey]][/][white][[white]][/]", "[grey][white]")]
        public async Task Should_Remove_Markup_From_Text(string input, string expected)
        {
            // Given, When
            var result = AnsiMarkup.Remove(input);

            // Then
            await Assert.That(result).IsEqualTo(expected);
        }
    }

    public sealed class TheHighlightMethod
    {
        private readonly Style _highlightStyle =
            new Style(foreground: Color.Default, background: Color.Yellow, Decoration.Bold);

        [Test]
        public async Task Should_Return_Same_Value_When_SearchText_Is_Empty()
        {
            // Given
            var value = "Sample text";
            var searchText = string.Empty;
            var highlightStyle = new Style();

            // When
            var result = AnsiMarkup.Highlight(value, searchText, highlightStyle);

            // Then
            await Assert.That(result).IsEqualTo(value);
        }

        [Test]
        public async Task Should_Highlight_Matched_Text()
        {
            // Given
            var value = "Sample text with test word";
            var searchText = "test";
            var highlightStyle = _highlightStyle;

            // When
            var result = AnsiMarkup.Highlight(value, searchText, highlightStyle);

            // Then
            await Assert.That(result).IsEqualTo("Sample text with [bold on yellow]test[/] word");
        }

        [Test]
        public async Task Should_Match_Text_Across_Tokens()
        {
            // Given
            var value = "[red]Sample text[/] with test word";
            var searchText = "text with";
            var highlightStyle = _highlightStyle;

            // When
            var result = AnsiMarkup.Highlight(value, searchText, highlightStyle);

            // Then
            await Assert.That(result).IsEqualTo("[red]Sample [/][bold on yellow]text with[/] test word");
        }

        [Test]
        public async Task Should_Highlight_Only_First_Matched_Text()
        {
            // Given
            var value = "Sample text with test word";
            var searchText = "te";
            var highlightStyle = _highlightStyle;

            // When
            var result = AnsiMarkup.Highlight(value, searchText, highlightStyle);

            // Then
            await Assert.That(result).IsEqualTo("Sample [bold on yellow]te[/]xt with test word");
        }

        [Test]
        public async Task Should_Not_Match_Text_Outside_Of_Text_Tokens()
        {
            // Given
            var value = "[red]Sample text with test word[/]";
            var searchText = "red";
            var highlightStyle = _highlightStyle;

            // When
            var result = AnsiMarkup.Highlight(value, searchText, highlightStyle);

            // Then
            await Assert.That(result).IsEqualTo(value);
        }

        [Test]
        public async Task Should_Not_Corrupt_Escaped_Brackets_When_Highlighting()
        {
            // Given
            var value = "MSFT-Provisioning-01[[Prod]] (guid-2)";
            var searchText = "M";

            // When
            var result = AnsiMarkup.Highlight(value, searchText, _highlightStyle);

            // Then
            // The result should be valid markup that can be parsed without throwing
            await Assert.That(() => AnsiMarkup.Parse(result)).ThrowsNothing();
        }

        [Test]
        [Arguments("Hello [[World]]", "World", "Hello [[[bold on yellow]World[/]]]")]
        [Arguments("[[Prod]] Service", "Prod", "[[[bold on yellow]Prod[/]]] Service")]
        [Arguments("Item [[A]] and [[B]]", "A", "Item [[[bold on yellow]A[/]]] and [[B]]")]
        public async Task Should_Produce_Valid_Markup_With_Escaped_Brackets(
            string value, string searchText, string expected)
        {
            // Given, When
            var result = AnsiMarkup.Highlight(value, searchText, _highlightStyle);

            // Then
            await Assert.That(result).IsEqualTo(expected);
        }

        [Test]
        public async Task Should_Highlight_Text_Adjacent_To_Escaped_Brackets()
        {
            // Given
            var value = "MSFT[[Prod]]Service";
            var searchText = "MSFT";

            // When
            var result = AnsiMarkup.Highlight(value, searchText, _highlightStyle);

            // Then
            await Assert.That(() => AnsiMarkup.Parse(result)).ThrowsNothing();
            await Assert.That(result).IsEqualTo("[bold on yellow]MSFT[/][[Prod]]Service");
        }

        [Test]
        public async Task Should_Highlight_Text_After_Escaped_Brackets()
        {
            // Given
            var value = "[[Dev]] Environment";
            var searchText = "Env";

            // When
            var result = AnsiMarkup.Highlight(value, searchText, _highlightStyle);

            // Then
            await Assert.That(() => AnsiMarkup.Parse(result)).ThrowsNothing();
            await Assert.That(result).IsEqualTo("[[Dev]] [bold on yellow]Env[/]ironment");
        }
    }

    public sealed class TheWriteMethod
    {
        [Test]
        public async Task Should_Escape_Markup_Blocks_As_Expected()
        {
            // Given
            var fixture = new AnsiFixture();

            // When
            fixture.Markup.Write("Hello [[ World ]] !");

            // Then
            await Assert.That(fixture.Output).IsEqualTo("Hello [ World ] !");
        }

        [Test]
        [Arguments("[yellow]Hello[/]", "\e[93mHello\e[0m")]
        [Arguments("[yellow]Hello [italic]World[/]![/]", "\e[93mHello \e[0m\e[3;93mWorld\e[0m\e[93m!\e[0m")]
        public async Task Should_Output_Expected_Ansi_For_Markup(string text, string expected)
        {
            // Given
            var fixture = new AnsiFixture();
            fixture.Capabilities.ColorSystem = ColorSystem.Standard;

            // When
            fixture.Markup.Write(text);

            // Then
            await Assert.That(fixture.Output).IsEqualTo(expected);
        }

        [Test]
        public async Task Should_Output_Expected_Ansi_For_Link_With_Url_And_Text()
        {
            // Given
            var fixture = new AnsiFixture();

            // When
            fixture.Markup.Write("[link=https://patriksvensson.se]Click to visit my blog[/]");

            // Then
            await Assert.That(fixture.Output).Matches(
                "\e]8;id=[0-9]*;https:\\/\\/patriksvensson\\.se\e\\\\Click to visit my blog\e]8;;\e\\\\");
        }

        [Test]
        public async Task Should_Output_Expected_Ansi_For_Link_With_Only_Url()
        {
            // Given
            var fixture = new AnsiFixture();

            // When
            fixture.Markup.Write("[link]https://patriksvensson.se[/]");

            // Then
            await Assert.That(fixture.Output).Matches(
                "\e]8;id=[0-9]*;https:\\/\\/patriksvensson\\.se\e\\\\https:\\/\\/patriksvensson\\.se\e]8;;\e\\\\");
        }

        [Test]
        public async Task Should_Output_Expected_Ansi_For_Link_With_Bracket_In_Url_Only()
        {
            // Given
            var fixture = new AnsiFixture();

            // When
            const string Path = "file://c:/temp/[x].txt";
            fixture.Markup.Write($"[link]{AnsiMarkup.Escape(Path)}[/]");

            // Then
            await Assert.That(fixture.Output).Matches(
                "\e]8;id=[0-9]*;file:\\/\\/c:\\/temp\\/\\[x\\].txt\e\\\\file:\\/\\/c:\\/temp\\/\\[x\\].txt\e]8;;\e\\\\");
        }

        [Test]
        public async Task Should_Output_Expected_Ansi_For_Link_With_Bracket_In_Url()
        {
            // Given
            var fixture = new AnsiFixture();
            const string Path = "file://c:/temp/[x].txt";
            var escapedPath = AnsiMarkup.Escape(Path);

            // When
            fixture.Markup.Write($"[link={escapedPath}]{escapedPath}[/]");

            // Then
            await Assert.That(fixture.Output).Matches(
                "\e]8;id=[0-9]*;file:\\/\\/c:\\/temp\\/\\[x\\].txt\e\\\\file:\\/\\/c:\\/temp\\/\\[x\\].txt\e]8;;\e\\\\");
        }

        [Test]
        [Arguments("[yellow]Hello [[ World[/]", "\e[93mHello [ World\e[0m")]
        public async Task Should_Be_Able_To_Escape_Tags(string text, string expected)
        {
            // Given
            var fixture = new AnsiFixture();
            fixture.Capabilities.ColorSystem = ColorSystem.Standard;

            // When
            fixture.Markup.Write(text);

            // Then
            await Assert.That(fixture.Output).IsEqualTo(expected);
        }
    }
}
