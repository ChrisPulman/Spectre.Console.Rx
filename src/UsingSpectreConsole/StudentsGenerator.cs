// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Text.Json;

namespace UsingSpectreDotConsole;

/// <summary>Generates sample students for console demonstrations.</summary>
public static class StudentsGenerator
{
    /// <summary>Sabrina's age in the sample data.</summary>
    private const int SabrinaAge = 18;

    /// <summary>Michael's age in the sample data.</summary>
    private const int MichaelAge = 23;

    /// <summary>Joe's age in the sample data.</summary>
    private const int JoeAge = 27;

    /// <summary>Michael's identifier in the sample data.</summary>
    private const int MichaelId = 2;

    /// <summary>Joe's identifier in the sample data.</summary>
    private const int JoeId = 3;

    /// <summary>Hunter's identifier in the sample data.</summary>
    private const int HunterId = 5;

    /// <summary>The delay between streamed students, in milliseconds.</summary>
    private const int StreamingDelayMilliseconds = 1000;

    /// <summary>Sabrina's identifier in the sample data.</summary>
    private const int SabrinaId = 4;

    /// <summary>The shared age of Julie and Hunter.</summary>
    private const int JulieAndHunterAge = 19;

    /// <summary>Formatting options for student JSON.</summary>
    private static readonly JsonSerializerOptions WriteOptions = new() { WriteIndented = true, };

    /// <summary>Gets the hostels.</summary>
    /// <value>
    /// The hostels.
    /// </value>
    public static string[] Hostels { get; }
        = ["Lincoln", "Louisa", "Laurent", "George", "Kennedy"];

    /// <summary>Generates the students.</summary>
    /// <returns>A collection of Student.</returns>
    public static List<Student> GenerateStudents() => new()
        {
            new Student { Id = 1, FirstName = "Julie", LastName = "Matthew", Age = JulieAndHunterAge, Hostel = Hostels[0] },
            new Student { Id = MichaelId, FirstName = "Michael", LastName = "Taylor", Age = MichaelAge, Hostel = Hostels[3] },
            new Student { Id = JoeId, FirstName = "Joe", LastName = "Hardy", Age = JoeAge, Hostel = Hostels[2] },
            new Student { Id = SabrinaId, FirstName = "Sabrina", LastName = "Azulon", Age = SabrinaAge, Hostel = Hostels[3] },
            new Student { Id = HunterId, FirstName = "Hunter", LastName = "Cyril", Age = JulieAndHunterAge, Hostel = Hostels[4] },
        };

    /// <summary>Converts the students to json.</summary>
    /// <param name="students">The students.</param>
    /// <returns>A string.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static string ConvertStudentsToJson(List<Student> students) =>
        JsonSerializer.Serialize(students, WriteOptions);

    /// <summary>Streams the students from database.</summary>
    /// <returns>A collection of Student.</returns>
    public static IEnumerable<Student> StreamStudentsFromDatabase()
    {
        var students = GenerateStudents();

        for (var i = 0; i < students.Count; i++)
        {
            yield return students[i];
            Thread.Sleep(StreamingDelayMilliseconds);
        }
    }
}
