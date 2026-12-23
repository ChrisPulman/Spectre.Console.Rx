# ANSI API reference

NuGet package `Rx.Spectre.Console.Ansi`

These declaration excerpts list public types with their public and protected members. Inherited members appear on the declaring type. The reference uses the .NET 11 package assets.

[Return to the user guide](../../README.md)

## `Spectre.Console.Rx.AnsiCapabilities`

Represents ANSI capabilities.

```csharp
public class AnsiCapabilities : IReadOnlyAnsiCapabilities
{
    public AnsiCapabilities();
    public ColorSystem ColorSystem { get; set; }
    public bool AlternateBuffer { get; set; }
    public bool Ansi { get; set; }
    public bool Links { get; set; }
    public static AnsiCapabilities Create(TextWriter writer);
    public static AnsiCapabilities Create(TextWriter writer, AnsiWriterSettings settings);
}
```

## `Spectre.Console.Rx.AnsiMarkup`

Utility used for working with markup text.

```csharp
public sealed class AnsiMarkup
{
    public AnsiMarkup(AnsiWriter writer);
    public static IEnumerable<AnsiMarkupSegment> Parse(string markup, Style? style = default);
    public static string Escape(string? markup);
    public static string Highlight(string markup, string query, Style style);
    public static string Remove(string? markup);
    public void Write(string markup, Style? style = default);
    public void WriteLine(string markup);
}
```

## `Spectre.Console.Rx.AnsiMarkupSegment`

Represents a markup segment.

```csharp
public sealed class AnsiMarkupSegment
{
    public AnsiMarkupSegment(string text, Style style, Link? link);
    public Link? Link { get; }
    public Style Style { get; }
    public override string ToString();
    public string Text { get; }
}
```

## `Spectre.Console.Rx.AnsiSupport`

Determines ANSI escape sequence support.

```csharp
public enum AnsiSupport
{
    Detect = 0,
    No = 2,
    Yes = 1,
}
```

## `Spectre.Console.Rx.AnsiWriter`

Represents an ANSI writer, capable of outputting ANSI/VT escape sequences.

```csharp
public sealed class AnsiWriter
{
    public AnsiWriter Background(Color color);
    public AnsiWriter BeginLink(Link link);
    public AnsiWriter BeginLink(string link, int? linkId = default);
    public AnsiWriter ClearScrollback();
    public AnsiWriter CursorBackward(int steps);
    public AnsiWriter CursorBackwardTabulation(int tabs = 1);
    public AnsiWriter CursorDown(int steps);
    public AnsiWriter CursorForward(int steps);
    public AnsiWriter CursorHome();
    public AnsiWriter CursorHorizontalAbsolute(int position);
    public AnsiWriter CursorHorizontalTabulation(int tabs = 1);
    public AnsiWriter CursorLeft(int steps);
    public AnsiWriter CursorNextLine(int lines = 1);
    public AnsiWriter CursorPosition(int row, int column);
    public AnsiWriter CursorPreviousLine(int lines = 1);
    public AnsiWriter CursorRight(int steps);
    public AnsiWriter CursorUp(int steps);
    public AnsiWriter Decoration(Decoration decoration);
    public AnsiWriter DeleteCharacter(int characters = 1);
    public AnsiWriter DeleteLine(int lines = 0);
    public AnsiWriter EndLink();
    public AnsiWriter EnterAltScreen();
    public AnsiWriter EraseCharacter(int characters = 1);
    public AnsiWriter EraseInDisplay(int mode = 0);
    public AnsiWriter EraseInLine(int mode = 0);
    public AnsiWriter ExitAltScreen();
    public AnsiWriter Foreground(Color color);
    public AnsiWriter HideCursor();
    public AnsiWriter Index();
    public AnsiWriter InsertCharacter(int characters = 1);
    public AnsiWriter InsertLine(int lines = 1);
    public AnsiWriter ResetStyle();
    public AnsiWriter RestoreCursor(bool stayOnPage = true);
    public AnsiWriter ReverseIndex();
    public AnsiWriter SaveCursor(bool stayOnPage = true);
    public AnsiWriter ScrollDown(int lines = 1);
    public AnsiWriter ScrollUp(int lines = 1);
    public AnsiWriter SetCursorStyle(int style = 0);
    public AnsiWriter ShowCursor();
    public AnsiWriter Style(Style style, Link? link = null);
    public AnsiWriter Write(int value);
    public AnsiWriter Write(string text);
    public AnsiWriter Write(string text, Style style, Link? link = null);
    public AnsiWriter WriteLine();
    public AnsiWriter WriteLine(string text);
    public AnsiWriter WriteLine(string text, Style style, Link? link = null);
    public AnsiWriter(TextWriter output);
    public AnsiWriter(TextWriter output, AnsiCapabilities capabilities);
    public IReadOnlyAnsiCapabilities Capabilities { get; set; }
}
```

## `Spectre.Console.Rx.AnsiWriterSettings`

Represents settings for AnsiWriter.

```csharp
public sealed class AnsiWriterSettings
{
    public AnsiSupport Ansi { get; init; }
    public AnsiWriterSettings();
    public ColorSystemSupport ColorSystem { get; init; }
}
```

## `Spectre.Console.Rx.Color`

Represents a color.

```csharp
public struct Color : IEquatable<Color>
{
    public Color Blend(Color other, float factor);
    public Color ExactOrClosest(ColorSystem system);
    public Color(byte red, byte green, byte blue);
    public bool Equals(Color other);
    public byte B { get; }
    public byte G { get; }
    public byte R { get; }
    public override bool Equals(object? obj);
    public override int GetHashCode();
    public override string ToString();
    public static Color Aqua { get; }
    public static Color Aquamarine1 { get; }
    public static Color Aquamarine1_1 { get; }
    public static Color Aquamarine3 { get; }
    public static Color Black { get; }
    public static Color Blue { get; }
    public static Color Blue1 { get; }
    public static Color Blue3 { get; }
    public static Color Blue3_1 { get; }
    public static Color BlueViolet { get; }
    public static Color CadetBlue { get; }
    public static Color CadetBlue_1 { get; }
    public static Color Chartreuse1 { get; }
    public static Color Chartreuse2 { get; }
    public static Color Chartreuse2_1 { get; }
    public static Color Chartreuse3 { get; }
    public static Color Chartreuse3_1 { get; }
    public static Color Chartreuse4 { get; }
    public static Color CornflowerBlue { get; }
    public static Color Cornsilk1 { get; }
    public static Color Cyan { get; }
    public static Color Cyan1 { get; }
    public static Color Cyan2 { get; }
    public static Color Cyan3 { get; }
    public static Color DarkBlue { get; }
    public static Color DarkCyan { get; }
    public static Color DarkGoldenrod { get; }
    public static Color DarkGreen { get; }
    public static Color DarkKhaki { get; }
    public static Color DarkMagenta { get; }
    public static Color DarkMagenta_1 { get; }
    public static Color DarkOliveGreen1 { get; }
    public static Color DarkOliveGreen1_1 { get; }
    public static Color DarkOliveGreen2 { get; }
    public static Color DarkOliveGreen3 { get; }
    public static Color DarkOliveGreen3_1 { get; }
    public static Color DarkOliveGreen3_2 { get; }
    public static Color DarkOrange { get; }
    public static Color DarkOrange3 { get; }
    public static Color DarkOrange3_1 { get; }
    public static Color DarkRed { get; }
    public static Color DarkRed_1 { get; }
    public static Color DarkSeaGreen { get; }
    public static Color DarkSeaGreen1 { get; }
    public static Color DarkSeaGreen1_1 { get; }
    public static Color DarkSeaGreen2 { get; }
    public static Color DarkSeaGreen2_1 { get; }
    public static Color DarkSeaGreen3 { get; }
    public static Color DarkSeaGreen3_1 { get; }
    public static Color DarkSeaGreen4 { get; }
    public static Color DarkSeaGreen4_1 { get; }
    public static Color DarkSlateGray1 { get; }
    public static Color DarkSlateGray2 { get; }
    public static Color DarkSlateGray3 { get; }
    public static Color DarkTurquoise { get; }
    public static Color DarkViolet { get; }
    public static Color DarkViolet_1 { get; }
    public static Color DeepPink1 { get; }
    public static Color DeepPink1_1 { get; }
    public static Color DeepPink2 { get; }
    public static Color DeepPink3 { get; }
    public static Color DeepPink3_1 { get; }
    public static Color DeepPink4 { get; }
    public static Color DeepPink4_1 { get; }
    public static Color DeepPink4_2 { get; }
    public static Color DeepSkyBlue1 { get; }
    public static Color DeepSkyBlue2 { get; }
    public static Color DeepSkyBlue3 { get; }
    public static Color DeepSkyBlue3_1 { get; }
    public static Color DeepSkyBlue4 { get; }
    public static Color DeepSkyBlue4_1 { get; }
    public static Color DeepSkyBlue4_2 { get; }
    public static Color Default { get; }
    public static Color DodgerBlue1 { get; }
    public static Color DodgerBlue2 { get; }
    public static Color DodgerBlue3 { get; }
    public static Color FromConsoleColor(ConsoleColor color);
    public static Color FromHex(string hex);
    public static Color FromInt32(int number);
    public static Color Fuchsia { get; }
    public static Color Gold1 { get; }
    public static Color Gold3 { get; }
    public static Color Gold3_1 { get; }
    public static Color Gray { get; }
    public static Color Gray0 { get; }
    public static Color Gray100 { get; }
    public static Color Gray11 { get; }
    public static Color Gray15 { get; }
    public static Color Gray19 { get; }
    public static Color Gray23 { get; }
    public static Color Gray27 { get; }
    public static Color Gray3 { get; }
    public static Color Gray30 { get; }
    public static Color Gray35 { get; }
    public static Color Gray37 { get; }
    public static Color Gray39 { get; }
    public static Color Gray42 { get; }
    public static Color Gray46 { get; }
    public static Color Gray50 { get; }
    public static Color Gray53 { get; }
    public static Color Gray54 { get; }
    public static Color Gray58 { get; }
    public static Color Gray62 { get; }
    public static Color Gray63 { get; }
    public static Color Gray66 { get; }
    public static Color Gray69 { get; }
    public static Color Gray7 { get; }
    public static Color Gray70 { get; }
    public static Color Gray74 { get; }
    public static Color Gray78 { get; }
    public static Color Gray82 { get; }
    public static Color Gray84 { get; }
    public static Color Gray85 { get; }
    public static Color Gray89 { get; }
    public static Color Gray93 { get; }
    public static Color Green { get; }
    public static Color Green1 { get; }
    public static Color Green3 { get; }
    public static Color Green3_1 { get; }
    public static Color Green4 { get; }
    public static Color GreenYellow { get; }
    public static Color Grey { get; }
    public static Color Grey0 { get; }
    public static Color Grey100 { get; }
    public static Color Grey11 { get; }
    public static Color Grey15 { get; }
    public static Color Grey19 { get; }
    public static Color Grey23 { get; }
    public static Color Grey27 { get; }
    public static Color Grey3 { get; }
    public static Color Grey30 { get; }
    public static Color Grey35 { get; }
    public static Color Grey37 { get; }
    public static Color Grey39 { get; }
    public static Color Grey42 { get; }
    public static Color Grey46 { get; }
    public static Color Grey50 { get; }
    public static Color Grey53 { get; }
    public static Color Grey54 { get; }
    public static Color Grey58 { get; }
    public static Color Grey62 { get; }
    public static Color Grey63 { get; }
    public static Color Grey66 { get; }
    public static Color Grey69 { get; }
    public static Color Grey7 { get; }
    public static Color Grey70 { get; }
    public static Color Grey74 { get; }
    public static Color Grey78 { get; }
    public static Color Grey82 { get; }
    public static Color Grey84 { get; }
    public static Color Grey85 { get; }
    public static Color Grey89 { get; }
    public static Color Grey93 { get; }
    public static Color Honeydew2 { get; }
    public static Color HotPink { get; }
    public static Color HotPink2 { get; }
    public static Color HotPink3 { get; }
    public static Color HotPink3_1 { get; }
    public static Color HotPink_1 { get; }
    public static Color IndianRed { get; }
    public static Color IndianRed1 { get; }
    public static Color IndianRed1_1 { get; }
    public static Color IndianRed_1 { get; }
    public static Color Khaki1 { get; }
    public static Color Khaki3 { get; }
    public static Color LightCoral { get; }
    public static Color LightCyan1 { get; }
    public static Color LightCyan3 { get; }
    public static Color LightGoldenrod1 { get; }
    public static Color LightGoldenrod2 { get; }
    public static Color LightGoldenrod2_1 { get; }
    public static Color LightGoldenrod2_2 { get; }
    public static Color LightGoldenrod3 { get; }
    public static Color LightGreen { get; }
    public static Color LightGreen_1 { get; }
    public static Color LightPink1 { get; }
    public static Color LightPink3 { get; }
    public static Color LightPink4 { get; }
    public static Color LightSalmon1 { get; }
    public static Color LightSalmon3 { get; }
    public static Color LightSalmon3_1 { get; }
    public static Color LightSeaGreen { get; }
    public static Color LightSkyBlue1 { get; }
    public static Color LightSkyBlue3 { get; }
    public static Color LightSkyBlue3_1 { get; }
    public static Color LightSlateBlue { get; }
    public static Color LightSlateGrey { get; }
    public static Color LightSteelBlue { get; }
    public static Color LightSteelBlue1 { get; }
    public static Color LightSteelBlue3 { get; }
    public static Color LightYellow3 { get; }
    public static Color Lime { get; }
    public static Color Magenta { get; }
    public static Color Magenta1 { get; }
    public static Color Magenta2 { get; }
    public static Color Magenta2_1 { get; }
    public static Color Magenta3 { get; }
    public static Color Magenta3_1 { get; }
    public static Color Magenta3_2 { get; }
    public static Color Maroon { get; }
    public static Color MediumOrchid { get; }
    public static Color MediumOrchid1 { get; }
    public static Color MediumOrchid1_1 { get; }
    public static Color MediumOrchid3 { get; }
    public static Color MediumPurple { get; }
    public static Color MediumPurple1 { get; }
    public static Color MediumPurple2 { get; }
    public static Color MediumPurple2_1 { get; }
    public static Color MediumPurple3 { get; }
    public static Color MediumPurple3_1 { get; }
    public static Color MediumPurple4 { get; }
    public static Color MediumSpringGreen { get; }
    public static Color MediumTurquoise { get; }
    public static Color MediumVioletRed { get; }
    public static Color MistyRose1 { get; }
    public static Color MistyRose3 { get; }
    public static Color NavajoWhite1 { get; }
    public static Color NavajoWhite3 { get; }
    public static Color Navy { get; }
    public static Color NavyBlue { get; }
    public static Color Olive { get; }
    public static Color Orange1 { get; }
    public static Color Orange3 { get; }
    public static Color Orange4 { get; }
    public static Color Orange4_1 { get; }
    public static Color OrangeRed1 { get; }
    public static Color Orchid { get; }
    public static Color Orchid1 { get; }
    public static Color Orchid2 { get; }
    public static Color PaleGreen1 { get; }
    public static Color PaleGreen1_1 { get; }
    public static Color PaleGreen3 { get; }
    public static Color PaleGreen3_1 { get; }
    public static Color PaleTurquoise1 { get; }
    public static Color PaleTurquoise4 { get; }
    public static Color PaleVioletRed1 { get; }
    public static Color Pink1 { get; }
    public static Color Pink3 { get; }
    public static Color Plum1 { get; }
    public static Color Plum2 { get; }
    public static Color Plum3 { get; }
    public static Color Plum4 { get; }
    public static Color Purple { get; }
    public static Color Purple3 { get; }
    public static Color Purple4 { get; }
    public static Color Purple4_1 { get; }
    public static Color Purple_1 { get; }
    public static Color Purple_2 { get; }
    public static Color Red { get; }
    public static Color Red1 { get; }
    public static Color Red3 { get; }
    public static Color Red3_1 { get; }
    public static Color RosyBrown { get; }
    public static Color RoyalBlue1 { get; }
    public static Color Salmon1 { get; }
    public static Color SandyBrown { get; }
    public static Color SeaGreen1 { get; }
    public static Color SeaGreen1_1 { get; }
    public static Color SeaGreen2 { get; }
    public static Color SeaGreen3 { get; }
    public static Color Silver { get; }
    public static Color SkyBlue1 { get; }
    public static Color SkyBlue2 { get; }
    public static Color SkyBlue3 { get; }
    public static Color SlateBlue1 { get; }
    public static Color SlateBlue3 { get; }
    public static Color SlateBlue3_1 { get; }
    public static Color SpringGreen1 { get; }
    public static Color SpringGreen2 { get; }
    public static Color SpringGreen2_1 { get; }
    public static Color SpringGreen3 { get; }
    public static Color SpringGreen3_1 { get; }
    public static Color SpringGreen4 { get; }
    public static Color SteelBlue { get; }
    public static Color SteelBlue1 { get; }
    public static Color SteelBlue1_1 { get; }
    public static Color SteelBlue3 { get; }
    public static Color Tan { get; }
    public static Color Teal { get; }
    public static Color Thistle1 { get; }
    public static Color Thistle3 { get; }
    public static Color Turquoise2 { get; }
    public static Color Turquoise4 { get; }
    public static Color Violet { get; }
    public static Color Wheat1 { get; }
    public static Color Wheat4 { get; }
    public static Color White { get; }
    public static Color Yellow { get; }
    public static Color Yellow1 { get; }
    public static Color Yellow2 { get; }
    public static Color Yellow3 { get; }
    public static Color Yellow3_1 { get; }
    public static Color Yellow4 { get; }
    public static Color Yellow4_1 { get; }
    public static implicit operator Color(ConsoleColor color);
    public static implicit operator Color(int number);
    public static Color? FromName(string name);
    public static ConsoleColor ToConsoleColor(Color color);
    public static implicit operator ConsoleColor(Color color);
    public static bool TryFromHex(string hex, out Color color);
    public static bool operator ==(Color left, Color right);
    public static bool operator !=(Color left, Color right);
    public string ToHex();
    public string ToMarkup();
}
```

## `Spectre.Console.Rx.ColorSystem`

Represents a color system.

```csharp
public enum ColorSystem
{
    EightBit = 3,
    Legacy = 1,
    NoColors = 0,
    Standard = 2,
    TrueColor = 4,
}
```

## `Spectre.Console.Rx.ColorSystemSupport`

Determines what color system should be used.

```csharp
public enum ColorSystemSupport
{
    Detect = -1,
    EightBit = 3,
    Legacy = 1,
    NoColors = 0,
    Standard = 2,
    TrueColor = 4,
}
```

## `Spectre.Console.Rx.Decoration`

Represents text decoration.

```csharp
public enum Decoration
{
    Bold = 1,
    Conceal = 32,
    Dim = 2,
    Invert = 16,
    Italic = 4,
    None = 0,
    RapidBlink = 128,
    SlowBlink = 64,
    Strikethrough = 256,
    Underline = 8,
}
```

## `Spectre.Console.Rx.IReadOnlyAnsiCapabilities`

Represents read-only ANSI capabilities.

```csharp
public interface IReadOnlyAnsiCapabilities
{
    public ColorSystem ColorSystem { get; }
    public bool AlternateBuffer { get; }
    public bool Ansi { get; }
    public bool Links { get; }
}
```

## `Spectre.Console.Rx.Link`

Represents a link.

```csharp
public sealed class Link : IEquatable<Link>
{
    public Link(string url);
    public bool Equals(Link? other);
    public int? Id { get; }
    public override bool Equals(object? obj);
    public override int GetHashCode();
    public string Url { get; }
}
```

## `Spectre.Console.Rx.StringExtensions`

Contains extension methods for String.

```csharp
public static class StringExtensions
{
    public static string EscapeMarkup(this string? text);
    public static string RemoveMarkup(this string? text);
}
```

## `Spectre.Console.Rx.Style`

Represents color and text decoration.

```csharp
public struct Style : IEquatable<Style>
{
    public Color Background { get; init; }
    public Color Foreground { get; init; }
    public Decoration Decoration { get; init; }
    public Style Combine(Style other);
    public Style();
    public Style(Color? foreground = default, Color? background = default, Decoration? decoration = default);
    public bool Equals(Style other);
    public override bool Equals(object obj);
    public override int GetHashCode();
    public override string ToString();
    public static Style Parse(string text);
    public static Style Plain { get; }
    public static implicit operator Style(Color color);
    public static implicit operator Style(string style);
    public static bool TryParse(string text, out Style result);
    public static bool operator ==(Style left, Style right);
    public static bool operator !=(Style left, Style right);
    public string ToMarkup();
}
```

## `Spectre.Console.Rx.StyleExtensions`

Contains extension methods for Style.

```csharp
public static class StyleExtensions
{
    public static Style Background(this Style style, Color color);
    public static Style Decoration(this Style style, Decoration decoration);
    public static Style Foreground(this Style style, Color color);
}
```

## `Spectre.Console.Rx.SystemConsoleExtensions`

Contains extension methods for Console.

```csharp
public static class SystemConsoleExtensions
{
    extension(System.Console)
    {
        public static void Ansi(Action<AnsiWriter> action);
        public static void Markup(string markup);
        public static void MarkupLine(string markup);
    }
}
```

These static extension members require .NET 10 or later and C# 14 or later.
