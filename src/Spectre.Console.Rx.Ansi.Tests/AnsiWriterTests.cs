namespace Spectre.Console.Rx.Ansi.Tests;

public sealed class AnsiWriterTests
{
    [Test]
    public async Task BeginLink_WithoutId_EmitsEmptyParametersField()
    {
        var fixture = new AnsiFixture();

        fixture.Writer.BeginLink("https://spectreconsole.net").Write("Spectre Console").EndLink();

        await Assert.That(fixture.Output).IsEqualTo("\e]8;;https://spectreconsole.net\e\\Spectre Console\e]8;;\e\\");
    }

    [Test]
    public async Task Should_Write_Expected_Ansi()
    {
        // Given
        var fixture = new AnsiFixture();

        // When
        fixture.Writer
            .BeginLink("https://spectreconsole.net", linkId: 123)
            .Decoration(Decoration.Bold | Decoration.Italic)
            .Foreground(Color.Yellow)
            .Write("Spectre Console")
            .ResetStyle()
            .EndLink();

        // Then
        await Assert.That(fixture.Output).IsEqualTo(
            "\e]8;id=123;https://spectreconsole.net\e\\\e[1;3m\e[38;5;11mSpectre Console\e[0m\e]8;;\e\\");
    }

    [Test]
    public async Task Should_Not_Write_Link_If_Not_Supported()
    {
        // Given
        var fixture = new AnsiFixture();
        fixture.Capabilities.Ansi = true;
        fixture.Capabilities.Links = false;

        // When
        fixture.Writer
            .BeginLink("https://spectreconsole.net", linkId: 123)
            .Decoration(Decoration.Bold | Decoration.Italic)
            .Foreground(Color.Yellow)
            .Write("Spectre Console")
            .ResetStyle()
            .EndLink();

        // Then
        await Assert.That(fixture.Output).IsEqualTo("\e[1;3m\e[38;5;11mSpectre Console\e[0m");
    }

    [Test]
    public async Task Should_Not_Write_Ansi_If_Not_Supported()
    {
        // Given
        var fixture = new AnsiFixture();
        fixture.Capabilities.Ansi = false;

        // When
        fixture.Writer
            .BeginLink("https://spectreconsole.net", linkId: 123)
            .Decoration(Decoration.Bold | Decoration.Italic)
            .Foreground(Color.Yellow)
            .Write("Spectre Console")
            .ResetStyle()
            .EndLink();

        // Then
        await Assert.That(fixture.Output).IsEqualTo("Spectre Console");
    }

    public sealed class CursorLeft
    {
        [Test]
        public async Task Should_Write_Correct_Ansi()
        {
            // Given
            var fixture = new AnsiFixture();

            // When
            fixture.Writer.CursorLeft(4);

            // Then
            await Assert.That(fixture.Output).IsEqualTo("\e[4D");
        }

        [Test]
        public async Task Should_Not_Write_Ansi_For_Zero_Steps()
        {
            // Given
            var fixture = new AnsiFixture();

            // When
            fixture.Writer.CursorLeft(0);

            // Then
            await Assert.That(fixture.Output).IsEmpty();
        }
    }

    public sealed class CursorBackward
    {
        [Test]
        public async Task Should_Write_Correct_Ansi()
        {
            // Given
            var fixture = new AnsiFixture();

            // When
            fixture.Writer.CursorBackward(4);

            // Then
            await Assert.That(fixture.Output).IsEqualTo("\e[4D");
        }

        [Test]
        public async Task Should_Not_Write_Ansi_For_Zero_Steps()
        {
            // Given
            var fixture = new AnsiFixture();

            // When
            fixture.Writer.CursorBackward(0);

            // Then
            await Assert.That(fixture.Output).IsEmpty();
        }
    }

    public sealed class CursorRight
    {
        [Test]
        public async Task Should_Write_Correct_Ansi()
        {
            // Given
            var fixture = new AnsiFixture();

            // When
            fixture.Writer.CursorRight(4);

            // Then
            await Assert.That(fixture.Output).IsEqualTo("\e[4C");
        }

        [Test]
        public async Task Should_Not_Write_Ansi_For_Zero_Steps()
        {
            // Given
            var fixture = new AnsiFixture();

            // When
            fixture.Writer.CursorRight(0);

            // Then
            await Assert.That(fixture.Output).IsEmpty();
        }
    }

    public sealed class CursorForward
    {
        [Test]
        public async Task Should_Write_Correct_Ansi()
        {
            // Given
            var fixture = new AnsiFixture();

            // When
            fixture.Writer.CursorForward(4);

            // Then
            await Assert.That(fixture.Output).IsEqualTo("\e[4C");
        }

        [Test]
        public async Task Should_Not_Write_Ansi_For_Zero_Steps()
        {
            // Given
            var fixture = new AnsiFixture();

            // When
            fixture.Writer.CursorForward(0);

            // Then
            await Assert.That(fixture.Output).IsEmpty();
        }
    }

    public sealed class CursorDown
    {
        [Test]
        public async Task Should_Write_Correct_Ansi()
        {
            // Given
            var fixture = new AnsiFixture();

            // When
            fixture.Writer.CursorDown(4);

            // Then
            await Assert.That(fixture.Output).IsEqualTo("\e[4B");
        }

        [Test]
        public async Task Should_Not_Write_Ansi_For_Zero_Steps()
        {
            // Given
            var fixture = new AnsiFixture();

            // When
            fixture.Writer.CursorDown(0);

            // Then
            await Assert.That(fixture.Output).IsEmpty();
        }
    }

    public sealed class CursorUp
    {
        [Test]
        public async Task Should_Write_Correct_Ansi()
        {
            // Given
            var fixture = new AnsiFixture();

            // When
            fixture.Writer.CursorUp(4);

            // Then
            await Assert.That(fixture.Output).IsEqualTo("\e[4A");
        }

        [Test]
        public async Task Should_Not_Write_Ansi_For_Zero_Steps()
        {
            // Given
            var fixture = new AnsiFixture();

            // When
            fixture.Writer.CursorUp(0);

            // Then
            await Assert.That(fixture.Output).IsEmpty();
        }
    }

    public sealed class CursorPosition
    {
        [Test]
        public async Task Should_Write_Correct_Ansi()
        {
            // Given
            var fixture = new AnsiFixture();

            // When
            fixture.Writer.CursorPosition(4, 5);

            // Then
            await Assert.That(fixture.Output).IsEqualTo("\e[4;5H");
        }
    }

    public sealed class CursorHome
    {
        [Test]
        public async Task Should_Write_Correct_Ansi()
        {
            // Given
            var fixture = new AnsiFixture();

            // When
            fixture.Writer.CursorHome();

            // Then
            await Assert.That(fixture.Output).IsEqualTo("\e[H");
        }
    }

    public sealed class EraseInDisplay
    {
        [Test]
        public async Task Should_Write_Correct_Ansi()
        {
            // Given
            var fixture = new AnsiFixture();

            // When
            fixture.Writer.EraseInDisplay(2);

            // Then
            await Assert.That(fixture.Output).IsEqualTo("\e[2J");
        }
    }

    public sealed class ClearScrollback
    {
        [Test]
        public async Task Should_Write_Correct_Ansi()
        {
            // Given
            var fixture = new AnsiFixture();

            // When
            fixture.Writer.ClearScrollback();

            // Then
            await Assert.That(fixture.Output).IsEqualTo("\e[3J");
        }
    }

    public sealed class EraseInLine
    {
        [Test]
        public async Task Should_Write_Correct_Ansi()
        {
            // Given
            var fixture = new AnsiFixture();

            // When
            fixture.Writer.EraseInLine(2);

            // Then
            await Assert.That(fixture.Output).IsEqualTo("\e[2K");
        }
    }

    public sealed class ShowCursor
    {
        [Test]
        public async Task Should_Write_Correct_Ansi()
        {
            // Given
            var fixture = new AnsiFixture();

            // When
            fixture.Writer.ShowCursor();

            // Then
            await Assert.That(fixture.Output).IsEqualTo("\e[?25h");
        }
    }

    public sealed class HideCursor
    {
        [Test]
        public async Task Should_Write_Correct_Ansi()
        {
            // Given
            var fixture = new AnsiFixture();

            // When
            fixture.Writer.HideCursor();

            // Then
            await Assert.That(fixture.Output).IsEqualTo("\e[?25l");
        }
    }

    public sealed class SaveCursor
    {
        [Test]
        public async Task Should_Write_Correct_Ansi_For_Staying_On_Page()
        {
            // Given
            var fixture = new AnsiFixture();

            // When
            fixture.Writer.SaveCursor(true);

            // Then
            await Assert.That(fixture.Output).IsEqualTo("\e[s");
        }

        [Test]
        public async Task Should_Write_Correct_Ansi_For_Not_Staying_On_Page()
        {
            // Given
            var fixture = new AnsiFixture();

            // When
            fixture.Writer.SaveCursor(false);

            // Then
            await Assert.That(fixture.Output).IsEqualTo("\e7");
        }
    }

    public sealed class RestoreCursor
    {
        [Test]
        public async Task Should_Write_Correct_Ansi_For_Staying_On_Page()
        {
            // Given
            var fixture = new AnsiFixture();

            // When
            fixture.Writer.RestoreCursor(true);

            // Then
            await Assert.That(fixture.Output).IsEqualTo("\e[u");
        }

        [Test]
        public async Task Should_Write_Correct_Ansi_For_Not_Staying_On_Page()
        {
            // Given
            var fixture = new AnsiFixture();

            // When
            fixture.Writer.RestoreCursor(false);

            // Then
            await Assert.That(fixture.Output).IsEqualTo("\e8");
        }
    }

    public sealed class CursorHorizontalAbsolute
    {
        [Test]
        public async Task Should_Write_Correct_Ansi()
        {
            // Given
            var fixture = new AnsiFixture();

            // When
            fixture.Writer.CursorHorizontalAbsolute(4);

            // Then
            await Assert.That(fixture.Output).IsEqualTo("\e[4G");
        }
    }

    public sealed class EnterAltScreen
    {
        [Test]
        public async Task Should_Write_Correct_Ansi()
        {
            // Given
            var fixture = new AnsiFixture();

            // When
            fixture.Writer.EnterAltScreen();

            // Then
            await Assert.That(fixture.Output).IsEqualTo("\e[?1049h");
        }
    }

    public sealed class ExitAltScreen
    {
        [Test]
        public async Task Should_Write_Correct_Ansi()
        {
            // Given
            var fixture = new AnsiFixture();

            // When
            fixture.Writer.ExitAltScreen();

            // Then
            await Assert.That(fixture.Output).IsEqualTo("\e[?1049l");
        }
    }

    public sealed class CursorBackwardTabulation
    {
        [Test]
        public async Task Should_Write_Correct_Ansi()
        {
            // Given
            var fixture = new AnsiFixture();

            // When
            fixture.Writer.CursorBackwardTabulation(4);

            // Then
            await Assert.That(fixture.Output).IsEqualTo("\e[4Z");
        }

        [Test]
        public async Task Should_Not_Write_Ansi_For_Zero_Tabs()
        {
            // Given
            var fixture = new AnsiFixture();

            // When
            fixture.Writer.CursorBackwardTabulation(0);

            // Then
            await Assert.That(fixture.Output).IsEmpty();
        }
    }

    public sealed class CursorHorizontalTabulation
    {
        [Test]
        public async Task Should_Write_Correct_Ansi()
        {
            // Given
            var fixture = new AnsiFixture();

            // When
            fixture.Writer.CursorHorizontalTabulation(4);

            // Then
            await Assert.That(fixture.Output).IsEqualTo("\e[4I");
        }

        [Test]
        public async Task Should_Not_Write_Ansi_For_Zero_Tabs()
        {
            // Given
            var fixture = new AnsiFixture();

            // When
            fixture.Writer.CursorHorizontalTabulation(0);

            // Then
            await Assert.That(fixture.Output).IsEmpty();
        }
    }

    public sealed class CursorNextLine
    {
        [Test]
        public async Task Should_Write_Correct_Ansi()
        {
            // Given
            var fixture = new AnsiFixture();

            // When
            fixture.Writer.CursorNextLine(4);

            // Then
            await Assert.That(fixture.Output).IsEqualTo("\e[4E");
        }

        [Test]
        public async Task Should_Not_Write_Ansi_For_Zero_Lines()
        {
            // Given
            var fixture = new AnsiFixture();

            // When
            fixture.Writer.CursorNextLine(0);

            // Then
            await Assert.That(fixture.Output).IsEmpty();
        }
    }

    public sealed class CursorPreviousLine
    {
        [Test]
        public async Task Should_Write_Correct_Ansi()
        {
            // Given
            var fixture = new AnsiFixture();

            // When
            fixture.Writer.CursorPreviousLine(4);

            // Then
            await Assert.That(fixture.Output).IsEqualTo("\e[4F");
        }

        [Test]
        public async Task Should_Not_Write_Ansi_For_Zero_Lines()
        {
            // Given
            var fixture = new AnsiFixture();

            // When
            fixture.Writer.CursorPreviousLine(0);

            // Then
            await Assert.That(fixture.Output).IsEmpty();
        }
    }

    public sealed class Index
    {
        [Test]
        public async Task Should_Write_Correct_Ansi()
        {
            // Given
            var fixture = new AnsiFixture();

            // When
            fixture.Writer.Index();

            // Then
            await Assert.That(fixture.Output).IsEqualTo("\eD");
        }
    }

    public sealed class ReverseIndex
    {
        [Test]
        public async Task Should_Write_Correct_Ansi()
        {
            // Given
            var fixture = new AnsiFixture();

            // When
            fixture.Writer.ReverseIndex();

            // Then
            await Assert.That(fixture.Output).IsEqualTo("\eM");
        }
    }

    public sealed class DeleteCharacter
    {
        [Test]
        public async Task Should_Write_Correct_Ansi()
        {
            // Given
            var fixture = new AnsiFixture();

            // When
            fixture.Writer.DeleteCharacter(4);

            // Then
            await Assert.That(fixture.Output).IsEqualTo("\e[4P");
        }
    }

    public sealed class SetCursorStyle
    {
        [Test]
        public async Task Should_Write_Correct_Ansi()
        {
            // Given
            var fixture = new AnsiFixture();

            // When
            fixture.Writer.SetCursorStyle(3);

            // Then
            await Assert.That(fixture.Output).IsEqualTo("\e[3 q");
        }
    }

    public sealed class DeleteLine
    {
        [Test]
        public async Task Should_Write_Correct_Ansi()
        {
            // Given
            var fixture = new AnsiFixture();

            // When
            fixture.Writer.DeleteLine(3);

            // Then
            await Assert.That(fixture.Output).IsEqualTo("\e[3M");
        }
    }

    public sealed class EraseCharacter
    {
        [Test]
        public async Task Should_Write_Correct_Ansi()
        {
            // Given
            var fixture = new AnsiFixture();

            // When
            fixture.Writer.EraseCharacter(3);

            // Then
            await Assert.That(fixture.Output).IsEqualTo("\e[3X");
        }
    }

    public sealed class InsertCharacter
    {
        [Test]
        public async Task Should_Write_Correct_Ansi()
        {
            // Given
            var fixture = new AnsiFixture();

            // When
            fixture.Writer.InsertCharacter(3);

            // Then
            await Assert.That(fixture.Output).IsEqualTo("\e[3@");
        }
    }

    public sealed class InsertLine
    {
        [Test]
        public async Task Should_Write_Correct_Ansi()
        {
            // Given
            var fixture = new AnsiFixture();

            // When
            fixture.Writer.InsertLine(3);

            // Then
            await Assert.That(fixture.Output).IsEqualTo("\e[3L");
        }
    }

    public sealed class ScrollDown
    {
        [Test]
        public async Task Should_Write_Correct_Ansi()
        {
            // Given
            var fixture = new AnsiFixture();

            // When
            fixture.Writer.ScrollDown(3);

            // Then
            await Assert.That(fixture.Output).IsEqualTo("\e[3T");
        }
    }

    public sealed class ScrollUp
    {
        [Test]
        public async Task Should_Write_Correct_Ansi()
        {
            // Given
            var fixture = new AnsiFixture();

            // When
            fixture.Writer.ScrollUp(3);

            // Then
            await Assert.That(fixture.Output).IsEqualTo("\e[3S");
        }
    }
}
