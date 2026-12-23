# Source generator API reference

NuGet package `Rx.Spectre.Console.SourceGenerator`

These Roslyn components run during compilation. See the [generator guide](../../README.md#source-generator) for their inputs and installation.

[Return to the user guide](../../README.md)

## `Spectre.Console.Rx.SourceGenerator.Colors.ColorGenerator`

```csharp
public class ColorGenerator : IIncrementalGenerator
{
    public ColorGenerator();
    public void Initialize(IncrementalGeneratorInitializationContext context);
}
```

## `Spectre.Console.Rx.SourceGenerator.Emojis.EmojiGenerator`

```csharp
public class EmojiGenerator : IIncrementalGenerator
{
    public EmojiGenerator();
    public void Initialize(IncrementalGeneratorInitializationContext context);
}
```

## `Spectre.Console.Rx.SourceGenerator.Spinners.SpinnerGenerator`

```csharp
public class SpinnerGenerator : IIncrementalGenerator
{
    public SpinnerGenerator();
    public void Initialize(IncrementalGeneratorInitializationContext context);
}
```
