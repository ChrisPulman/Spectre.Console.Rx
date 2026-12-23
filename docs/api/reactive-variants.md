# System.Reactive API differences

The `.Reactive` packages use the same namespaces as their default counterparts. This page lists type signatures that differ. See the package reference page for shared members.

## `Rx.Spectre.Console.Reactive`

[Shared API](core.md)

### `Spectre.Console.Rx.ISpectreConsoleScheduler`

```csharp
public interface ISpectreConsoleScheduler : IDisposable, IScheduler, IServiceProvider, IStopwatchProvider
```

### `Spectre.Console.Rx.SpectreConsoleScheduler`

```csharp
public class SpectreConsoleScheduler : ISpectreConsoleScheduler, IThreadAffineSequencer
{
    public IDisposable Schedule<TState>(TState? state, DateTimeOffset dueTime, Func<IScheduler, TState?, IDisposable> action);
    public IDisposable Schedule<TState>(TState? state, Func<IScheduler, TState?, IDisposable> action);
    public IDisposable Schedule<TState>(TState? state, TimeSpan dueTime, Func<IScheduler, TState?, IDisposable> action);
}
```

- `public IDisposable Schedule<TState>(TState? state, DateTimeOffset dueTime, Func<ISequencer, TState?, IDisposable> action);` is available in the default package.
- `public IDisposable Schedule<TState>(TState? state, Func<ISequencer, TState?, IDisposable> action);` is available in the default package.
- `public IDisposable Schedule<TState>(TState? state, TimeSpan dueTime, Func<ISequencer, TState?, IDisposable> action);` is available in the default package.

## `Rx.Spectre.Console.Json.Reactive`

[Shared API](json.md)

The declared public API matches the default package.

## `Rx.Spectre.Console.Image.Reactive`

[Shared API](image.md)

The declared public API matches the default package.

## `Rx.Spectre.Console.ReactiveUI.Reactive`

[Shared API](reactiveui.md)

### `Spectre.Console.Rx.ReactiveUI.SpectreConsoleRxReactiveUIBuilderExtensions`

```csharp
public static class SpectreConsoleRxReactiveUIBuilderExtensions
{
    public static IReactiveUIBuilder WithSpectreConsoleRx(this IReactiveUIBuilder builder, IScheduler? mainThreadScheduler = null, IScheduler? taskPoolScheduler = null, bool registerPlatformServices = true);
}
```

- `public static IReactiveUIBuilder WithSpectreConsoleRx(this IReactiveUIBuilder builder, ISequencer? mainThreadScheduler = null, ISequencer? taskPoolScheduler = null, bool registerPlatformServices = true);` is available in the default package.

## `Rx.Spectre.Console.Testing.Reactive`

[Shared API](testing.md)

The declared public API matches the default package.
