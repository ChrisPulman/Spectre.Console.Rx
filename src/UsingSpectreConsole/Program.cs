// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Spectre.Console.Rx;
using UsingSpectreDotConsole;

var smokeTest = args.Contains("--smoke-test", StringComparer.OrdinalIgnoreCase);

var interactive = AnsiConsole.Profile.Capabilities.Interactive && !System.Console.IsInputRedirected && !System.Console.IsOutputRedirected;

if (smokeTest || !interactive)
{
    _ = SpectreConsoleOtherUsages.CreateHostelBarChart();
    _ = SpectreConsoleOtherUsages.GetHostelSelectionPrompt();
    _ = SpectreConsoleOtherUsages.GetAgeTextPrompt();
    _ = SpectreConsoleOtherUsages.CreateStudentTable();
    SpectreConsoleBasicUsages.SetTextColor();
    SpectreConsoleBasicUsages.SetBackgroundColor();
    SpectreConsoleBasicUsages.EscapeFormatCharacters();
    _ = SpectreConsoleBasicUsages.BeautifyStudentsDataJson();
    _ = SpectreConsoleBasicUsages.PrettyPrintCalendar();
    _ = SpectreConsoleOtherUsages.DisplayFiglet();
    AnsiConsole.WriteLine("UsingSpectreConsole initialized.");
    return;
}

_ = SpectreConsoleOtherUsages.CreateHostelBarChart();

_ = SpectreConsoleOtherUsages.GetHostelSelectionPrompt();

_ = SpectreConsoleOtherUsages.PromptStudent();

_ = SpectreConsoleOtherUsages.CreateStudentTable();

_ = SpectreConsoleOtherUsages.GetAgeTextPrompt();

SpectreConsoleOtherUsages.WriteReadableException();
