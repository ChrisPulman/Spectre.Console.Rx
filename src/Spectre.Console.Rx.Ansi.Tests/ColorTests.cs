namespace Spectre.Console.Rx.Ansi.Tests;

public sealed class ColorTests
{
    public sealed class TheEqualsMethod
    {
        [Test]
        [Arguments("800080")]
        [Arguments("#800080")]
        public async Task Should_Consider_Color_And_Color_From_Hex_Equal(string color)
        {
            // Given
            var color1 = new Color(128, 0, 128);

            // When
            var color2 = Color.FromHex(color);

            // Then
            await Assert.That(color2).IsEqualTo(color1);
        }

        [Test]
        [Arguments("800080")]
        [Arguments("#800080")]
        public async Task Should_Consider_Color_And_Color_Try_From_Hex_Equal(string color)
        {
            // Given
            var color1 = new Color(128, 0, 128);

            // When
            var result = Color.TryFromHex(color, out var color2);

            // Then
            await Assert.That(result).IsTrue();
            await Assert.That(color2).IsEqualTo(color1);
        }

        [Test]
        [Arguments(null)]
        [Arguments("")]
        [Arguments("#")]
        [Arguments("#80")]
        [Arguments("FOO")]
        public async Task Should_Not_Parse_Non_Color_From_Hex(string? input)
        {
            await Assert.That(() => Color.FromHex(input!)).ThrowsException();
        }

        [Test]
        [Arguments(null)]
        [Arguments("")]
        [Arguments("#")]
        [Arguments("#80")]
        [Arguments("FOO")]
        public async Task Should_Not_Parse_Non_Color_Try_From_Hex(string? input)
        {
            // Given, When
            var result = Color.TryFromHex(input!, out var color);

            // Then
            await Assert.That(result).IsFalse();
            await Assert.That(color).IsEqualTo(Color.Default);
        }

        [Test]
        [Arguments("ffffff")]
        [Arguments("#ffffff")]
        [Arguments("fff")]
        [Arguments("#fff")]
        public async Task Should_Parse_3_Digit_Hex_Colors_From_Hex(string color)
        {
            // Given
            var expected = new Color(255, 255, 255);

            // When
            var result = Color.FromHex(color);

            // Then
            await Assert.That(result).IsEqualTo(expected);
        }

        [Test]
        public async Task Should_Not_Consider_Color_And_Non_Color_Equal()
        {
            // Given
            var color1 = new Color(128, 0, 128);

            // When
            var result = color1.Equals("Foo");

            // Then
            await Assert.That(result).IsFalse();
        }

        [Test]
        public async Task Should_Consider_Same_Colors_Equal_By_Component()
        {
            // Given
            var color1 = new Color(128, 0, 128);
            var color2 = new Color(128, 0, 128);

            // When
            var result = color1.Equals(color2);

            // Then
            await Assert.That(result).IsTrue();
        }

        [Test]
        public async Task Should_Consider_Same_Known_Colors_Equal()
        {
            // Given
            var color1 = Color.Cyan1;
            var color2 = Color.Cyan1;

            // When
            var result = color1.Equals(color2);

            // Then
            await Assert.That(result).IsTrue();
        }

        [Test]
        public async Task Should_Consider_Known_Color_And_Color_With_Same_Components_Equal()
        {
            // Given
            var color1 = Color.Cyan1;
            var color2 = new Color(0, 255, 255);

            // When
            var result = color1.Equals(color2);

            // Then
            await Assert.That(result).IsTrue();
        }

        [Test]
        public async Task Should_Not_Consider_Different_Colors_Equal()
        {
            // Given
            var color1 = new Color(128, 0, 128);
            var color2 = new Color(128, 128, 128);

            // When
            var result = color1.Equals(color2);

            // Then
            await Assert.That(result).IsFalse();
        }

        [Test]
        public async Task Shourd_Not_Consider_Black_And_Default_Colors_Equal()
        {
            // Given
            var color1 = Color.Default;
            var color2 = Color.Black;

            // When
            var result = color1.Equals(color2);

            // Then
            await Assert.That(result).IsFalse();
        }
    }

    public sealed class TheGetHashCodeMethod
    {
        [Test]
        public async Task Should_Return_Same_HashCode_For_Same_Colors()
        {
            // Given
            var color1 = new Color(128, 0, 128);
            var color2 = new Color(128, 0, 128);

            // When
            var hash1 = color1.GetHashCode();
            var hash2 = color2.GetHashCode();

            // Then
            await Assert.That(hash1).IsEqualTo(hash2);
        }

        [Test]
        public async Task Should_Return_Different_HashCode_For_Different_Colors()
        {
            // Given
            var color1 = new Color(128, 0, 128);
            var color2 = new Color(128, 128, 128);

            // When
            var hash1 = color1.GetHashCode();
            var hash2 = color2.GetHashCode();

            // Then
            await Assert.That(hash1).IsNotEqualTo(hash2);
        }
    }

    public sealed class ImplicitConversions
    {
        public sealed class Int32ToColor
        {
            [Test]
            public async Task Should_Return_Expected_Color()
            {
                for (var number = 0; number < 255; number++)
                {
                    // Given, When
                    var result = (Color)number;

                    // Then
                    await Assert.That(result).IsEqualTo(Color.FromInt32(number));
                }
            }

            [Test]
            public async Task Should_Throw_If_Integer_Is_Lower_Than_Zero()
            {
                await Assert.That(() => (Color)(-1))
                    .ThrowsExactly<InvalidOperationException>()
                    .WithMessage("Color number must be between 0 and 255");
            }

            [Test]
            public async Task Should_Throw_If_Integer_Is_Higher_Than_255()
            {
                await Assert.That(() => (Color)256)
                    .ThrowsExactly<InvalidOperationException>()
                    .WithMessage("Color number must be between 0 and 255");
            }
        }

        public sealed class ConsoleColorToColor
        {
            [Test]
            [Arguments(ConsoleColor.Black, 0)]
            [Arguments(ConsoleColor.DarkRed, 1)]
            [Arguments(ConsoleColor.DarkGreen, 2)]
            [Arguments(ConsoleColor.DarkYellow, 3)]
            [Arguments(ConsoleColor.DarkBlue, 4)]
            [Arguments(ConsoleColor.DarkMagenta, 5)]
            [Arguments(ConsoleColor.DarkCyan, 6)]
            [Arguments(ConsoleColor.Gray, 7)]
            [Arguments(ConsoleColor.DarkGray, 8)]
            [Arguments(ConsoleColor.Red, 9)]
            [Arguments(ConsoleColor.Green, 10)]
            [Arguments(ConsoleColor.Yellow, 11)]
            [Arguments(ConsoleColor.Blue, 12)]
            [Arguments(ConsoleColor.Magenta, 13)]
            [Arguments(ConsoleColor.Cyan, 14)]
            [Arguments(ConsoleColor.White, 15)]
            public async Task Should_Return_Expected_Color(ConsoleColor color, int expected)
            {
                // Given, When
                var result = (Color)color;

                // Then
                await Assert.That(result).IsEqualTo(Color.FromInt32(expected));
            }
        }

        public sealed class ColorToConsoleColor
        {
            [Test]
            [Arguments(0, ConsoleColor.Black)]
            [Arguments(1, ConsoleColor.DarkRed)]
            [Arguments(2, ConsoleColor.DarkGreen)]
            [Arguments(3, ConsoleColor.DarkYellow)]
            [Arguments(4, ConsoleColor.DarkBlue)]
            [Arguments(5, ConsoleColor.DarkMagenta)]
            [Arguments(6, ConsoleColor.DarkCyan)]
            [Arguments(7, ConsoleColor.Gray)]
            [Arguments(8, ConsoleColor.DarkGray)]
            [Arguments(9, ConsoleColor.Red)]
            [Arguments(10, ConsoleColor.Green)]
            [Arguments(11, ConsoleColor.Yellow)]
            [Arguments(12, ConsoleColor.Blue)]
            [Arguments(13, ConsoleColor.Magenta)]
            [Arguments(14, ConsoleColor.Cyan)]
            [Arguments(15, ConsoleColor.White)]
            public async Task Should_Return_Expected_ConsoleColor_For_Known_Color(int color, ConsoleColor expected)
            {
                // Given, When
                var result = (ConsoleColor)Color.FromInt32(color);

                // Then
                await Assert.That(result).IsEqualTo(expected);
            }
        }
    }

    public sealed class TheToMarkupMethod
    {
        [Test]
        public async Task Should_Return_Expected_Markup_For_Default_Color()
        {
            // Given, When
            var result = Color.Default.ToMarkup();

            // Then
            await Assert.That(result).IsEqualTo("default");
        }

        [Test]
        public async Task Should_Return_Expected_Markup_For_Known_Color()
        {
            // Given, When
            var result = Color.Red.ToMarkup();

            // Then
            await Assert.That(result).IsEqualTo("red");
        }

        [Test]
        public async Task Should_Return_Expected_Markup_For_Custom_Color()
        {
            // Given, When
            var result = new Color(255, 1, 12).ToMarkup();

            // Then
            await Assert.That(result).IsEqualTo("#FF010C");
        }
    }

    public sealed class TheToStringMethod
    {
        [Test]
        public async Task Should_Return_Color_Name_For_Known_Colors()
        {
            // Given, When
            var name = Color.Fuchsia.ToString();

            // Then
            await Assert.That(name).IsEqualTo("fuchsia");
        }

        [Test]
        public async Task Should_Return_Hex_String_For_Unknown_Colors()
        {
            // Given, When
            var name = new Color(128, 0, 128).ToString();

            // Then
            await Assert.That(name).IsEqualTo("#800080 (RGB=128,0,128)");
        }
    }
}
