// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Reactive;
using System.Reactive.Linq;
using System.Runtime.CompilerServices;
using ReactiveUI.Reactive;

namespace ReactiveUIConsoleExample.ViewModels;

/// <summary>Provides the main screen and its clock.</summary>
/// <seealso cref="ReactiveObject" />
/// <seealso cref="IRoutableViewModel" />
[System.Diagnostics.DebuggerDisplay("MainViewModel: {UrlPathSegment}")]
public sealed class MainViewModel : ReactiveObject, IRoutableViewModel
{
    /// <summary>The observable clock value.</summary>
    private readonly ObservableAsPropertyHelper<DateTimeOffset> _now;

    /// <summary>Initializes a new instance of the <see cref="MainViewModel"/> class.</summary>
    /// <param name="host">The host screen.</param>
    /// <param name="userName">The user name.</param>
    public MainViewModel(IScreen host, string userName)
        : this(host, userName, TimeProvider.System)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="MainViewModel"/> class.</summary>
    /// <param name="host">The host.</param>
    /// <param name="userName">Name of the user.</param>
    /// <param name="timeProvider">The clock used to read local time.</param>
    public MainViewModel(IScreen host, string userName, TimeProvider timeProvider)
    {
        var clock = timeProvider;
        HostScreen = host;
        UserName = userName;

        // Dynamic element: a ticking clock
        _now = Observable.Interval(TimeSpan.FromSeconds(1))
            .Select(_ => clock.GetLocalNow())
            .StartWith(clock.GetLocalNow())
            .ToProperty(this, static vm => vm.Now);

        Exit = ReactiveCommand.Create(ExitApplication);

        Back = ReactiveCommand.Create(() => HostScreen.Router.NavigateBack.Execute().Subscribe());
    }

    /// <summary>Gets a string token representing the current ViewModel, such as 'login' or 'user'.</summary>
    public string UrlPathSegment => "main";

    /// <summary>
    /// Gets the IScreen that this ViewModel is currently being shown in. This
    /// is usually passed into the ViewModel in the Constructor and saved
    /// as a ReadOnly Property.
    /// </summary>
    public IScreen HostScreen { get; }

    /// <summary>Gets the name of the user.</summary>
    /// <value>
    /// The name of the user.
    /// </value>
    public string UserName { get; }

    /// <summary>Gets the current local time.</summary>
    /// <value>
    /// The current local time.
    /// </value>
    public DateTimeOffset Now => _now.Value;

    /// <summary>Gets the exit.</summary>
    /// <value>
    /// The exit.
    /// </value>
    public ReactiveCommand<Unit, Unit> Exit { get; }

    /// <summary>Gets the back.</summary>
    /// <value>
    /// The back.
    /// </value>
    public ReactiveCommand<Unit, IDisposable> Back { get; }

    /// <summary>Exits the application by clearing the navigation stack.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void ExitApplication() => HostScreen.Router.NavigationStack.Clear();
}
