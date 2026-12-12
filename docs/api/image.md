# Image API reference

NuGet package `Spectre.Console.Rx.Image`

These declaration excerpts list public types with their public and protected members. Inherited members appear on the declaring type. The reference uses the .NET 11 package assets.

[Return to the user guide](../../README.md)

## `Spectre.Console.Rx.CanvasImage`

Represents a renderable image.

```csharp
public sealed class CanvasImage : IDisposable, Renderable
{
    protected override IEnumerable<Segment> Render(RenderOptions options, int maxWidth);
    protected override Measurement Measure(RenderOptions options, int maxWidth);
    public CanvasImage(ReadOnlySpan<byte> data);
    public CanvasImage(Stream data);
    public CanvasImage(string filename);
    public FilterType? Resampler { get; set; }
    public int Height { get; }
    public int Width { get; }
    public int? MaxWidth { get; set; }
    public void Dispose();
}
```

## `Spectre.Console.Rx.CanvasImageExtensions`

Contains extension methods for CanvasImage.

```csharp
public static class CanvasImageExtensions
{
    public static CanvasImage BicubicResampler(this CanvasImage image);
    public static CanvasImage BilinearResampler(this CanvasImage image);
    public static CanvasImage MaxWidth(this CanvasImage image, int? maxWidth);
    public static CanvasImage Mutate(this CanvasImage image, Action<IMagickImage<byte>> action);
    public static CanvasImage NearestNeighborResampler(this CanvasImage image);
    public static CanvasImage NoMaxWidth(this CanvasImage image);
}
```
