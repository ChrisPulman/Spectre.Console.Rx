// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Generic;

using System.Security.Cryptography;

namespace Progress;

/// <summary>Generates random task descriptions.</summary>
public static class DescriptionGenerator
{
    /// <summary>The maximum attempts to generate a unique description.</summary>
    private const int MaximumGenerationAttempts = 25;

    /// <summary>The task action words.</summary>
    private static readonly string[] Verbs = ["Downloading", "Rerouting", "Retriculating", "Collapsing", "Folding", "Solving", "Colliding", "Measuring"];

    /// <summary>The task subject words.</summary>
    private static readonly string[] Nouns = ["internet", "splines", "space", "capacitators", "quarks", "algorithms", "data structures", "spacetime"];

    /// <summary>The descriptions already assigned to tasks.</summary>
    private static readonly HashSet<string> Used = new();

    /// <summary>Tries the generate.</summary>
    /// <param name="name">The name.</param>
    /// <returns>A bool.</returns>
    public static bool TryGenerate(out string name)
    {
        for (var iterations = 0; iterations < MaximumGenerationAttempts; iterations++)
        {
            name = Generate();
            if (Used.Add(name))
            {
                return true;
            }
        }

        name = Generate();
        return false;
    }

    /// <summary>Generates this instance.</summary>
    /// <returns>A string.</returns>
    public static string Generate() =>
        $"{Verbs[RandomNumberGenerator.GetInt32(Verbs.Length)]} {Nouns[RandomNumberGenerator.GetInt32(Nouns.Length)]}";
}
