// Copyright (c) 2019-2026 Chris Pulman and contributors. All rights reserved.
// Chris Pulman and contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Reactive;
using System.Reactive.Threading.Tasks;
using ReactiveUI.Reactive;

namespace ReactiveUIConsoleExample.ViewModels;

/// <summary>Provides login credentials and navigation commands.</summary>
/// <seealso cref="ReactiveObject" />
/// <seealso cref="IRoutableViewModel" />
[System.Diagnostics.DebuggerDisplay("LoginViewModel: {UrlPathSegment}")]
public sealed class LoginViewModel : ReactiveObject, IRoutableViewModel
{
    /// <summary>Initializes a new instance of the <see cref="LoginViewModel"/> class.</summary>
    /// <param name="host">The host.</param>
    public LoginViewModel(IScreen host)
    {
        HostScreen = host;

        var canLogin = this.WhenAnyValue(x => x.UserName, x => x.Password, static (u, p) => !string.IsNullOrWhiteSpace(u) && !string.IsNullOrWhiteSpace(p));

        Login = ReactiveCommand.CreateFromTask(
            () => SubmitAsync(UserName, Password),
            canLogin);

        Exit = ReactiveCommand.Create(() => HostScreen.Router.NavigationStack.Clear());
    }

    /// <summary>Gets a string token representing the current ViewModel, such as 'login' or 'user'.</summary>
    public string UrlPathSegment => "login";

    /// <summary>
    /// Gets the IScreen that this ViewModel is currently being shown in. This
    /// is usually passed into the ViewModel in the Constructor and saved
    /// as a ReadOnly Property.
    /// </summary>
    public IScreen HostScreen { get; }

    /// <summary>Gets or sets the name of the user.</summary>
    /// <value>
    /// The name of the user.
    /// </value>
    public string UserName
    {
        get => field;
        set => this.RaiseAndSetIfChanged(ref field, value);
    }

    = string.Empty;

    /// <summary>Gets or sets the password.</summary>
    /// <value>
    /// The password.
    /// </value>
    public string Password
    {
        get => field;
        set => this.RaiseAndSetIfChanged(ref field, value);
    }

    = string.Empty;

    /// <summary>Gets the login.</summary>
    /// <value>
    /// The login.
    /// </value>
    public ReactiveCommand<Unit, Unit> Login { get; }

    /// <summary>Gets the exit.</summary>
    /// <value>
    /// The exit.
    /// </value>
    public ReactiveCommand<Unit, Unit> Exit { get; }

    /// <summary>Submits credentials and navigates to the main view.</summary>
    /// <param name="userName">The user name.</param>
    /// <param name="password">The password.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    public async Task SubmitAsync(string userName, string password)
    {
        UserName = userName;
        Password = password;

        if (string.IsNullOrWhiteSpace(UserName) || string.IsNullOrWhiteSpace(Password))
        {
            return;
        }

        await HostScreen.Router
            .Navigate
            .Execute(new MainViewModel(HostScreen, UserName))
            .ToTask()
            .ConfigureAwait(false);
    }
}
