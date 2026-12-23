# Rx.Spectre.Console

![Rx.Spectre.Console logo](https://raw.githubusercontent.com/ChrisPulman/Rx.Spectre.Console/main/Images/readme-logo.png)

Reactive console applications built on a Spectre.Console-compatible API.

`Rx.Spectre.Console` provides observable-first entry points for live console
experiences such as status spinners, progress bars, live displays, prompts,
renderables, ANSI output, JSON rendering, image rendering, ReactiveUI routing,
and testable console output.

The console API builds on [Spectre.Console](https://github.com/spectreconsole/spectre.console)
and uses [ReactiveUI.Primitives](https://reactiveui.net/documentation/primitives/)
for observable operations and scheduling.

- [Packages and installation](#packages)
- [Quick start](#quick-start)
- [User guide](#user-guide)
- [Full API reference](#full-api-reference)
- [Examples](#examples)
- [Troubleshooting](#troubleshooting)

## Packages

Choose one family for the entire application, including test projects. Both families
expose the same terminal types in the `Spectre.Console.Rx` namespaces. If you use
both families in one project graph, the compiler can find duplicate types.

![Either ReactiveUI Primitives or System.Reactive powers the same terminal UI for status, live displays, and progress. Optional packages add JSON and image rendering, ReactiveUI routing, and a test console.](https://raw.githubusercontent.com/ChrisPulman/Rx.Spectre.Console/main/Images/infographic.png)

| Feature | Primitives package | System.Reactive package |
| --- | --- | --- |
| Console, prompts, layouts, widgets, and live operations | `Rx.Spectre.Console` | `Rx.Spectre.Console.Reactive` |
| Styled JSON rendering | `Rx.Spectre.Console.Json` | `Rx.Spectre.Console.Json.Reactive` |
| Images backed by Magick.NET | `Rx.Spectre.Console.Image` | `Rx.Spectre.Console.Image.Reactive` |
| ReactiveUI setup, routing, and views | `Rx.Spectre.Console.ReactiveUI` | `Rx.Spectre.Console.ReactiveUI.Reactive` |
| Captured output and scripted input for tests | `Rx.Spectre.Console.Testing` | `Rx.Spectre.Console.Testing.Reactive` |
| Standalone ANSI writer, terminal capabilities, colors, styles, and markup | `Rx.Spectre.Console.Ansi` | Same package |
| Compiler components for named colors, spinners, and emoji | `Rx.Spectre.Console.SourceGenerator` | Same package |

The runtime packages in this checkout target .NET 10, .NET 11, and .NET Framework
4.7, 4.7.1, 4.7.2, 4.8, and 4.8.1. The source generator targets `netstandard2.0`
and runs in the compiler. The core packages bring in the shared ANSI package, and
the optional packages bring in the core package from their own family.

## Migrating from Spectre.Console.Rx

The NuGet package IDs have moved from `Spectre.Console.Rx` to `Rx.Spectre.Console` because of the reserved NuGet prefix. Replace the old prefix in every direct
`PackageReference` (and centrally managed `PackageVersion`) in your application
and test projects. All suffixes are unchanged. The C# namespaces, assembly
names and public APIs remain unchanged: keep existing `using Spectre.Console.Rx;`
statements. Do not install both old and new package IDs together; update them
consistently and restore.

## Installation

Install a package from your application's project directory. The package commands
assume the version you need is available in your package sources. This guide
describes the API produced by this checkout. Published releases may expose
different APIs or target frameworks. See the [NuGet package listing](https://www.nuget.org/packages?q=Rx.Spectre.Console).

```bash
dotnet add package Rx.Spectre.Console
```

Add optional packages only when needed.

```bash
dotnet add package Rx.Spectre.Console.Json
dotnet add package Rx.Spectre.Console.Image
dotnet add package Rx.Spectre.Console.ReactiveUI
dotnet add package Rx.Spectre.Console.Testing
```

For applications that already use System.Reactive, install the matching
`.Reactive` packages. Both package families share implementation and Spectre
namespaces. Use one family throughout an application's project graph.

```bash
dotnet add package Rx.Spectre.Console.Reactive
dotnet add package Rx.Spectre.Console.Json.Reactive
dotnet add package Rx.Spectre.Console.Image.Reactive
dotnet add package Rx.Spectre.Console.ReactiveUI.Reactive
dotnet add package Rx.Spectre.Console.Testing.Reactive
```

The default packages expose Primitives' `ISequencer` and `RxVoid`. The
`.Reactive` packages expose System.Reactive's `IScheduler` and `Unit` and use
`ReactiveUI.Primitives.Reactive`. Each variant supports the same target
frameworks as its default package. Both families use the same ANSI package and
build-time source generator.

Install the matching testing package in the test project. Keep the release
version consistent across the `Rx.Spectre.Console` dependencies in your app.
In projects using Central Package Management, put versions in
`Directory.Packages.props` and add the corresponding `PackageReference` items
to the consuming projects.

### Install from a local build

If a package or API from this checkout is unavailable in your feed, pack the
solution from the repository root.

```bash
dotnet pack src/Spectre.Console.Rx.slnx -c Release -o ../spectre-local-packages -p:MinVerVersionOverride=3.0.0-local.1
```

Register the folder as a NuGet source, using its absolute path. From the
consumer's project directory, install the matching local version.

```bash
dotnet nuget add source "<absolute-path-to-spectre-local-packages>" --name spectre-local
dotnet add package Rx.Spectre.Console --version 3.0.0-local.1
dotnet add package Rx.Spectre.Console.Image --version 3.0.0-local.1
```

Keep your usual sources enabled for third-party dependencies. Choose a fresh
prerelease version when rebuilding changed packages so NuGet resolves the new
build. For team-wide source configuration, see [Local NuGet feeds](https://learn.microsoft.com/en-us/nuget/hosting-packages/local-feeds).

## Quick start

Run `dotnet new console`, install the core package from one family, and paste the
following in `Program.cs`. Run it with `dotnet run`.

<!-- example: quick-start -->
```csharp
using Spectre.Console.Rx;

var projectName = args.Length == 0 ? "Nightly build [linux]" : args[0];
AnsiConsole.MarkupLineInterpolated($"[bold]Project:[/] {projectName}");

var table = new Table()
    .Border(TableBorder.Rounded)
    .AddColumn("Step")
    .AddColumn("Result")
    .AddRow("Restore", "[green]Done[/]")
    .AddRow("Build", "[yellow]Queued[/]");

AnsiConsole.Write(table);
```

`MarkupLineInterpolated` escapes dynamic string values in interpolation holes.
Use `new Text(value)` for literal text in a renderable, or `Markup.Escape(value)`
when you assemble markup manually.

## User guide

### Choose a console and capture output

`AnsiConsole` provides the shared console. In libraries or tests, accept an
`IAnsiConsole` as a parameter so the caller can choose the output and input.
Create a custom console when you need plain output, scripted input, or different
terminal settings.

<!-- example: capture-output -->
```csharp
using Spectre.Console.Rx;

using var output = new StringWriter();
var console = AnsiConsole.Create(new AnsiConsoleSettings
{
    Out = new AnsiConsoleOutput(output),
    Ansi = AnsiSupport.No,
    Interactive = InteractionSupport.No
});

console.MarkupLine("[green]Build complete[/]");
Console.Write(output.ToString());
```

Use `console.CreateRecorder()` to write to a console and record the output at
the same time. The recorder offers `ExportText()`, `ExportHtml()`, and
`Export(IAnsiConsoleEncoder)`. Dispose the recorder when finished.

### Choose a live update model

| Entry point | When to use it | How it ends |
| --- | --- | --- |
| `AnsiConsole.Status()`, `AnsiConsole.Live(renderable)`, `AnsiConsole.Progress()` | One operation with a callback | Return from `Start` or `StartAsync` |
| `AnsiConsoleRx.Status(message)` | Observable status or spinner updates | Call `ctx.Complete()` or `ctx.IsFinished()` |
| `AnsiConsoleRx.Live(renderable)` | An observable table, layout, canvas, or custom widget | Call `ctx.Complete()` or `ctx.IsFinished()` |
| `AnsiConsoleRx.Progress()` | Observable progress for one or more tasks | All started tasks finish, or call `ctx.Complete()` |
| `task.Spinner(...)` | A spinner while awaiting a task | The task completes, fails, or is canceled |

`Rx.Spectre.Console` is reactive-first:

- A console operation is represented as an `IObservable<TContext>`.
- `AnsiConsoleRx.Status(...)`, `AnsiConsoleRx.Live(...)`, and `AnsiConsoleRx.Progress(...)` create observable console contexts.
- The context is emitted once the Spectre console operation is active.
- You compose work with Primitives operators such as `SelectMany`, `Concat`, and `ObserveOn`.
- Use `ObserveOn(AnsiConsoleRx.Scheduler)` before callbacks that mutate console state. Keep slow I/O and CPU-intensive work off the console thread.
- The wrappers serialize terminal ownership. Use `Concat` or sequential awaits when order matters.
- Disposing the subscription cancels its active or queued operation. Pass a host cancellation token to `RunAsync` when awaiting the workflow.

The solution also keeps a Spectre.Console-compatible API surface in the
`Spectre.Console.Rx` namespace, so familiar renderables such as `Table`,
`Panel`, `Markup`, `Progress`, `LiveDisplay`, `TextPrompt<T>`, and `Canvas`
can be used directly.

## Observable-First Status

The Primitives example updates the status on the console scheduler. The last
line is printed after the status operation releases the terminal.

<!-- example: status -->
```csharp
using ReactiveUI.Primitives;
using ReactiveUI.Primitives.Signals;
using Spectre.Console.Rx;

await AnsiConsoleRx
    .Status(
        "[yellow]Initializing[/]",
        status => status.AutoRefresh(true).Spinner(Spinner.Known.Default))
    .ObserveOn(AnsiConsoleRx.Scheduler)
    .SelectMany(ctx =>
        Signal
            .Timer(TimeSpan.FromSeconds(1), AnsiConsoleRx.Scheduler)
            .Do(_ => ctx.Status("[green]Ready[/]"))
            .Finally(() => ctx.Complete()))
    .RunAsync(_ => { });

AnsiConsole.MarkupLine("[green]Ready[/]");
```

For `Rx.Spectre.Console.Reactive`, use Rx.NET's `Observable` operators and
`System.Reactive.Unit.Default` when a completion-only sequence needs a value.

<!-- example: status-reactive -->
```csharp
using System.Reactive.Linq;
using Spectre.Console.Rx;

await AnsiConsoleRx.Status("Checking")
    .ObserveOn(AnsiConsoleRx.Scheduler)
    .SelectMany(ctx => Observable
        .Timer(TimeSpan.FromMilliseconds(300), AnsiConsoleRx.Scheduler)
        .Finally(() => ctx.Complete()))
    .RunAsync(_ => { });
```

## Observable-First Live Display

<!-- example: live-table -->
```csharp
using ReactiveUI.Primitives;
using ReactiveUI.Primitives.Signals;
using Spectre.Console.Rx;

var table = new Table()
    .Expand()
    .AddColumn("[yellow]Time[/]")
    .AddColumn("[yellow]Value[/]");

using var stop = new CancellationTokenSource();
ConsoleCancelEventHandler cancel = (_, e) =>
{
    e.Cancel = true;
    stop.Cancel();
};

Console.CancelKeyPress += cancel;
try
{
    await AnsiConsoleRx
        .Live(table, live => live.AutoClear(false))
        .ObserveOn(AnsiConsoleRx.Scheduler)
        .SelectMany(ctx => Signal
            .Interval(TimeSpan.FromMilliseconds(200), AnsiConsoleRx.Scheduler)
            .Take(5)
            .Do(i =>
            {
                table.AddRow(DateTime.Now.ToLongTimeString(), i.ToString());
                ctx.Refresh();
            })
            .Finally(() => ctx.Complete()))
        .RunAsync(_ => { }, stop.Token);
}
catch (OperationCanceledException) when (stop.IsCancellationRequested)
{
    AnsiConsole.WriteLine("Stopped.");
}
finally
{
    Console.CancelKeyPress -= cancel;
}
```

For a temporary full-screen view, check `AnsiConsole.Profile.Capabilities.Ansi`
and `AlternateBuffer` before calling `AnsiConsole.AlternateScreen` or
`AlternateScreenAsync`. Those methods restore the primary screen even if the
callback fails. Use an ordinary live display when the alternate buffer is
unavailable.

## Observable-First Progress

Progress ends automatically once the started tasks finish. Use
`ProgressContext.Complete()` for early completion or when no tasks start.

<!-- example: progress -->
```csharp
using ReactiveUI.Primitives;
using ReactiveUI.Primitives.Signals;
using Spectre.Console.Rx;

await AnsiConsoleRx
    .Progress(progress =>
        progress.Columns(
            new TaskDescriptionColumn(),
            new ProgressBarColumn(),
            new PercentageColumn(),
            new RemainingTimeColumn(),
            new SpinnerColumn()))
    .ObserveOn(AnsiConsoleRx.Scheduler)
    .RunAsync(async (ctx, ct) =>
    {
        var build = ctx.AddTask("Build", maxValue: 5);
        var test = ctx.AddTask("Test", maxValue: 3);

        try
        {
            for (var i = 0; i < 5; i++)
            {
                await AnsiConsoleRx.Scheduler.Sleep(TimeSpan.FromMilliseconds(100), ct);
                build.Increment(1);
                if (!test.IsFinished)
                {
                    test.Increment(1);
                }
            }
        }
        finally
        {
            ctx.Complete();
        }
    });
```

Set a task's `IsIndeterminate` when its work size is unknown. Use `StopTask()`
to finish a task explicitly. `DownloadedColumn` and `TransferSpeedColumn` can
show byte-based work.

## Sequential Console Operations

Only one live console operation can own the terminal at a time. Use `Concat` to
run operations in order. Project each step to a shared item type when their
console contexts differ.

<!-- example: sequence -->
```csharp
using ReactiveUI.Primitives;
using ReactiveUI.Primitives.Signals;
using Spectre.Console.Rx;

IObservable<RxVoid> StatusStep() =>
    AnsiConsoleRx
        .Status("Preparing")
        .ObserveOn(AnsiConsoleRx.Scheduler)
        .SelectMany(ctx =>
            Signal
                .Timer(TimeSpan.FromSeconds(1), AnsiConsoleRx.Scheduler)
                .Do(_ => ctx.Status("Prepared"))
                .Select(_ => RxVoid.Default)
                .Finally(() => ctx.Complete()));

IObservable<RxVoid> LiveStep(Table table) =>
    AnsiConsoleRx
        .Live(table)
        .ObserveOn(AnsiConsoleRx.Scheduler)
        .Do(ctx =>
        {
            table.AddColumn("Name");
            table.AddRow("Reactive live table");
            ctx.Refresh();
            ctx.IsFinished();
        })
        .Select(_ => RxVoid.Default);

await Signal
    .Concat(StatusStep(), LiveStep(new Table()))
    .RunAsync(_ => { });
```

## Full API Reference

These declaration indexes list public types, constructors, overloads,
properties, events, and protected members from the packaged assemblies.
Inherited members appear on the declaring type. The runtime references use
the .NET 11 package assets. Use the XML documentation shipped with the runtime
package or your editor's IntelliSense for your target framework.

| Package | Member reference |
| --- | --- |
| `Rx.Spectre.Console` | [Console, reactive operations, scheduler, rendering, widgets, and prompts](docs/api/core.md) |
| `Rx.Spectre.Console.Ansi` | [ANSI writer, capabilities, styles, colors, and markup](docs/api/ansi.md) |
| `Rx.Spectre.Console.Json` | [JSON rendering, configuration, parser interface, and syntax nodes](docs/api/json.md) |
| `Rx.Spectre.Console.Image` | [Image rendering, scaling, resampling, and mutation](docs/api/image.md) |
| `Rx.Spectre.Console.ReactiveUI` | [Builder, routed app view model, and console view](docs/api/reactiveui.md) |
| `Rx.Spectre.Console.Testing` | [Test console, test input, capabilities, and helpers](docs/api/testing.md) |
| `Rx.Spectre.Console.SourceGenerator` | [Compiler components](docs/api/source-generator.md) |
| All five `.Reactive` packages | [System.Reactive signature differences and shared API links](docs/api/reactive-variants.md) |

From a NuGet package page, open the [repository API index](https://github.com/ChrisPulman/Rx.Spectre.Console/tree/main/docs/api)
to browse the reference files.

## API Reference: Rx.Spectre.Console

### `AnsiConsoleRx`

`AnsiConsoleRx` is the main entry point for reactive live console contexts.

| Member | Description |
| --- | --- |
| `Scheduler` | Singleton `ISpectreConsoleScheduler` used to serialize console work on the console scheduler thread. |
| `Progress(Func<Progress, Progress>? addProperties = null)` | Creates an `IObservable<ProgressContext>`. Configure columns, auto-clear, refresh behavior, and other progress settings in `addProperties`. |
| `Status(string status, Func<Status, Status>? addProperties = null)` | Creates an `IObservable<StatusContext>` using an initial status string. Configure spinner, style, auto-refresh, and related status settings in `addProperties`. |
| `Live(IRenderable renderable, Func<LiveDisplay, LiveDisplay>? addProperties = null)` | Creates an `IObservable<LiveDisplayContext>` for a live renderable such as a `Table`, `Panel`, `Layout`, `Canvas`, or any `IRenderable`. |
| `AddTasks(this IObservable<ProgressContext> source, Func<ProgressContext, ProgressTask[]> func)` | Extension that adds progress tasks to a progress context and emits `(context, tasks)`. |
| `Update(this LiveDisplayContext ctx, int delay, Action action)` | Executes an action, refreshes the live display, blocks for `delay` milliseconds, and returns the context for fluent animation. |
| `UpdateAsync(this LiveDisplayContext ctx, TimeSpan delay, Action action, CancellationToken ct = default)` | Async version of `Update`. Executes an action, refreshes, then delays. |
| `IsFinished(this LiveDisplayContext ctx)` | Completes a live display observable. |
| `IsFinished(this StatusContext ctx)` | Finishes the status context and completes the status observable. |
| `Complete(this ProgressContext ctx)` | Completes a progress observable. |
| `Complete(this LiveDisplayContext ctx)` | Alias for `IsFinished(LiveDisplayContext)`. |
| `Complete(this StatusContext ctx)` | Alias for `IsFinished(StatusContext)`. |
| `HasFinished(this LiveDisplayContext ctx)` | Returns whether the live display has been completed through `IsFinished` or `Complete`. |
| `HasFinished(this StatusContext ctx)` | Returns whether the status context has been completed through `IsFinished` or `Complete`. |

### `ISpectreConsoleScheduler`

`ISpectreConsoleScheduler` implements the Primitives `ISequencer` contract.
It implements the System.Reactive `IScheduler` contract in
`Rx.Spectre.Console.Reactive`. Both variants schedule work on a dedicated
console thread.

| Member | Description |
| --- | --- |
| `IsRunning` | Indicates whether the scheduler loop is active. |
| `SynchronizationContext` | The synchronization context used by the scheduler thread. |
| `Start()` | Starts the scheduler loop. The singleton scheduler starts itself during construction. |
| `Stop()` | Stops the scheduler loop. |
| `Sleep(TimeSpan delay, CancellationToken cancellationToken = default)` | Delay helper used by context scheduling loops. |

### `SpectreConsoleScheduler`

`SpectreConsoleScheduler` is the concrete local scheduler used by
`AnsiConsoleRx.Scheduler`.

| Member | Description |
| --- | --- |
| `SpectreConsoleScheduler()` | Creates a scheduler with its own background thread and synchronization context. |
| `Instance` | Shared singleton scheduler used by `AnsiConsoleRx`. |
| `IsRunning` | Indicates scheduler activity. |
| `ThreadId` | Managed thread id of the scheduler thread. |
| `SynchronizationContext` | Scheduler synchronization context. |
| `CheckAccess()` | Checks whether the caller is on the console thread. |
| `Now`, `Timestamp`, `StartStopwatch()` | Scheduler clock, monotonic timestamp, and elapsed time measurement. |
| `Start()` | Runs the synchronization context message loop. |
| `Stop()` | Requests the scheduler loop to stop. |
| `Sleep(TimeSpan, CancellationToken)` | Delays using `Task.Delay`. |
| `Schedule<TState>(TState, Func<ISequencer,TState,IDisposable>)` | Schedules immediate work. If already on the scheduler thread, the work runs inline. |
| `Schedule<TState>(TState, TimeSpan, Func<ISequencer,TState,IDisposable>)` | Schedules delayed work. |
| `Schedule<TState>(TState, DateTimeOffset, Func<ISequencer,TState,IDisposable>)` | Schedules work for an absolute time. The Reactive variant uses `IScheduler` in the delegate. |
| `Schedule(IWorkItem)`, `Schedule(IWorkItem, long)` | Schedules a work item immediately or for a monotonic timestamp. |
| `Dispose()` | Stops and disposes scheduler resources. |

### Context Scheduling Extensions

`ContextExtensions` provides helpers for existing live contexts. They are useful
when an imperative Spectre.Console API needs to be driven from a reactive
context.

The single-action overload executes inline. The async overload uses the
thread pool, and repeated callbacks can resume off the console thread. Use
`ObserveOn(AnsiConsoleRx.Scheduler)` or schedule explicitly when the callback
requires thread affinity.

| Member | Contexts | Description |
| --- | --- | --- |
| `Schedule(TimeSpan delay, Func<bool> isComplete, Action action)` | `ProgressContext`, `StatusContext`, `LiveDisplayContext`, `IContext` | Repeats an action, refreshes the context, then delays until `isComplete` is true. |
| `Schedule(TimeSpan delay, Action action)` | `ProgressContext`, `StatusContext`, `LiveDisplayContext`, `IContext` | Repeats an action until the context is finished. |
| `Schedule(Action<SpectreConsoleScheduler> action)` | `ProgressContext`, `StatusContext`, `LiveDisplayContext`, `IContext` | Runs a single action with the current `SpectreConsoleScheduler`. |
| `Schedule(Func<SpectreConsoleScheduler, Task> action)` | `ProgressContext`, `StatusContext`, `LiveDisplayContext`, `IContext` | Runs an asynchronous action with the current scheduler. |
| `Schedule<T>(Func<SpectreConsoleScheduler, Task<T>> action)` | `ProgressContext`, `StatusContext`, `LiveDisplayContext`, `IContext` | Runs an asynchronous action with a result. |
| `Schedule(Func<bool> isComplete, Action<SpectreConsoleScheduler> action)` | `ProgressContext`, `StatusContext`, `LiveDisplayContext`, `IContext` | Repeats scheduler-aware work until a completion predicate returns true. |

### Awaitable Boundary Helper

`ReactiveConsoleObservableExtensions.RunAsync` is provided for application
boundaries and compatibility with `async Main`. It subscribes to an observable,
runs each context callback sequentially, and completes when the observable
completes.

Prefer direct `Subscribe` plus Rx composition inside examples and libraries.
Use `RunAsync` when the host must await a reactive console pipeline.

| Member | Description |
| --- | --- |
| `RunAsync<TContext>(this IObservable<TContext> source, Action<TContext> onNext, CancellationToken ct = default)` | Await completion while running a synchronous context callback. |
| `RunAsync<TContext>(this IObservable<TContext> source, Func<TContext, Task> onNext, CancellationToken ct = default)` | Await completion while running an asynchronous context callback. |
| `RunAsync<TContext>(this IObservable<TContext> source, Func<TContext, CancellationToken, Task> onNext, CancellationToken ct = default)` | Await completion while passing cancellation into the callback. |

<!-- example: awaitable -->
```csharp
using ReactiveUI.Primitives;
using ReactiveUI.Primitives.Signals;
using Spectre.Console.Rx;

await AnsiConsoleRx
    .Status("Working")
    .ObserveOn(AnsiConsoleRx.Scheduler)
    .RunAsync(ctx =>
    {
        ctx.Status("Done");
        ctx.IsFinished();
    });
```

## Spectre.Console-Compatible Surface

The core package includes a Spectre.Console-compatible API surface in the
`Spectre.Console.Rx` namespace. The reactive entry points use the same renderable
and context types.

### Console and Output

| Feature | Common API |
| --- | --- |
| Console facade | `AnsiConsole`, `AnsiConsoleSettings`, `AnsiConsoleOutput`, `IAnsiConsole`, `IAnsiConsoleInput`, `IAnsiConsoleCursor`, `IExclusivityMode` |
| Console profile | `Profile`, `ProfileEnrichment`, `Capabilities`, `IReadOnlyCapabilities`, `ColorSystemSupport`, `AnsiSupport`, `InteractionSupport` |
| Writing | `AnsiConsole.Write`, `AnsiConsole.WriteLine`, `AnsiConsole.Markup`, `AnsiConsole.MarkupLine`, `AnsiConsole.WriteException`, `AnsiConsole.Clear` |
| Rendering pipeline | `IRenderable`, `Renderable`, `RenderOptions`, `RenderPipeline`, `Segment`, `Measurement`, `JustInTimeRenderable` |

### Markup, Text, and Styling

| Feature | Common API |
| --- | --- |
| Markup | `Markup`, `Markup.Escape`, `EscapeMarkup`, `RemoveMarkup`, `AnsiMarkup`, `AnsiMarkupTagParser` |
| Text | `Text`, `Paragraph`, `TextPath`, `Emoji`, `FigletText`, `FigletFont` |
| Style | `Style`, `Decoration`, `Color`, `ColorSystem`, generated named colors, `Style.Parse`, `Style.TryParse`, `Style.Combine`, `Style.ToMarkup` |
| Links | `Link`, OSC 8 link support through ANSI writer and styled segments |

### Layout and Containers

| Feature | Common API |
| --- | --- |
| Tables | `Table`, `TableColumn`, `TableRow`, `TableBorder`, table title, caption, footer, alignment, expansion, safe borders |
| Panels and rules | `Panel`, `Rule`, borders, padding, headers, expansion |
| Layouts | `Layout`, `Grid`, `Rows`, `Columns`, `Align`, `Padder`, `Padding`, `Justify`, `VerticalOverflow`, `VerticalOverflowCropping` |
| Trees | `Tree`, `TreeNode`, tree guides and styles |
| Calendars and charts | `Calendar`, `CalendarEvent`, `BarChart`, `BarChartItem`, `BreakdownChart`, `BreakdownChartItem` |
| Canvas | `Canvas`, pixel drawing, color-aware rendering |

Use a fixed width for short identifiers and `ProportionalWidth` to split
space among the remaining columns. A weight of two gets twice the available
share of a weight of one. Weights must be positive and finite.

<!-- example: layout -->
```csharp
using Spectre.Console.Rx;

var table = new Table()
    .Expand()
    .AddColumn(new TableColumn("ID").Width(6))
    .AddColumn(new TableColumn("Job").Width(new ProportionalWidth(2)))
    .AddColumn(new TableColumn("State").Width(new ProportionalWidth(1)))
    .AddRow("42", "Compile packages", "[green]Ready[/]");

AnsiConsole.Write(new Panel(table).Header("Build queue").Expand());
```

To write a custom widget, derive from `Renderable` or implement `IRenderable`
in `Spectre.Console.Rx.Rendering`. `Measure` reports widths in console cells.
`Render` returns styled `Segment` values for the width and capabilities in
`RenderOptions`.

### Prompts

| Feature | Common API |
| --- | --- |
| Text input | `TextPrompt<T>`, converters, validators, secret input, default values |
| Selection | `SelectionPrompt<T>`, `MultiSelectionPrompt<T>`, page size, more choices text, search, converters |
| Confirmation | `ConfirmationPrompt`, `AnsiConsole.Confirm`, `AnsiConsole.ConfirmAsync` |
| Prompt contracts | `IPrompt<T>`, prompt styles, validation results, prompt choices |

Use `Prompt` or cancellable `PromptAsync`. Finish any active live display before
requesting input so the prompt can acquire the terminal.

<!-- example: prompts -->
```csharp
using Spectre.Console.Rx;

var environment = AnsiConsole.Prompt(new SelectionPrompt<string>()
    .Title("Choose an [green]environment[/]")
    .EnableSearch()
    .AddChoices("Development", "Staging", "Production"));

var attempts = await AnsiConsole.PromptAsync(new TextPrompt<int>("Retry attempts?")
    .DefaultValue(3)
    .Validate(value => value >= 0 && value <= 10, "Enter a number from 0 to 10."));

AnsiConsole.MarkupLineInterpolated($"Selected {environment} with {attempts} retries.");
```

Use `Secret()` for masked input and `WithConverter` to format choices. To
integrate a synchronous prompt into a reactive sequence, use
`Signal.Start(() => AnsiConsole.Prompt(prompt), AnsiConsoleRx.Scheduler)`
with Primitives or `Observable.Start` with System.Reactive. Supply custom input
with `AnsiConsoleSettings.In`. Set `Interactive = InteractionSupport.Yes` when
your custom input can answer prompts with redirected standard input.

### Status, Progress, and Live

| Feature | Common API |
| --- | --- |
| Status | `Status`, `StatusContext`, spinner configuration, auto-refresh, status refresh |
| Progress | `Progress`, `ProgressContext`, `ProgressTask`, `ProgressColumn`, `TaskDescriptionColumn`, `ProgressBarColumn`, `PercentageColumn`, `RemainingTimeColumn`, `SpinnerColumn`, indeterminate tasks |
| Live display | `LiveDisplay`, `LiveDisplayContext`, auto-clear, overflow, cropping, refresh |

The reactive wrappers expose these same contexts through observables.

## API Reference: Rx.Spectre.Console.ReactiveUI

`Rx.Spectre.Console.ReactiveUI` configures ReactiveUI to use the console
scheduler and provides base types for routable console applications.

### `WithSpectreConsoleRx`

<!-- example: reactiveui-init -->
```csharp
using ReactiveUI.Builder;
using Spectre.Console.Rx.ReactiveUI;

RxAppBuilder
    .CreateReactiveUIBuilder()
    .WithSpectreConsoleRx()
    .Build();
```

| Parameter | Description |
| --- | --- |
| `mainThreadScheduler` | Optional main-thread scheduler. Defaults to `AnsiConsoleRx.Scheduler`. |
| `taskPoolScheduler` | Optional scheduler for background work. |
| `registerPlatformServices` | When true, registers ReactiveUI platform services after core services and schedulers. |

`WithSpectreConsoleRx` calls `WithCoreServices`, sets ReactiveUI's task-pool and
main-thread schedulers, and optionally calls `WithPlatformServices`.

### `ReactiveConsoleAppViewModel`

Base application view model for routed ReactiveUI console apps.

| Member | Description |
| --- | --- |
| `ReactiveConsoleAppViewModel(RoutingState? router = null)` | Creates an app view model with a supplied router or a new `RoutingState`. |
| `Router` | The ReactiveUI routing state. |
| `RenderViewAsync<TView,TViewModel>(TViewModel? viewModel, CancellationToken ct = default)` | Instantiates a `ReactiveConsoleView<TViewModel>`, assigns `ViewModel`, and renders it. |
| `RunAsync(Func<IRoutableViewModel?, Task> renderAsync, CancellationToken ct = default)` | Runs the route loop and awaits each route render. |
| `RunAsync(Func<IRoutableViewModel?, CancellationToken, Task> renderAsync, CancellationToken ct = default)` | Runs the route loop with cancellation-aware rendering. |
| `SubscribeAsync(Func<IRoutableViewModel?, Task> renderAsync, CancellationToken ct = default)` | Alias for `RunAsync`. |
| `SubscribeAsync(Func<IRoutableViewModel?, CancellationToken, Task> renderAsync, CancellationToken ct = default)` | Alias for cancellation-aware `RunAsync`. |
| `Exit()` | Clears the navigation stack and completes the route loop. |

### `ReactiveConsoleView<TViewModel>`

Base view for ReactiveUI console screens backed by a live display.

| Member | Description |
| --- | --- |
| `ViewModel` | Strongly typed view model. Also implements `IViewFor.ViewModel`. |
| `RenderAsync(CancellationToken ct = default)` | Abstract render method implemented by each view. |
| `ReadKeys(CancellationToken ct, bool intercept = true)` | Protected helper that returns `IObservable<ConsoleKeyInfo>` from console input. |
| `RenderAsync(IRenderable renderable, Action<LiveDisplayContext> execute, Action? completed = null, Func<LiveDisplay, LiveDisplay>? configure = null, CancellationToken ct = default)` | Protected helper that renders a live display and runs a synchronous callback. |
| `RenderAsync(IRenderable renderable, Func<LiveDisplayContext, Task> executeAsync, Action? completed = null, Func<LiveDisplay, LiveDisplay>? configure = null, CancellationToken ct = default)` | Protected helper that renders a live display and runs an async callback. |

### ReactiveUI Example

This Primitives app navigates to a menu, renders it, and exits on Enter or
Escape. In a larger app, match each route to its view from the `RunAsync`
callback. When a view requests navigation, finish its live context so the
next view can acquire the terminal.

<!-- example: reactiveui -->
```csharp
using ReactiveUI;
using ReactiveUI.Builder;
using ReactiveUI.Primitives;
using ReactiveUI.Primitives.Signals;
using Spectre.Console.Rx;
using Spectre.Console.Rx.ReactiveUI;

_ = RxAppBuilder.CreateReactiveUIBuilder().WithSpectreConsoleRx().Build();

if (!AnsiConsole.Profile.Capabilities.Interactive)
{
    return;
}

var app = new ReactiveConsoleAppViewModel();
await app.Router.Navigate.Execute(new MenuViewModel(app)).FirstAsync();

await app.RunAsync((route, ct) => route switch
{
    MenuViewModel menu => ReactiveConsoleAppViewModel.RenderViewAsync<MenuView, MenuViewModel>(menu, ct),
    _ => Task.CompletedTask
});

sealed class MenuViewModel(ReactiveConsoleAppViewModel app) : ReactiveObject, IRoutableViewModel
{
    public string UrlPathSegment => "menu";
    public IScreen HostScreen => App;
    public ReactiveConsoleAppViewModel App { get; } = app;
}

sealed class MenuView : ReactiveConsoleView<MenuViewModel>
{
    public override Task RenderAsync(CancellationToken ct = default) =>
        RenderAsync(new Panel("Press Enter or Escape to exit."), async ctx =>
        {
            try
            {
                await ReadKeys(ct)
                    .ObserveOn(AnsiConsoleRx.Scheduler)
                    .Where(key => key.Key is ConsoleKey.Enter or ConsoleKey.Escape)
                    .FirstAsync(ct);

                ViewModel?.App.Exit();
            }
            finally
            {
                ctx.Complete();
            }
        }, ct: ct);
}
```

`ReadKeys` polls in the background. Schedule callbacks that modify a view or
route on the console scheduler. `Exit()` clears the navigation stack, and the
route loop ends when navigation becomes empty or its token is canceled. For
`Rx.Spectre.Console.ReactiveUI.Reactive`, import `ReactiveUI.Reactive` and
`ReactiveUI.Reactive.Builder` and use the matching System.Reactive operators.

## API Reference: Rx.Spectre.Console.Json

`Rx.Spectre.Console.Json` renders JSON using the core renderable pipeline.

### `JsonText`

<!-- example: json -->
```csharp
using Spectre.Console.Rx;
using Spectre.Console.Rx.Json;

var json = """
{
  "name": "Spectre.Console.Rx",
  "reactive": true,
  "targets": ["net47", "net471", "net472", "net48", "net481", "net10.0", "net11.0"]
}
""";

AnsiConsole.Write(
    new JsonText(json)
        .MemberColor(Color.Aqua)
        .StringColor(Color.Yellow)
        .NumberColor(Color.Green)
        .BooleanColor(Color.Fuchsia)
        .Indentation("  "));
```

| Member | Description |
| --- | --- |
| `JsonText(string json)` | Creates a JSON renderable from a JSON string. |
| `BracesStyle` | Style used for `{` and `}`. |
| `BracketsStyle` | Style used for `[` and `]`. |
| `MemberStyle` | Style used for object member names. |
| `ColonStyle` | Style used for `:`. |
| `CommaStyle` | Style used for `,`. |
| `StringStyle` | Style used for string values. |
| `NumberStyle` | Style used for number values. |
| `BooleanStyle` | Style used for `true` and `false`. |
| `NullStyle` | Style used for `null`. |
| `Indentation` | Indentation string. Defaults to three spaces. |
| `Parser` | Optional `IJsonParser`. Setting it clears the cached syntax tree. |

### `JsonTextExtensions`

All extension methods return the same `JsonText` instance for fluent
configuration.

| Member | Description |
| --- | --- |
| `BracesStyle(Style? style)` | Sets brace style. |
| `BracketStyle(Style? style)` | Sets bracket style. |
| `MemberStyle(Style? style)` | Sets member-name style. |
| `ColonStyle(Style? style)` | Sets colon style. |
| `CommaStyle(Style? style)` | Sets comma style. |
| `StringStyle(Style? style)` | Sets string-literal style. |
| `NumberStyle(Style? style)` | Sets number style. |
| `BooleanStyle(Style? style)` | Sets boolean style. |
| `NullStyle(Style? style)` | Sets null style. |
| `BracesColor(Color color)` | Sets brace foreground color. |
| `BracketColor(Color color)` | Sets bracket foreground color. |
| `MemberColor(Color color)` | Sets member-name foreground color. |
| `ColonColor(Color color)` | Sets colon foreground color. |
| `CommaColor(Color color)` | Sets comma foreground color. |
| `StringColor(Color color)` | Sets string foreground color. |
| `NumberColor(Color color)` | Sets number foreground color. |
| `BooleanColor(Color color)` | Sets boolean foreground color. |
| `NullColor(Color color)` | Sets null foreground color. |
| `Indentation(string indentation = "   ")` | Sets indentation. |

### JSON Parser and Syntax Surface

| Member | Description |
| --- | --- |
| `IJsonParser.Parse(string json)` | Parses JSON into `JsonSyntax`. |
| `JsonSyntax` | Base JSON syntax node. |
| `JsonObject()` | Creates a JSON object syntax node. |
| `JsonObject.Members` | Object members. |
| `JsonArray()` | Creates a JSON array syntax node. |
| `JsonArray.Items` | Array items. |
| `JsonMember(string name, JsonSyntax value)` | Creates an object member syntax node. |
| `JsonMember.Name` | Member name. |
| `JsonMember.Value` | Member value node. |
| `JsonString(string lexeme)` | Creates a string syntax node. |
| `JsonString.Lexeme` | String token text. |
| `JsonBoolean(string lexeme)` | Creates a boolean syntax node. |
| `JsonBoolean.Lexeme` | Boolean token text. |
| `JsonNull(string lexeme)` | Creates a null syntax node. |
| `JsonNull.Lexeme` | Null token text. |

The default parser, tokenizer, token reader, number syntax node, and syntax
visitor are implementation details. Applications normally use `JsonText` for
rendering and provide a custom `IJsonParser` only when they need to replace the
default parsing behavior. The public syntax nodes live in
`Spectre.Console.Rx.Json.Syntax`. Pass a complete JSON document to `JsonText`.
Rendering malformed JSON throws `InvalidOperationException`.

## API Reference: Rx.Spectre.Console.Image

`Rx.Spectre.Console.Image` renders images through the same renderable pipeline as
tables, panels, and canvas output. It replaces the `Spectre.Console.Rx.ImageSharp`
package. Dispose each `CanvasImage` when finished to release the native image.
Magick.NET supplies native binaries for
[Windows x86, x64, and Arm64, Linux x64 and Arm64, and macOS Arm64](https://www.nuget.org/packages/Magick.NET-Q8-AnyCPU/15.1.2).

<!-- example: image -->
```csharp
using ImageMagick;
using Spectre.Console.Rx;

if (args.Length != 1)
{
    AnsiConsole.WriteLine("Pass the path to an image.");
    return;
}

using var image = new CanvasImage(args[0])
    .MaxWidth(80)
    .BicubicResampler()
    .Mutate(bitmap => bitmap.Grayscale(PixelIntensityMethod.Rec709Luma));
AnsiConsole.Write(image);
```

### `CanvasImage`

| Member | Description |
| --- | --- |
| `CanvasImage(string filename)` | Loads an image from a file. |
| `CanvasImage(ReadOnlySpan<byte> data)` | Loads an image from bytes. |
| `CanvasImage(Stream data)` | Loads an image from a stream. |
| `Width` | Source image width. |
| `Height` | Source image height. |
| `MaxWidth` | Maximum image width in pixels before applying the available console width. |
| `Resampler` | Optional Magick.NET `FilterType` used when scaling. Defaults to Catmull–Rom bicubic. |

### `CanvasImageExtensions`

| Member | Description |
| --- | --- |
| `MaxWidth(int? maxWidth)` | Sets maximum render width. |
| `NoMaxWidth()` | Clears maximum render width. |
| `Mutate(Action<IMagickImage<byte>> action)` | Mutates the underlying Magick.NET image. |
| `BicubicResampler()` | Uses `FilterType.Catrom`. |
| `BilinearResampler()` | Uses `FilterType.Triangle`. |
| `NearestNeighborResampler()` | Uses `FilterType.Point`. |

## API Reference: Rx.Spectre.Console.Ansi

`Rx.Spectre.Console.Ansi` contains low-level ANSI, style, color, and markup
building blocks. The core package references it.

### `AnsiWriter`

`AnsiWriter` writes plain text, styled text, links, cursor movement, alternate
screen commands, and erase/scroll commands.

<!-- example: ansi -->
```csharp
using Spectre.Console.Rx;

using var writer = new StringWriter();
var ansi = new AnsiWriter(writer, new AnsiCapabilities
{
    Ansi = true,
    ColorSystem = ColorSystem.TrueColor
});

ansi
    .Foreground(Color.Green)
    .Write("ready")
    .ResetStyle()
    .WriteLine();

new AnsiMarkup(ansi).WriteLine("[green]done[/]");
Console.Write(writer.ToString());
```

| Member | Description |
| --- | --- |
| `AnsiWriter(TextWriter output)` | Creates a writer and detects capabilities from the output. |
| `AnsiWriter(TextWriter output, AnsiCapabilities capabilities)` | Creates a writer with explicit capabilities. |
| `Capabilities` | ANSI, link, alternate-buffer, and color-system capabilities. |
| `Write(string text)` | Writes text. |
| `Write(int value)` | Writes an integer. |
| `Write(string text, Style style, Link? link = null)` | Writes styled text and optional OSC 8 link. |
| `WriteLine()` | Writes a blank line. |
| `WriteLine(string text)` | Writes text and a newline. |
| `WriteLine(string text, Style style, Link? link = null)` | Writes styled text and a newline. |
| `Style(Style style, Link? link = null)` | Emits SGR style codes and optional link start. |
| `ResetStyle()` | Resets style and closes an active link. |
| `Decoration(Decoration decoration)` | Emits decoration codes. |
| `Background(Color color)` | Sets background color. |
| `Foreground(Color color)` | Sets foreground color. |
| `BeginLink(Link link)` | Starts an OSC 8 link. |
| `BeginLink(string link, int? linkId = null)` | Starts an OSC 8 link with URL and optional id. |
| `EndLink()` | Ends an OSC 8 link. |
| `CursorPosition(int row, int column)` | Moves cursor to row and column. |
| `CursorHome()` | Moves cursor to the top-left position. |
| `CursorUp(int steps)` | Moves cursor up. |
| `CursorDown(int steps)` | Moves cursor down. |
| `CursorRight(int steps)` | Moves cursor right. |
| `CursorForward(int steps)` | Alias for moving right. |
| `CursorLeft(int steps)` | Moves cursor left. |
| `CursorBackward(int steps)` | Alias for moving left. |
| `ShowCursor()` | Shows the cursor. |
| `HideCursor()` | Hides the cursor. |
| `SaveCursor(bool stayOnPage = true)` | Saves cursor position. |
| `RestoreCursor(bool stayOnPage = true)` | Restores cursor position. |
| `CursorHorizontalAbsolute(int position)` | Moves to an absolute horizontal position. |
| `EnterAltScreen()` | Enters alternate screen buffer. |
| `ExitAltScreen()` | Exits alternate screen buffer. |
| `EraseInLine(int mode = 0)` | Erases part or all of the current line. |
| `EraseInDisplay(int mode = 0)` | Erases part or all of the display. |
| `ClearScrollback()` | Clears scrollback using display erase mode 3. |
| `CursorBackwardTabulation(int tabs = 1)` | Moves backward by tab stops. |
| `CursorHorizontalTabulation(int tabs = 1)` | Moves forward by tab stops. |
| `CursorNextLine(int lines = 1)` | Moves to following line. |
| `CursorPreviousLine(int lines = 1)` | Moves to previous line. |
| `Index()` | Moves cursor down one line, scrolling if needed. |
| `ReverseIndex()` | Moves cursor up one line, scrolling if needed. |
| `DeleteCharacter(int characters = 1)` | Deletes characters. |
| `SetCursorStyle(int style = 0)` | Sets terminal cursor style. |
| `DeleteLine(int lines = 0)` | Deletes lines. |
| `EraseCharacter(int characters = 1)` | Erases characters. |
| `InsertCharacter(int characters = 1)` | Inserts blank characters. |
| `InsertLine(int lines = 1)` | Inserts blank lines. |
| `ScrollDown(int lines = 1)` | Scrolls the display down. |
| `ScrollUp(int lines = 1)` | Scrolls the display up. |

### ANSI Support Types

| Member | Description |
| --- | --- |
| `AnsiWriterSettings.Ansi` | Desired ANSI support: `Detect`, `Yes`, or `No`. |
| `AnsiWriterSettings.ColorSystem` | Desired color system support. |
| `AnsiCapabilities.ColorSystem` | Active color system. |
| `AnsiCapabilities.Ansi` | Whether ANSI escape sequences are supported. |
| `AnsiCapabilities.Links` | Whether OSC 8 links are supported. |
| `AnsiCapabilities.AlternateBuffer` | Whether alternate screen buffer is supported. |
| `AnsiCapabilities.Create(TextWriter writer)` | Detects capabilities for a writer. |
| `AnsiCapabilities.Create(TextWriter writer, AnsiWriterSettings settings)` | Creates capabilities from a writer and settings. |
| `IReadOnlyAnsiCapabilities` | Read-only capability contract. |
| `AnsiSupport` | `Detect`, `Yes`, `No`. |
| `ColorSystem` | `NoColors`, `Legacy`, `Standard`, `EightBit`, `TrueColor`. |
| `ColorSystemSupport` | Capability configuration for color detection. |

### Color, Style, Markup, and Link Types

| Member | Description |
| --- | --- |
| `Color(byte red, byte green, byte blue)` | Creates a true-color value. |
| `Color.Default` | Default terminal color. |
| `Color.R`, `Color.G`, `Color.B` | RGB channels. |
| `Color.Blend(Color other, float factor)` | Blends two colors. |
| `Color.ToHex()` | Returns six-character hexadecimal RGB. |
| `Color.ExactOrClosest(ColorSystem system)` | Maps a color to the nearest supported color system value. |
| `Color.FromInt32(int number)` | Gets an ANSI palette color by number. |
| `Color.FromHex(string hex)` | Parses `#RRGGBB` or `#RGB`. |
| `Color.TryFromHex(string hex, out Color color)` | Tries to parse a hex color. |
| `Color.FromName(string name)` | Looks up a generated named color. |
| `Color.FromConsoleColor(ConsoleColor color)` | Converts from `ConsoleColor`. |
| `Color.ToConsoleColor(Color color)` | Converts to closest `ConsoleColor`. |
| `Color.ToMarkup()` | Converts to Spectre markup color syntax. |
| `Style()` | Creates a plain style. |
| `Style(Color? foreground = null, Color? background = null, Decoration? decoration = null)` | Creates a style. |
| `Style.Plain` | Default style with no foreground, background, or decoration. |
| `Style.Foreground`, `Style.Background`, `Style.Decoration` | Style values. |
| `Style.Combine(Style other)` | Combines styles. |
| `Style.Parse(string text)` | Parses markup style text. |
| `Style.TryParse(string text, out Style result)` | Tries to parse markup style text. |
| `Style.ToMarkup()` | Converts style back to markup text. |
| `StyleExtensions.Foreground(Color color)` | Creates a copy with a new foreground. |
| `StyleExtensions.Background(Color color)` | Creates a copy with a new background. |
| `StyleExtensions.Decoration(Decoration decoration)` | Creates a copy with a new decoration. |
| `Decoration` | Flags for bold, dim, italic, underline, blink, invert, conceal, strikethrough, and none. |
| `Link(string url)` | Represents an OSC 8 link. |
| `Link.Id` | Random link id. |
| `Link.Url` | Link URL. |
| `AnsiMarkupTagParser.Parse(string text)` | Parses a markup tag into style and optional link. |
| `AnsiMarkupTagParser.TryParse(...)` | Tries to parse a markup tag. |
| `AnsiMarkupHighlighter.Highlight(string markup, string query, Style style)` | Highlights query text inside markup. |
| `EscapeMarkup(this string? text)` | Escapes markup syntax. |
| `RemoveMarkup(this string? text)` | Removes markup syntax. |

## API Reference: Rx.Spectre.Console.Testing

Use `Rx.Spectre.Console.Testing` to test console output without relying on a
real terminal. Add it to the TUnit test project, using
`Rx.Spectre.Console.Testing.Reactive` for the System.Reactive family. Pass a test
console as an `IAnsiConsole` to the code under test to keep tests independent.

<!-- example: testing -->
```csharp
using Spectre.Console.Rx;
using Spectre.Console.Rx.Testing;
using TUnit.Assertions;
using TUnit.Assertions.Extensions;
using TUnit.Core;

public sealed class GreetingTests
{
    [Test]
    public async Task AcceptsScriptedName()
    {
        using var console = new TestConsole().Width(60).Interactive();
        console.Input.PushTextWithEnter("Ada");

        var name = console.Prompt(new TextPrompt<string>("Your name?"));
        console.MarkupLineInterpolated($"[green]Hello, {name}[/]");

        await Assert.That(console.Output).Contains("Hello, Ada");
    }
}
```

### `TestConsole`

| Member | Description |
| --- | --- |
| `TestConsole()` | Creates a fake ANSI console with output captured in a `StringWriter`. |
| `Profile` | Console profile. |
| `ExclusivityMode` | No-op exclusivity mode. |
| `Input` | `TestConsoleInput` used to queue keys and text. |
| `Pipeline` | Render pipeline from the underlying console. |
| `Cursor` | No-op cursor unless ANSI sequence emission is enabled. |
| `Output` | Complete captured output. |
| `Lines` | Captured output split into normalized lines. |
| `EmitAnsiSequences` | Keeps ANSI control segments when writing through `Write(IRenderable)`. `WriteAnsi` and `Clear` use the underlying ANSI pipeline directly. |
| `Clear(bool home)` | Clears the console. |
| `Write(IRenderable renderable)` | Writes a renderable to the captured output. |
| `WriteAnsi(Action<AnsiWriter> action)` | Writes ANSI through `AnsiWriter`. |
| `Dispose()` | Disposes the captured output writer. |

### `TestConsoleInput`

| Member | Description |
| --- | --- |
| `PushText(string input)` | Queues every character in a string. |
| `PushTextWithEnter(string input)` | Queues text and then `ConsoleKey.Enter`. |
| `PushCharacter(char input)` | Queues a single character. |
| `PushKey(ConsoleKey input)` | Queues a key. |
| `PushKey(ConsoleKeyInfo consoleKeyInfo)` | Queues a full key info value. |
| `IsKeyAvailable()` | Returns whether queued input is available. |
| `ReadKey(bool intercept)` | Reads the next queued key or throws if no input is available. |
| `ReadKeyAsync(bool intercept, CancellationToken cancellationToken)` | Waits for queued input until cancellation. |

### Test Console Extensions

| Member | Description |
| --- | --- |
| `Colors(ColorSystem colors)` | Sets color system capability. |
| `SupportsAnsi(bool enable)` | Enables or disables ANSI capability. |
| `SupportsUnicode(bool enable)` | Enables or disables Unicode capability. |
| `Interactive()` | Marks the console as interactive. |
| `Width(int width)` | Sets console width. |
| `Height(int)` | Sets console height. |
| `Size(Size size)` | Sets console width and height. |
| `EmitAnsiSequences()` | Enables ANSI sequence output and restores the real cursor implementation. |
| `TrimLines()`, `NormalizeLineEndings()` | Normalize captured text for assertions and snapshots. |
| `SetColor(Style style, Color color, bool foreground)` | Creates a copy of a style with a new foreground or background. |
| `And<T>(T value, Action<T> action)` | Runs an action and returns the original value for chaining. |

### `TestCapabilities`

| Member | Description |
| --- | --- |
| `ColorSystem` | Fake color system support. |
| `Ansi` | Fake ANSI support. |
| `Links` | Fake OSC 8 link support. |
| `Legacy` | Fake legacy terminal support. |
| `Interactive` | Fake interactivity support. |
| `Unicode` | Fake Unicode support. |
| `AlternateBuffer` | Fake alternate buffer support. |
| `CreateRenderContext(IAnsiConsole console)` | Creates `RenderOptions` from the fake capabilities. |

## Source Generator

`Rx.Spectre.Console.SourceGenerator` is a Roslyn analyzer package used to build
the core and ANSI projects. App projects get its generated members through the
runtime packages, including named `Color` values, `Emoji.Known`, and
`Spinner.Known`.

| File included as an `AdditionalFile` in the source build | What it generates |
| --- | --- |
| `colors.json` | Named colors, palettes, and the color lookup used by markup |
| `emoji.json` | Named emoji and the emoji lookup used by markup |
| `spinners_default.json`, `spinners_sindresorhus.json` | Known spinner definitions |

The [generator reference](docs/api/source-generator.md) lists the compiler
components and their entry points. Keep the expected filenames and schema when
editing the data in a source build.

## Examples

| Project | What it demonstrates |
| --- | --- |
| `StatusExample` | Observable status spinner updates, scheduled delays, log output, and `ctx.IsFinished()`. |
| `LiveExample` | Fluent live display animation using `LiveDisplayContext.Update`. |
| `LiveTableExample` | Reactive streaming table updates with cancellation and `Signal.Interval`. |
| `ProgressExample` | Reactive progress tasks, progress columns, indeterminate tasks, and observable completion. |
| `ProgressThreadExample` | Progress updates where background work reports into the console scheduler. |
| `CombinedExample` | Sequencing status, live display, and progress demos with `Signal.Concat`. |
| `ReactiveUIConsoleExample` | ReactiveUI initialization through `WithSpectreConsoleRx`, routed view models, reactive key handling, login navigation, and clean exit. |
| `UsingSpectreConsole` | Spectre.Console-compatible rendering examples, including JSON output. |
| `BenchmarkSuite1` | BenchmarkDotNet benchmarks for performance-sensitive console operations. |

Run a sample project from the repository root. Use the .NET 11 SDK to build the
solution. Install the .NET 10 and .NET 11 runtimes to run both test targets.

```bash
dotnet run --project src/StatusExample/StatusExample.csproj
dotnet run --project src/LiveTableExample/LiveTableExample.csproj
dotnet run --project src/ReactiveUIConsoleExample/ReactiveUIConsoleExample.csproj
```

Every example supports `--smoke-test` for a short run with redirected input
and output. The live table shows a finite stream by default. Use
`--continuous` to keep it running until Ctrl+C.

```bash
dotnet run --project src/ReactiveUIConsoleExample/ReactiveUIConsoleExample.csproj -- --smoke-test
```

## Testing

The solution uses TUnit and Microsoft Testing Platform compatible test projects.

```bash
dotnet test --solution src/Spectre.Console.Rx.slnx
```

The suite starts each example in a separate process, checks its output and exit
code, and stops the process tree if it exceeds the test deadline.

Run a no-build test pass after building:

```bash
dotnet test --solution src/Spectre.Console.Rx.slnx --no-build
```

Testing packages and helpers:

- `TUnit` drives the test framework.
- TUnit assertions compare rendered output with the checked-in text snapshots.
- `Rx.Spectre.Console.Testing` captures console output and queues fake input.

## Build

Build the full solution:

```bash
dotnet build src/Spectre.Console.Rx.slnx -warnaserror
```

Build with minimal output:

```bash
dotnet build src/Spectre.Console.Rx.slnx --no-restore -v:minimal
```

### Release versioning and signing

Run the [BuildDeploy workflow](.github/workflows/BuildDeploy.yml) manually on
`main`. For the major release after `2.0.7`, use `major` and channel `none`
to release `3.0.0`. Subsequent releases increment the selected component of
the latest stable tag. The `alpha`, `beta`, and `rc` channels add numbered
prerelease suffixes.

MinVer 8.0.0 uses the repository's unprefixed version tags. The release
workflow selects a version and passes it to MinVer for both the build and
pack steps, keeping the assembly and package versions aligned. Local builds
derive a prerelease version from Git history with a `3.0` minimum major/minor
version. The GitHub release creates the tag after publishing succeeds.

A file-based .NET tool verifies package identities and assembly layout before signing.
A separate Windows job uses [SafeSign](https://github.com/glennawatson/SafeSign)
with Certum to Authenticode-sign the packaged Spectre DLLs before
author-signing the NuGet archives. Both signatures use RFC 3161 timestamps.
The signing job verifies both signatures against the configured SHA-256
certificate fingerprint and checks that the bundled Microsoft
`System.Text.Json.dll` retains its original bytes.

Configure these secrets in the GitHub `release` environment:

| Secret | Used for |
| --- | --- |
| `CERTUM_USER_ID` | Certum SimplySign account |
| `CERTUM_OTP_URI` | TOTP enrollment URI or shared secret for the signing account |
| `CERTUM_CERT_FINGERPRINT` | SHA-256 fingerprint of the signing certificate registered with NuGet.org |
| `NUGET_USER` | NuGet.org account configured for OIDC trusted publishing for the release package IDs |

The signing script removes surrounding whitespace from `CERTUM_USER_ID` and
`CERTUM_OTP_URI`, and logs the TOTP settings without their values. When the
URI omits `algorithm` (or is a bare shared secret), SafeSign uses Certum's
SHA256 TOTP default with 6 digits and a 30-second period. For an enrollment
using a different algorithm, such as SHA1, specify it explicitly in the URI.

The script passes the account to SafeSign with `--provider-option email=...`.
SafeSign otherwise reads the Windows `USERNAME` variable before
`CERTUM_USER_ID` and logs in as the runner account.

If Certum returns HTTP 401 at login, confirm that `CERTUM_USER_ID` and
`CERTUM_OTP_URI` in this repository's `release` environment belong to the
same active SimplySign enrollment. Use the algorithm, digit count, and
period from that enrollment. Also check the runner's clock. The signing
certificate fingerprint is checked separately after authentication.

To verify signing before publishing, run BuildDeploy on `main` with
`signing_only` enabled. The workflow signs the Spectre assemblies with
Authenticode and author-signs the NuGet packages, then checks both signature
layers and uploads the `signed-nuget` artifact. The NuGet publish and
GitHub release jobs are skipped.

Only the verified artifact goes to NuGet.org and the GitHub release.
The release gate expects all 12 new package IDs. NuGet push conflicts are
treated as failures rather than silently skipping packages.

Before publishing the renamed packages, verify the NuGet.org trusted publishing
policy points at `ChrisPulman/Rx.Spectre.Console`, `BuildDeploy.yml` and the
`release` environment, with permission to create new package IDs. After all
new packages are publicly downloadable and a clean consumer restore succeeds,
deprecate each owned legacy `Spectre.Console.Rx*` package on NuGet.org using
the matching `Rx.Spectre.Console*` alternative. Keep existing versions
available for restores. Release
packages carry embedded debug symbols in their assemblies. Local
`dotnet pack` remains available for creating unsigned packages for development.

## Best Practices

- Compose console flows with observables and `Subscribe`.
- Use `ObserveOn(AnsiConsoleRx.Scheduler)` before mutating console contexts.
- Use `Signal.Timer`, `Signal.Interval`, `Concat`, `SelectMany`, and `Finally` instead of manual task loops where practical.
- Call `ctx.IsFinished()` for status and live displays.
- Call `ctx.Complete()` for progress contexts.
- Run one live console context at a time. Use `Signal.Concat` for sequences.
- Use `RunAsync` only at an application boundary that must await an observable.
- Keep prompt usage on the scheduler and adapt the prompt result back into an observable.
- Use `TestConsole` for deterministic tests instead of reading from or writing to the real terminal.
- Use the ReactiveUI package for routed console apps rather than configuring `RxApp` manually.

## Troubleshooting

### The app never exits

Make sure the active context is completed:

```csharp
ctx.IsFinished(); // status and live display
ctx.Complete();   // progress
```

### The console flickers or key presses are delayed

Make sure all console state changes are observed on the console scheduler:

```csharp
.ObserveOn(AnsiConsoleRx.Scheduler)
```

### Two live operations interfere with each other

Run them sequentially:

```csharp
Signal.Concat(firstLiveOperation, secondLiveOperation)
```

### ReactiveUI does not initialize

Configure ReactiveUI before creating routed view models:

```csharp
RxAppBuilder
    .CreateReactiveUIBuilder()
    .WithSpectreConsoleRx()
    .Build();
```

### Non-interactive CI cannot run a console example

Use smoke-test flags where available, or test rendering through
`Spectre.Console.Rx.Testing.TestConsole`.

## License

This project is licensed under the MIT license. See `LICENSE` in the project
root for details.

[Repository activity chart](https://repobeats.axiom.co/api/embed/616d5f8ba9f6f0d24125b559aefbcbb763c3dc58.svg)
