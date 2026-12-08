// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using ImageMagick;
using Spectre.Console.Rx.Rendering;

namespace Spectre.Console.Rx;

/// <summary>Represents a renderable image.</summary>
[DebuggerDisplay("{Width} x {Height}")]
public sealed class CanvasImage : Renderable, IDisposable
{
    /// <summary>The number of console cells occupied by one non-Unicode pixel.</summary>
    private const int AsciiCellsPerPixel = 2;

    /// <summary>The number of channels in the decoded RGBA pixel buffer.</summary>
    private const int RgbaChannelsPerPixel = 4;

    /// <summary>Initializes a new instance of the <see cref="CanvasImage"/> class.</summary>
    /// <param name="filename">The image filename.</param>
    public CanvasImage(string filename)
    {
        using var stream = File.OpenRead(filename);
        Image = new MagickImage(stream);
    }

    /// <summary>Initializes a new instance of the <see cref="CanvasImage"/> class.</summary>
    /// <param name="data">The encoded image bytes.</param>
    public CanvasImage(ReadOnlySpan<byte> data)
#if NETFRAMEWORK
        => Image = new MagickImage(data.ToArray());
#else
        => Image = new MagickImage(data);
#endif

    /// <summary>Initializes a new instance of the <see cref="CanvasImage"/> class.</summary>
    /// <param name="data">The stream containing the encoded image.</param>
    public CanvasImage(Stream data) => Image = new MagickImage(data);

    /// <summary>Gets the source image width.</summary>
    public int Width => checked((int)Image.Width);

    /// <summary>Gets the source image height.</summary>
    public int Height => checked((int)Image.Height);

    /// <summary>Gets or sets the maximum rendered width in image pixels.</summary>
    public int? MaxWidth { get; set; }

    /// <summary>Gets or sets the scaling filter. Defaults to Catmull–Rom bicubic.</summary>
    public FilterType? Resampler { get; set; }

    /// <summary>Gets the decoded image owned by this canvas.</summary>
    internal IMagickImage<byte> Image { get; }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Dispose() => Image.Dispose();

    /// <inheritdoc/>
    protected override Measurement Measure(RenderOptions options, int maxWidth)
    {
        var cellsPerPixel = options.Unicode ? 1 : AsciiCellsPerPixel;
        var (width, _) = GetRenderSize(maxWidth, cellsPerPixel);
        return new(width * cellsPerPixel, width * cellsPerPixel);
    }

    /// <inheritdoc/>
    protected override IEnumerable<Segment> Render(RenderOptions options, int maxWidth)
    {
        var (width, height) = GetRenderSize(maxWidth, options.Unicode ? 1 : AsciiCellsPerPixel);
        if (width == 0 || height == 0)
        {
            return [];
        }

        if (width == Width && height == Height)
        {
            return RenderImage(Image, options, maxWidth, width, height);
        }

        using var resized = Image.Clone();
        resized.FilterType = Resampler ?? FilterType.Catrom;
        resized.Resize(new MagickGeometry((uint)width, (uint)height) { IgnoreAspectRatio = true });
        return RenderImage(resized, options, maxWidth, width, height);
    }

    /// <summary>Copies the decoded pixels into the console canvas, preserving transparency.</summary>
    /// <param name="image">The decoded image at the render size.</param>
    /// <param name="options">The render options.</param>
    /// <param name="maxWidth">The available console width.</param>
    /// <param name="width">The image width in pixels.</param>
    /// <param name="height">The image height in pixels.</param>
    /// <returns>The console canvas segments.</returns>
    /// <exception cref="InvalidOperationException">The decoder could not export the pixels.</exception>
    private static IEnumerable<Segment> RenderImage(
        IMagickImage<byte> image,
        RenderOptions options,
        int maxWidth,
        int width,
        int height)
    {
        using var pixels = image.GetPixels();
        var rgba = pixels.ToByteArray(PixelMapping.RGBA)
            ?? throw new InvalidOperationException("Could not read the image pixels.");
        var canvas = new Canvas(width, height) { Scale = false };

        var offset = 0;
        for (var y = 0; y < height; y++)
        {
            for (var x = 0; x < width; x++, offset += RgbaChannelsPerPixel)
            {
                if (rgba.AsSpan(offset, RgbaChannelsPerPixel) is [var red, var green, var blue, > 0])
                {
                    _ = canvas.SetPixel(x, y, new(red, green, blue));
                }
            }
        }

        return ((IRenderable)canvas).Render(options, maxWidth);
    }

    /// <summary>Fits the image to the available width while preserving its aspect ratio.</summary>
    /// <param name="maxWidth">The available console width.</param>
    /// <param name="cellsPerPixel">The number of console cells used by each image pixel.</param>
    /// <returns>The resulting image dimensions in pixels.</returns>
    private (int Width, int Height) GetRenderSize(int maxWidth, int cellsPerPixel)
    {
        var sourceWidth = Width;
        var width = Math.Max(0, Math.Min(MaxWidth ?? sourceWidth, maxWidth / cellsPerPixel));
        var height = checked((int)(((long)Height * width) / sourceWidth));
        return (width, height);
    }
}
