# ReactiveUI API reference

NuGet package `Spectre.Console.Rx.ReactiveUI`

These declaration excerpts list public types with their public and protected members. Inherited members appear on the declaring type. The reference uses the .NET 11 package assets.

[Return to the user guide](../../README.md)

## `Spectre.Console.Rx.ReactiveUI.ReactiveConsoleAppViewModel`

Base application view model for Spectre.Console.Rx ReactiveUI applications.

```csharp
public class ReactiveConsoleAppViewModel : IScreen, ReactiveObject
{
    public ReactiveConsoleAppViewModel(RoutingState? router = null);
    public RoutingState Router { get; }
    public Task RunAsync(Func<IRoutableViewModel?, CancellationToken, Task> renderAsync, CancellationToken ct = default);
    public Task RunAsync(Func<IRoutableViewModel?, Task> renderAsync, CancellationToken ct = default);
    public Task SubscribeAsync(Func<IRoutableViewModel?, CancellationToken, Task> renderAsync, CancellationToken ct = default);
    public Task SubscribeAsync(Func<IRoutableViewModel?, Task> renderAsync, CancellationToken ct = default);
    public static Task RenderViewAsync<TView, TViewModel>(TViewModel? viewModel, CancellationToken ct = default) where TView : ReactiveConsoleView<TViewModel>, new() where TViewModel : class, IRoutableViewModel;
    public void Exit();
}
```

## `Spectre.Console.Rx.ReactiveUI.ReactiveConsoleView<TViewModel>`

Base class for ReactiveUI console views backed by Spectre.Console.Rx live rendering.

```csharp
public abstract class ReactiveConsoleView<TViewModel> : IViewFor<TViewModel> where TViewModel : class
{
    protected ReactiveConsoleView();
    protected Task RenderAsync(IRenderable renderable, Action<LiveDisplayContext> execute, Action? completed = null, Func<LiveDisplay, LiveDisplay>? configure = null, CancellationToken ct = default);
    protected Task RenderAsync(IRenderable renderable, Func<LiveDisplayContext, Task> executeAsync, Action? completed = null, Func<LiveDisplay, LiveDisplay>? configure = null, CancellationToken ct = default);
    protected static IObservable<ConsoleKeyInfo> ReadKeys(CancellationToken ct, bool intercept = true);
    public TViewModel? ViewModel { get; set; }
    public abstract Task RenderAsync(CancellationToken ct = default);
}
```

## `Spectre.Console.Rx.ReactiveUI.SpectreConsoleRxReactiveUIBuilderExtensions`

ReactiveUI builder extensions for Spectre.Console.Rx applications.

```csharp
public static class SpectreConsoleRxReactiveUIBuilderExtensions
{
    public static IReactiveUIBuilder WithSpectreConsoleRx(this IReactiveUIBuilder builder, ISequencer? mainThreadScheduler = null, ISequencer? taskPoolScheduler = null, bool registerPlatformServices = true);
}
```
