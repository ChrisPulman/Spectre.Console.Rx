# Testing API reference

NuGet package `Spectre.Console.Rx.Testing`

These declaration excerpts list public types with their public and protected members. Inherited members appear on the declaring type. The reference uses the .NET 11 package assets.

[Return to the user guide](../../README.md)

## `Spectre.Console.Rx.Testing.ShouldlyExtensions`

Provides an extension for chaining actions on a test value.

```csharp
public static class ShouldlyExtensions
{
    public static T? And<T>(this T? item, Action<T?> action);
}
```

## `Spectre.Console.Rx.Testing.StringExtensions`

Contains extensions for String.

```csharp
public static class StringExtensions
{
    public static string NormalizeLineEndings(this string value);
    public static string TrimLines(this string value);
}
```

## `Spectre.Console.Rx.Testing.StyleExtensions`

Contains extensions for Style.

```csharp
public static class StyleExtensions
{
    public static Style SetColor(this Style style, Color color, bool foreground);
}
```

## `Spectre.Console.Rx.Testing.TestCapabilities`

Represents fake capabilities useful in tests.

```csharp
public sealed class TestCapabilities : IReadOnlyCapabilities
{
    public ColorSystem ColorSystem { get; set; }
    public RenderOptions CreateRenderContext(IAnsiConsole console);
    public TestCapabilities();
    public bool AlternateBuffer { get; set; }
    public bool Ansi { get; set; }
    public bool Interactive { get; set; }
    public bool Legacy { get; set; }
    public bool Links { get; set; }
    public bool Unicode { get; set; }
}
```

## `Spectre.Console.Rx.Testing.TestConsole`

A testable console.

```csharp
public sealed class TestConsole : IAnsiConsole, IDisposable
{
    public IAnsiConsoleCursor Cursor { get; }
    public IExclusivityMode ExclusivityMode { get; }
    public IReadOnlyList<string> Lines { get; }
    public Profile Profile { get; }
    public RenderPipeline Pipeline { get; }
    public TestConsole();
    public TestConsoleInput Input { get; }
    public bool EmitAnsiSequences { get; set; }
    public string Output { get; }
    public void Clear(bool home);
    public void Dispose();
    public void Write(IRenderable renderable);
    public void WriteAnsi(Action<AnsiWriter> action);
}
```

## `Spectre.Console.Rx.Testing.TestConsoleExtensions`

Contains extensions for TestConsole.

```csharp
public static class TestConsoleExtensions
{
    public static TestConsole Colors(this TestConsole console, ColorSystem colors);
    public static TestConsole EmitAnsiSequences(this TestConsole console);
    public static TestConsole Height(this TestConsole console, int width);
    public static TestConsole Interactive(this TestConsole console);
    public static TestConsole Size(this TestConsole console, Size size);
    public static TestConsole SupportsAnsi(this TestConsole console, bool enable);
    public static TestConsole SupportsUnicode(this TestConsole console, bool enable);
    public static TestConsole Width(this TestConsole console, int width);
}
```

## `Spectre.Console.Rx.Testing.TestConsoleInput`

Represents a testable console input mechanism.

```csharp
public sealed class TestConsoleInput : IAnsiConsoleInput
{
    public ConsoleKeyInfo? ReadKey(bool intercept);
    public Task<ConsoleKeyInfo?> ReadKeyAsync(bool intercept, CancellationToken cancellationToken);
    public TestConsoleInput();
    public bool IsKeyAvailable();
    public void PushCharacter(char input);
    public void PushKey(ConsoleKey input);
    public void PushKey(ConsoleKeyInfo consoleKeyInfo);
    public void PushText(string input);
    public void PushTextWithEnter(string input);
}
```
