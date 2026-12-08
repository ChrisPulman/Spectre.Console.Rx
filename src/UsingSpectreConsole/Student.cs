// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace UsingSpectreDotConsole;

/// <summary>Represents a student and hostel assignment.</summary>
[System.Diagnostics.DebuggerDisplay("Student: {Id}")]
public class Student
{
    /// <summary>Gets or sets the identifier.</summary>
    /// <value>
    /// The identifier.
    /// </value>
    public int Id { get; set; }

    /// <summary>Gets or sets the first name.</summary>
    /// <value>
    /// The first name.
    /// </value>
    public string? FirstName { get; set; }

    /// <summary>Gets or sets the last name.</summary>
    /// <value>
    /// The last name.
    /// </value>
    public string? LastName { get; set; }

    /// <summary>Gets or sets the age.</summary>
    /// <value>
    /// The age.
    /// </value>
    public int Age { get; set; }

    /// <summary>Gets or sets the hostel.</summary>
    /// <value>
    /// The hostel.
    /// </value>
    public string? Hostel { get; set; }
}
