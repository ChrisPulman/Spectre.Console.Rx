// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Spectre.Console.Rx.ReactiveUI;

namespace ReactiveUIConsoleExample.ViewModels;

/// <summary>Application root implementing ReactiveUI routing.</summary>
public sealed class AppViewModel : ReactiveConsoleAppViewModel
{
    /// <summary>Navigate to the initial view (Login).</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void NavigateToLogin() => Router.Navigate.Execute(new LoginViewModel(this)).SubscribePrimitives();
}
