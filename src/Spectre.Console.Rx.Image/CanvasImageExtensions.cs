// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Runtime.CompilerServices;
using ImageMagick;

namespace Spectre.Console.Rx;

/// <summary>Contains extension methods for <see cref="CanvasImage"/>.</summary>
public static class CanvasImageExtensions
{
    /// <summary>Configures and mutates a canvas image.</summary>
    /// <param name="image">The canvas image to configure or mutate.</param>
    extension(CanvasImage image)
    {
        /// <summary>Sets the maximum width in image pixels, or clears it when null.</summary>
        /// <param name="maxWidth">The maximum width.</param>
        /// <returns>The canvas image for chaining.</returns>
        public CanvasImage MaxWidth(int? maxWidth)
        {
            ArgumentNullException.ThrowIfNull(image);

            image.MaxWidth = maxWidth;
            return image;
        }

        /// <summary>Clears the maximum width of the rendered image.</summary>
        /// <returns>The canvas image for chaining.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public CanvasImage NoMaxWidth() => image.MaxWidth(null);

        /// <summary>Mutates the underlying Magick.NET image.</summary>
        /// <param name="action">The action that mutates the image.</param>
        /// <returns>The canvas image for chaining.</returns>
        public CanvasImage Mutate(Action<IMagickImage<byte>> action)
        {
            ArgumentNullException.ThrowIfNull(image);
            ArgumentNullException.ThrowIfNull(action);

            action(image.Image);
            return image;
        }

        /// <summary>Uses the Catmull–Rom bicubic filter.</summary>
        /// <returns>The canvas image for chaining.</returns>
        public CanvasImage BicubicResampler()
        {
            ArgumentNullException.ThrowIfNull(image);

            image.Resampler = FilterType.Catrom;
            return image;
        }

        /// <summary>Uses the bilinear triangle filter.</summary>
        /// <returns>The canvas image for chaining.</returns>
        public CanvasImage BilinearResampler()
        {
            ArgumentNullException.ThrowIfNull(image);

            image.Resampler = FilterType.Triangle;
            return image;
        }

        /// <summary>Uses the nearest-neighbor point filter.</summary>
        /// <returns>The canvas image for chaining.</returns>
        public CanvasImage NearestNeighborResampler()
        {
            ArgumentNullException.ThrowIfNull(image);

            image.Resampler = FilterType.Point;
            return image;
        }
    }
}
