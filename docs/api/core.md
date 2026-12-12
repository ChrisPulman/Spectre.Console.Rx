# Core API reference

NuGet package `Spectre.Console.Rx`

These declaration excerpts list public types with their public and protected members. Inherited members appear on the declaring type. The reference uses the .NET 11 package assets.

[Return to the user guide](../../README.md)

## `Spectre.Console.Rx.Align`

Represents a renderable used to align content.

```csharp
public sealed class Align : Renderable
{
    protected override IEnumerable<Segment> Render(RenderOptions options, int maxWidth);
    protected override Measurement Measure(RenderOptions options, int maxWidth);
    public Align(IRenderable renderable, HorizontalAlignment horizontal, VerticalAlignment? vertical = default);
    public HorizontalAlignment Horizontal { get; set; }
    public VerticalAlignment? Vertical { get; set; }
    public int? Height { get; set; }
    public int? Width { get; set; }
    public static Align Center(IRenderable renderable, VerticalAlignment? vertical = default);
    public static Align Left(IRenderable renderable, VerticalAlignment? vertical = default);
    public static Align Right(IRenderable renderable, VerticalAlignment? vertical = default);
}
```

## `Spectre.Console.Rx.AlignExtensions`

Contains extension methods for Align.

```csharp
public static class AlignExtensions
{
    public static Align BottomAligned(this Align align);
    public static Align Height(this Align align, int? height);
    public static Align MiddleAligned(this Align align);
    public static Align TopAligned(this Align align);
    public static Align VerticalAlignment(this Align align, VerticalAlignment? vertical);
    public static Align Width(this Align align, int? width);
}
```

## `Spectre.Console.Rx.AlignableExtensions`

Contains extension methods for IAlignable.

```csharp
public static class AlignableExtensions
{
    public static T Alignment<T>(this T obj, Justify? alignment) where T : class, IAlignable;
    public static T Centered<T>(this T obj) where T : class, IAlignable;
    public static T LeftAligned<T>(this T obj) where T : class, IAlignable;
    public static T RightAligned<T>(this T obj) where T : class, IAlignable;
}
```

## `Spectre.Console.Rx.AnsiConsole`

A console capable of writing ANSI escape sequences.

```csharp
public static class AnsiConsole
{
    public static Color Background { get; set; }
    public static Color Foreground { get; set; }
    public static Decoration Decoration { get; set; }
    public static IAnsiConsole Console { get; set; }
    public static IAnsiConsole Create(AnsiConsoleSettings settings);
    public static IAnsiConsoleCursor Cursor { get; }
    public static LiveDisplay Live(IRenderable target);
    public static Profile Profile { get; }
    public static Progress Progress();
    public static Status Status();
    public static T? Ask<T>(string prompt);
    public static T? Ask<T>(string prompt, T? defaultValue);
    public static T? Prompt<T>(IPrompt<T?> prompt);
    public static Task AlternateScreenAsync(Func<Task> action);
    public static Task<T?> AskAsync<T>(string prompt, CancellationToken cancellationToken = default);
    public static Task<T?> AskAsync<T>(string prompt, T? defaultValue, CancellationToken cancellationToken = default);
    public static Task<T?> PromptAsync<T>(IPrompt<T?> prompt, CancellationToken cancellationToken = default);
    public static Task<bool> ConfirmAsync(string prompt, bool defaultValue = true, CancellationToken cancellationToken = default);
    public static bool Confirm(string prompt, bool defaultValue = true);
    public static string ExportCustom(IAnsiConsoleEncoder encoder);
    public static string ExportHtml();
    public static string ExportText();
    public static void AlternateScreen(Action action);
    public static void Clear();
    public static void Markup(IFormatProvider provider, string format, params object[] args);
    public static void Markup(string format, params object[] args);
    public static void Markup(string value);
    public static void MarkupInterpolated(FormattableString value);
    public static void MarkupInterpolated(IFormatProvider provider, FormattableString value);
    public static void MarkupLine(IFormatProvider provider, string format, params object[] args);
    public static void MarkupLine(string format, params object[] args);
    public static void MarkupLine(string value);
    public static void MarkupLineInterpolated(FormattableString value);
    public static void MarkupLineInterpolated(IFormatProvider provider, FormattableString value);
    public static void Record();
    public static void Reset();
    public static void ResetColors();
    public static void ResetDecoration();
    public static void Write(IFormatProvider provider, bool value);
    public static void Write(IFormatProvider provider, char value);
    public static void Write(IFormatProvider provider, char[] value);
    public static void Write(IFormatProvider provider, decimal value);
    public static void Write(IFormatProvider provider, double value);
    public static void Write(IFormatProvider provider, float value);
    public static void Write(IFormatProvider provider, int value);
    public static void Write(IFormatProvider provider, long value);
    public static void Write(IFormatProvider provider, string format, params object[] args);
    public static void Write(IFormatProvider provider, uint value);
    public static void Write(IFormatProvider provider, ulong value);
    public static void Write(IRenderable renderable);
    public static void Write(bool value);
    public static void Write(char value);
    public static void Write(char[] value);
    public static void Write(decimal value);
    public static void Write(double value);
    public static void Write(float value);
    public static void Write(int value);
    public static void Write(long value);
    public static void Write(string format, params object[] args);
    public static void Write(string value);
    public static void Write(uint value);
    public static void Write(ulong value);
    public static void WriteException(Exception exception, ExceptionFormats format = ExceptionFormats.Default);
    public static void WriteException(Exception exception, ExceptionSettings settings);
    public static void WriteLine();
    public static void WriteLine(IFormatProvider provider, bool value);
    public static void WriteLine(IFormatProvider provider, char value);
    public static void WriteLine(IFormatProvider provider, char[] value);
    public static void WriteLine(IFormatProvider provider, decimal value);
    public static void WriteLine(IFormatProvider provider, double value);
    public static void WriteLine(IFormatProvider provider, float value);
    public static void WriteLine(IFormatProvider provider, int value);
    public static void WriteLine(IFormatProvider provider, long value);
    public static void WriteLine(IFormatProvider provider, string format, params object[] args);
    public static void WriteLine(IFormatProvider provider, uint value);
    public static void WriteLine(IFormatProvider provider, ulong value);
    public static void WriteLine(bool value);
    public static void WriteLine(char value);
    public static void WriteLine(char[] value);
    public static void WriteLine(decimal value);
    public static void WriteLine(double value);
    public static void WriteLine(float value);
    public static void WriteLine(int value);
    public static void WriteLine(long value);
    public static void WriteLine(string format, params object[] args);
    public static void WriteLine(string value);
    public static void WriteLine(uint value);
    public static void WriteLine(ulong value);
}
```

## `Spectre.Console.Rx.AnsiConsoleExtensions`

Contains extension methods for IAnsiConsole.

```csharp
public static class AnsiConsoleExtensions
{
    public static LiveDisplay Live(this IAnsiConsole console, IRenderable target);
    public static Progress Progress(this IAnsiConsole console);
    public static Recorder CreateRecorder(this IAnsiConsole console);
    public static Status Status(this IAnsiConsole console);
    public static T? Ask<T>(this IAnsiConsole console, string prompt);
    public static T? Ask<T>(this IAnsiConsole console, string prompt, CultureInfo? culture);
    public static T? Prompt<T>(this IAnsiConsole console, IPrompt<T?> prompt);
    public static T? RunExclusive<T>(this IAnsiConsole console, Func<T?> func);
    public static Task AlternateScreenAsync(this IAnsiConsole console, Func<Task> action);
    public static Task<T?> AskAsync<T>(this IAnsiConsole console, string prompt, CancellationToken cancellationToken = default);
    public static Task<T?> AskAsync<T>(this IAnsiConsole console, string prompt, CultureInfo? culture, CancellationToken cancellationToken = default);
    public static Task<T?> PromptAsync<T>(this IAnsiConsole console, IPrompt<T?> prompt, CancellationToken cancellationToken = default);
    public static Task<T?> RunExclusive<T>(this IAnsiConsole console, Func<Task<T?>> func);
    public static Task<bool> ConfirmAsync(this IAnsiConsole console, string prompt, bool defaultValue = true, CancellationToken cancellationToken = default);
    public static bool Confirm(this IAnsiConsole console, string prompt, bool defaultValue = true);
    public static string ToAnsi(this IAnsiConsole console, IRenderable renderable);
    public static void AlternateScreen(this IAnsiConsole console, Action action);
    public static void Clear(this IAnsiConsole console);
    public static void Markup(this IAnsiConsole console, IFormatProvider provider, string format, params object[] args);
    public static void Markup(this IAnsiConsole console, string format, params object[] args);
    public static void Markup(this IAnsiConsole console, string value);
    public static void MarkupInterpolated(this IAnsiConsole console, FormattableString value);
    public static void MarkupInterpolated(this IAnsiConsole console, IFormatProvider provider, FormattableString value);
    public static void MarkupLine(this IAnsiConsole console, IFormatProvider provider, string format, params object[] args);
    public static void MarkupLine(this IAnsiConsole console, string format, params object[] args);
    public static void MarkupLine(this IAnsiConsole console, string value);
    public static void MarkupLineInterpolated(this IAnsiConsole console, FormattableString value);
    public static void MarkupLineInterpolated(this IAnsiConsole console, IFormatProvider provider, FormattableString value);
    public static void Write(this IAnsiConsole console, string text);
    public static void Write(this IAnsiConsole console, string text, Style? style);
    public static void WriteAnsi(this IAnsiConsole console, string sequence);
    public static void WriteException(this IAnsiConsole console, Exception exception, ExceptionFormats format = ExceptionFormats.Default);
    public static void WriteException(this IAnsiConsole console, Exception exception, ExceptionSettings settings);
    public static void WriteLine(this IAnsiConsole console);
    public static void WriteLine(this IAnsiConsole console, string text);
    public static void WriteLine(this IAnsiConsole console, string text, Style? style);
}
```

## `Spectre.Console.Rx.AnsiConsoleOutput`

Represents console output.

```csharp
public sealed class AnsiConsoleOutput : IAnsiConsoleOutput
{
    public AnsiConsoleOutput(TextWriter writer);
    public TextWriter Writer { get; }
    public bool IsTerminal { get; }
    public int Height { get; }
    public int Width { get; }
    public void SetEncoding(Encoding encoding);
}
```

## `Spectre.Console.Rx.AnsiConsoleRx`

Reactive entry points for Spectre.Console live experiences.

```csharp
public static class AnsiConsoleRx
{
    public static IObservable<LiveDisplayContext> Live(IRenderable renderable, Func<LiveDisplay, LiveDisplay>? addProperties = null);
    public static IObservable<ProgressContext> Progress(Func<Progress, Progress>? addProperties = null);
    public static IObservable<StatusContext> Status(string status, Func<Status, Status>? addProperties = null);
    public static IObservable<ValueTuple<ProgressContext, ProgressTask[]>> AddTasks(this IObservable<ProgressContext> source, Func<ProgressContext, ProgressTask[]> func);
    public static ISpectreConsoleScheduler Scheduler { get; }
    public static LiveDisplayContext Update(this LiveDisplayContext ctx, int delay, Action action);
    public static Task<LiveDisplayContext> UpdateAsync(this LiveDisplayContext ctx, TimeSpan delay, Action action, CancellationToken ct = default);
    public static bool HasFinished(this LiveDisplayContext ctx);
    public static bool HasFinished(this StatusContext ctx);
    public static void Complete(this LiveDisplayContext ctx);
    public static void Complete(this ProgressContext ctx);
    public static void Complete(this StatusContext ctx);
    public static void IsFinished(this LiveDisplayContext ctx);
    public static void IsFinished(this StatusContext ctx);
}
```

## `Spectre.Console.Rx.AnsiConsoleSettings`

Settings used when building a IAnsiConsole.

```csharp
public sealed class AnsiConsoleSettings
{
    public AnsiConsoleSettings();
    public AnsiSupport Ansi { get; set; }
    public ColorSystemSupport ColorSystem { get; set; }
    public Dictionary<string, string>? EnvironmentVariables { get; set; }
    public IAnsiConsoleInput? In { get; set; }
    public IAnsiConsoleOutput? Out { get; set; }
    public IExclusivityMode? ExclusivityMode { get; set; }
    public InteractionSupport Interactive { get; set; }
    public ProfileEnrichment Enrichment { get; set; }
}
```

## `Spectre.Console.Rx.BarChart`

A renderable (horizontal) bar chart.

```csharp
public sealed class BarChart : IHasCulture, Renderable
{
    protected override IEnumerable<Segment> Render(RenderOptions options, int maxWidth);
    protected override Measurement Measure(RenderOptions options, int maxWidth);
    public BarChart();
    public CultureInfo? Culture { get; set; }
    public Func<double, CultureInfo, string>? ValueFormatter { get; set; }
    public Justify? LabelAlignment { get; set; }
    public List<IBarChartItem> Data { get; }
    public bool ShowValues { get; set; }
    public double? MaxValue { get; set; }
    public int? Width { get; set; }
    public string? Label { get; set; }
}
```

## `Spectre.Console.Rx.BarChartExtensions`

Contains extension methods for BarChart.

```csharp
public static class BarChartExtensions
{
    public static BarChart AddItem(this BarChart chart, string label, double value, Color? color = default);
    public static BarChart AddItem<T>(this BarChart chart, T item) where T : IBarChartItem;
    public static BarChart AddItems<T>(this BarChart chart, IEnumerable<T> items) where T : IBarChartItem;
    public static BarChart AddItems<T>(this BarChart chart, IEnumerable<T?> items, Func<T?, BarChartItem> converter);
    public static BarChart CenterLabel(this BarChart chart);
    public static BarChart HideValues(this BarChart chart);
    public static BarChart Label(this BarChart chart, string? label);
    public static BarChart LeftAlignLabel(this BarChart chart);
    public static BarChart RightAlignLabel(this BarChart chart);
    public static BarChart ShowValues(this BarChart chart);
    public static BarChart ShowValues(this BarChart chart, bool show);
    public static BarChart UseValueFormatter(this BarChart chart, Func<double, CultureInfo, string>? func);
    public static BarChart UseValueFormatter(this BarChart chart, Func<double, string>? func);
    public static BarChart Width(this BarChart chart, int? width);
    public static BarChart WithMaxValue(this BarChart chart, double maxValue);
}
```

## `Spectre.Console.Rx.BarChartItem`

An item that's shown in a bar chart.

```csharp
public sealed class BarChartItem : IBarChartItem
{
    public BarChartItem(string label, double value, Color? color = default);
    public Color? Color { get; }
    public double Value { get; }
    public string Label { get; }
}
```

## `Spectre.Console.Rx.BoxBorder`

Represents a border.

```csharp
public abstract class BoxBorder
{
    protected BoxBorder();
    public abstract string GetPart(BoxBorderPart part);
    public static BoxBorder Ascii { get; }
    public static BoxBorder Beveled { get; }
    public static BoxBorder Dashed { get; }
    public static BoxBorder DashedWide { get; }
    public static BoxBorder Dotted { get; }
    public static BoxBorder Double { get; }
    public static BoxBorder DoubleHorizontal { get; }
    public static BoxBorder DoubleVertical { get; }
    public static BoxBorder Heavy { get; }
    public static BoxBorder HeavyDashed { get; }
    public static BoxBorder HeavyDashedWide { get; }
    public static BoxBorder HeavyDotted { get; }
    public static BoxBorder HeavyHorizontal { get; }
    public static BoxBorder HeavyVertical { get; }
    public static BoxBorder McGuganHorizontal { get; }
    public static BoxBorder McGuganVertical { get; }
    public static BoxBorder Near { get; }
    public static BoxBorder None { get; }
    public static BoxBorder Rounded { get; }
    public static BoxBorder RoundedDashed { get; }
    public static BoxBorder RoundedDashedWide { get; }
    public static BoxBorder RoundedDotted { get; }
    public static BoxBorder Square { get; }
    public virtual BoxBorder? SafeBorder { get; }
}
```

## `Spectre.Console.Rx.BoxExtensions`

Contains extension methods for BoxBorder.

```csharp
public static class BoxExtensions
{
    public static BoxBorder GetSafeBorder(this BoxBorder border, bool safe);
}
```

## `Spectre.Console.Rx.BreakdownChart`

A renderable breakdown chart.

```csharp
public sealed class BreakdownChart : IExpandable, IHasCulture, Renderable
{
    protected override IEnumerable<Segment> Render(RenderOptions options, int maxWidth);
    protected override Measurement Measure(RenderOptions options, int maxWidth);
    public BreakdownChart();
    public Color ValueColor { get; set; }
    public CultureInfo? Culture { get; set; }
    public Func<double, CultureInfo, string>? ValueFormatter { get; set; }
    public List<IBreakdownChartItem> Data { get; }
    public bool Compact { get; set; }
    public bool Expand { get; set; }
    public bool ShowTagValues { get; set; }
    public bool ShowTags { get; set; }
    public int? Width { get; set; }
}
```

## `Spectre.Console.Rx.BreakdownChartExtensions`

Contains extension methods for BreakdownChart.

```csharp
public static class BreakdownChartExtensions
{
    public static BreakdownChart AddItem(this BreakdownChart chart, string label, double value, Color color);
    public static BreakdownChart AddItem<T>(this BreakdownChart chart, T item) where T : IBreakdownChartItem;
    public static BreakdownChart AddItems<T>(this BreakdownChart chart, IEnumerable<T> items) where T : IBreakdownChartItem;
    public static BreakdownChart AddItems<T>(this BreakdownChart chart, IEnumerable<T?> items, Func<T?, IBreakdownChartItem> converter);
    public static BreakdownChart Compact(this BreakdownChart chart);
    public static BreakdownChart Compact(this BreakdownChart chart, bool compact);
    public static BreakdownChart FullSize(this BreakdownChart chart);
    public static BreakdownChart HideTagValues(this BreakdownChart chart);
    public static BreakdownChart HideTags(this BreakdownChart chart);
    public static BreakdownChart ShowPercentage(this BreakdownChart chart);
    public static BreakdownChart ShowTagValues(this BreakdownChart chart);
    public static BreakdownChart ShowTagValues(this BreakdownChart chart, bool show);
    public static BreakdownChart ShowTags(this BreakdownChart chart);
    public static BreakdownChart ShowTags(this BreakdownChart chart, bool show);
    public static BreakdownChart UseValueFormatter(this BreakdownChart chart, Func<double, CultureInfo, string>? func);
    public static BreakdownChart UseValueFormatter(this BreakdownChart chart, Func<double, string>? func);
    public static BreakdownChart Width(this BreakdownChart chart, int? width);
    public static BreakdownChart WithValueColor(this BreakdownChart chart, Color color);
}
```

## `Spectre.Console.Rx.BreakdownChartItem`

An item that's shown in a breakdown chart.

```csharp
public sealed class BreakdownChartItem : IBreakdownChartItem
{
    public BreakdownChartItem(string label, double value, Color color);
    public Color Color { get; }
    public double Value { get; }
    public string Label { get; }
}
```

## `Spectre.Console.Rx.Calendar`

A renderable calendar.

```csharp
public sealed class Calendar : IHasCulture, IHasTableBorder, JustInTimeRenderable
{
    protected override IRenderable Build();
    public Calendar(DateTime date);
    public Calendar(int year, int month);
    public Calendar(int year, int month, int day);
    public CultureInfo? Culture { get; set; }
    public IList<CalendarEvent> CalendarEvents { get; }
    public Style HighlightStyle { get; set; }
    public Style? BorderStyle { get; set; }
    public Style? HeaderStyle { get; set; }
    public TableBorder Border { get; set; }
    public bool ShowHeader { get; set; }
    public bool UseSafeBorder { get; set; }
    public int Day { get; set; }
    public int Month { get; set; }
    public int Year { get; set; }
}
```

## `Spectre.Console.Rx.CalendarEvent`

Represents a calendar event.

```csharp
public sealed class CalendarEvent
{
    public CalendarEvent(int year, int month, int day, Style? customHighlightStyle = default);
    public CalendarEvent(string description, int year, int month, int day, Style? customHighlightStyle = default);
    public Style? CustomHighlightStyle { get; }
    public int Day { get; }
    public int Month { get; }
    public int Year { get; }
    public string Description { get; }
}
```

## `Spectre.Console.Rx.CalendarExtensions`

Contains extension methods for Calendar.

```csharp
public static class CalendarExtensions
{
    public static Calendar AddCalendarEvent(this Calendar calendar, DateTime date, Style? customEventHighlightStyle = default);
    public static Calendar AddCalendarEvent(this Calendar calendar, int year, int month, int day, Style? customEventHighlightStyle = default);
    public static Calendar AddCalendarEvent(this Calendar calendar, string description, DateTime date, Style? customEventHighlightStyle = default);
    public static Calendar AddCalendarEvent(this Calendar calendar, string description, int year, int month, int day, Style? customEventHighlightStyle = default);
    public static Calendar HeaderStyle(this Calendar calendar, Style? style);
    public static Calendar HideHeader(this Calendar calendar);
    public static Calendar HighlightStyle(this Calendar calendar, Style? style);
    public static Calendar RemoveCalendarEvent(this Calendar calendar, DateTime date);
    public static Calendar RemoveCalendarEvent(this Calendar calendar, int year, int month, int day);
    public static Calendar RemoveCalendarEvent(this Calendar calendar, string description, DateTime date);
    public static Calendar RemoveCalendarEvent(this Calendar calendar, string description, int year, int month, int day);
    public static Calendar ShowHeader(this Calendar calendar);
}
```

## `Spectre.Console.Rx.Canvas`

Represents a renderable canvas.

```csharp
public sealed class Canvas : Renderable
{
    protected override IEnumerable<Segment> Render(RenderOptions options, int maxWidth);
    protected override Measurement Measure(RenderOptions options, int maxWidth);
    public Canvas SetPixel(int x, int y, Color color);
    public Canvas(int width, int height);
    public bool Scale { get; set; }
    public int Height { get; }
    public int PixelWidth { get; set; }
    public int Width { get; }
    public int? MaxWidth { get; set; }
}
```

## `Spectre.Console.Rx.Capabilities`

Represents terminal capabilities.

```csharp
public sealed class Capabilities : AnsiCapabilities, IReadOnlyCapabilities
{
    public Capabilities();
    public bool Interactive { get; set; }
    public bool Legacy { get; set; }
    public bool Unicode { get; set; }
    public static Capabilities Create(TextWriter writer, AnsiConsoleSettings settings, out Encoding encoding);
}
```

## `Spectre.Console.Rx.CharExtensions`

Contains extension methods for Char.

```csharp
public static class CharExtensions
{
    public static int GetCellWidth(this char character);
}
```

## `Spectre.Console.Rx.CircularTreeException`

Indicates that the tree being rendered includes a cycle, and cannot be rendered.

```csharp
public sealed class CircularTreeException : Exception
```

## `Spectre.Console.Rx.ColorBox`

ColorBox.

```csharp
public sealed class ColorBox : Renderable
{
    protected override IEnumerable<Segment> Render(RenderOptions options, int maxWidth);
    protected override Measurement Measure(RenderOptions options, int maxWidth);
    public ColorBox(int height);
    public ColorBox(int width, int height);
}
```

## `Spectre.Console.Rx.ColumnExtensions`

Contains extension methods for IColumn.

```csharp
public static class ColumnExtensions
{
    public static GridColumn Width(this GridColumn column, ProportionalWidth width);
    public static T NoWrap<T>(this T obj) where T : class, IColumn;
    public static T Width<T>(this T obj, int? width) where T : class, IColumn;
    public static TableColumn Width(this TableColumn column, ProportionalWidth width);
}
```

## `Spectre.Console.Rx.Columns`

Renders things in columns.

```csharp
public sealed class Columns : IExpandable, IPaddable, Renderable
{
    protected override IEnumerable<Segment> Render(RenderOptions options, int maxWidth);
    protected override Measurement Measure(RenderOptions options, int maxWidth);
    public Columns(IEnumerable<IRenderable> items);
    public Columns(IEnumerable<string> items);
    public Columns(params IRenderable[] items);
    public Padding? Padding { get; set; }
    public bool Expand { get; set; }
}
```

## `Spectre.Console.Rx.ConfirmationPrompt`

A prompt that is answered with a yes or no.

```csharp
public sealed class ConfirmationPrompt : IPrompt<bool>
{
    public ConfirmationPrompt(string prompt);
    public StringComparer Comparer { get; set; }
    public Style? ChoicesStyle { get; set; }
    public Style? DefaultValueStyle { get; set; }
    public Task<bool> ShowAsync(IAnsiConsole console, CancellationToken cancellationToken);
    public bool DefaultValue { get; set; }
    public bool RequireEnter { get; set; }
    public bool Show(IAnsiConsole console);
    public bool ShowChoices { get; set; }
    public bool ShowDefaultValue { get; set; }
    public char No { get; set; }
    public char Yes { get; set; }
    public string InvalidChoiceMessage { get; set; }
}
```

## `Spectre.Console.Rx.ConfirmationPromptExtensions`

Contains extension methods for ConfirmationPrompt.

```csharp
public static class ConfirmationPromptExtensions
{
    public static ConfirmationPrompt ChoicesStyle(this ConfirmationPrompt obj, Style? style);
    public static ConfirmationPrompt DefaultValueStyle(this ConfirmationPrompt obj, Style? style);
    public static ConfirmationPrompt HideChoices(this ConfirmationPrompt obj);
    public static ConfirmationPrompt HideDefaultValue(this ConfirmationPrompt obj);
    public static ConfirmationPrompt InvalidChoiceMessage(this ConfirmationPrompt obj, string message);
    public static ConfirmationPrompt No(this ConfirmationPrompt obj, char character);
    public static ConfirmationPrompt RequireEnter(this ConfirmationPrompt obj, bool require = true);
    public static ConfirmationPrompt ShowChoices(this ConfirmationPrompt obj);
    public static ConfirmationPrompt ShowChoices(this ConfirmationPrompt obj, bool show);
    public static ConfirmationPrompt ShowDefaultValue(this ConfirmationPrompt obj);
    public static ConfirmationPrompt ShowDefaultValue(this ConfirmationPrompt obj, bool show);
    public static ConfirmationPrompt Yes(this ConfirmationPrompt obj, char character);
}
```

## `Spectre.Console.Rx.ContextExtensions`

Reactive scheduling helpers for live Spectre.Console contexts.

```csharp
public static class ContextExtensions
{
    public static Task Schedule(this IContext context, Action<SpectreConsoleScheduler> action);
    public static Task Schedule(this IContext context, Func<SpectreConsoleScheduler, Task> action);
    public static Task Schedule(this IContext context, Func<bool> isComplete, Action<SpectreConsoleScheduler> action);
    public static Task Schedule(this IContext context, TimeSpan delay, Action action);
    public static Task Schedule(this IContext context, TimeSpan delay, Func<bool> isComplete, Action action);
    public static Task Schedule(this LiveDisplayContext context, Action<SpectreConsoleScheduler> action);
    public static Task Schedule(this LiveDisplayContext context, Func<SpectreConsoleScheduler, Task> action);
    public static Task Schedule(this LiveDisplayContext context, Func<bool> isComplete, Action<SpectreConsoleScheduler> action);
    public static Task Schedule(this LiveDisplayContext context, TimeSpan delay, Action action);
    public static Task Schedule(this LiveDisplayContext context, TimeSpan delay, Func<bool> isComplete, Action action);
    public static Task Schedule(this ProgressContext context, Action<SpectreConsoleScheduler> action);
    public static Task Schedule(this ProgressContext context, Func<SpectreConsoleScheduler, Task> action);
    public static Task Schedule(this ProgressContext context, Func<bool> isComplete, Action<SpectreConsoleScheduler> action);
    public static Task Schedule(this ProgressContext context, TimeSpan delay, Action action);
    public static Task Schedule(this ProgressContext context, TimeSpan delay, Func<bool> isComplete, Action action);
    public static Task Schedule(this StatusContext context, Action<SpectreConsoleScheduler> action);
    public static Task Schedule(this StatusContext context, Func<SpectreConsoleScheduler, Task> action);
    public static Task Schedule(this StatusContext context, Func<bool> isComplete, Action<SpectreConsoleScheduler> action);
    public static Task Schedule(this StatusContext context, TimeSpan delay, Action action);
    public static Task Schedule(this StatusContext context, TimeSpan delay, Func<bool> isComplete, Action action);
    public static Task<T?> Schedule<T>(this IContext context, Func<SpectreConsoleScheduler, Task<T?>> action);
    public static Task<T?> Schedule<T>(this LiveDisplayContext context, Func<SpectreConsoleScheduler, Task<T?>> action);
    public static Task<T?> Schedule<T>(this ProgressContext context, Func<SpectreConsoleScheduler, Task<T?>> action);
    public static Task<T?> Schedule<T>(this StatusContext context, Func<SpectreConsoleScheduler, Task<T?>> action);
}
```

## `Spectre.Console.Rx.ControlCode`

A control code.

```csharp
public sealed class ControlCode : Renderable
{
    protected override IEnumerable<Segment> Render(RenderOptions options, int maxWidth);
    protected override Measurement Measure(RenderOptions options, int maxWidth);
    public ControlCode(string control);
    public static ControlCode Create(IAnsiConsole console, Action<AnsiWriter> action);
    public static ControlCode Create(IReadOnlyCapabilities capabilities, Action<AnsiWriter> action);
}
```

## `Spectre.Console.Rx.CursorDirection`

Represents cursor direction.

```csharp
public enum CursorDirection
{
    Down = 1,
    Left = 2,
    Right = 3,
    Up = 0,
}
```

## `Spectre.Console.Rx.CursorExtensions`

Contains extension methods for IAnsiConsoleCursor.

```csharp
public static class CursorExtensions
{
    public static void Hide(this IAnsiConsoleCursor cursor);
    public static void MoveDown(this IAnsiConsoleCursor cursor);
    public static void MoveDown(this IAnsiConsoleCursor cursor, int steps);
    public static void MoveLeft(this IAnsiConsoleCursor cursor);
    public static void MoveLeft(this IAnsiConsoleCursor cursor, int steps);
    public static void MoveRight(this IAnsiConsoleCursor cursor);
    public static void MoveRight(this IAnsiConsoleCursor cursor, int steps);
    public static void MoveUp(this IAnsiConsoleCursor cursor);
    public static void MoveUp(this IAnsiConsoleCursor cursor, int steps);
    public static void Show(this IAnsiConsoleCursor cursor);
}
```

## `Spectre.Console.Rx.DownloadedColumn`

A column showing download progress.

```csharp
public sealed class DownloadedColumn : ProgressColumn
{
    public CultureInfo? Culture { get; set; }
    public DownloadedColumn();
    public FileSizeBase Base { get; set; }
    public bool ShowBits { get; set; }
    public override IRenderable Render(RenderOptions options, ProgressTask task, TimeSpan deltaTime);
}
```

## `Spectre.Console.Rx.ElapsedTimeColumn`

A column showing the elapsed time of a task.

```csharp
public sealed class ElapsedTimeColumn : ProgressColumn
{
    protected internal override bool NoWrap { get; }
    public ElapsedTimeColumn();
    public Style Style { get; set; }
    public override IRenderable Render(RenderOptions options, ProgressTask task, TimeSpan deltaTime);
    public override int? GetColumnWidth(RenderOptions options);
}
```

## `Spectre.Console.Rx.Emoji`

Utility for working with emojis.

```csharp
public static class Emoji
{
    public static string Replace(string value);
    public static void Remap(string tag, string emoji);
}
```

## `Spectre.Console.Rx.Emoji.Known`

Contains well-known emojis.

```csharp
public static class Emoji.Known
{
    public const string AButtonBloodType = "\uD83C\uDD70\uFE0F";
    public const string AbButtonBloodType = "\uD83C\uDD8E";
    public const string Abacus = "\uD83E\uDDEE";
    public const string Accordion = "\uD83E\uDE97";
    public const string AdhesiveBandage = "\uD83E\uDE79";
    public const string AdmissionTickets = "\uD83C\uDF9F\uFE0F";
    public const string AerialTramway = "\uD83D\uDEA1";
    public const string Airplane = "\u2708";
    public const string AirplaneArrival = "\uD83D\uDEEC";
    public const string AirplaneDeparture = "\uD83D\uDEEB";
    public const string AlarmClock = "\u23F0";
    public const string Alembic = "\u2697\uFE0F";
    public const string Alien = "\uD83D\uDC7D";
    public const string AlienMonster = "\uD83D\uDC7E";
    public const string Ambulance = "\uD83D\uDE91";
    public const string AmericanFootball = "\uD83C\uDFC8";
    public const string Amphora = "\uD83C\uDFFA";
    public const string AnatomicalHeart = "\uD83E\uDEC0";
    public const string Anchor = "\u2693";
    public const string AngerSymbol = "\uD83D\uDCA2";
    public const string AngryFace = "\uD83D\uDE20";
    public const string AngryFaceWithHorns = "\uD83D\uDC7F";
    public const string AnguishedFace = "\uD83D\uDE27";
    public const string Ant = "\uD83D\uDC1C";
    public const string AntennaBars = "\uD83D\uDCF6";
    public const string AnxiousFaceWithSweat = "\uD83D\uDE30";
    public const string Aquarius = "\u2652";
    public const string Aries = "\u2648";
    public const string ArticulatedLorry = "\uD83D\uDE9B";
    public const string ArtistPalette = "\uD83C\uDFA8";
    public const string AstonishedFace = "\uD83D\uDE32";
    public const string AtmSign = "\uD83C\uDFE7";
    public const string AtomSymbol = "\u269B\uFE0F";
    public const string AutoRickshaw = "\uD83D\uDEFA";
    public const string Automobile = "\uD83D\uDE97";
    public const string Avocado = "\uD83E\uDD51";
    public const string Axe = "\uD83E\uDE93";
    public const string BButtonBloodType = "\uD83C\uDD71\uFE0F";
    public const string Baby = "\uD83D\uDC76";
    public const string BabyAngel = "\uD83D\uDC7C";
    public const string BabyBottle = "\uD83C\uDF7C";
    public const string BabyChick = "\uD83D\uDC24";
    public const string BabySymbol = "\uD83D\uDEBC";
    public const string BackArrow = "\uD83D\uDD19";
    public const string BackhandIndexPointingDown = "\uD83D\uDC47";
    public const string BackhandIndexPointingLeft = "\uD83D\uDC48";
    public const string BackhandIndexPointingRight = "\uD83D\uDC49";
    public const string BackhandIndexPointingUp = "\uD83D\uDC46";
    public const string Backpack = "\uD83C\uDF92";
    public const string Bacon = "\uD83E\uDD53";
    public const string Badger = "\uD83E\uDDA1";
    public const string Badminton = "\uD83C\uDFF8";
    public const string Bagel = "\uD83E\uDD6F";
    public const string BaggageClaim = "\uD83D\uDEC4";
    public const string BaguetteBread = "\uD83E\uDD56";
    public const string BalanceScale = "\u2696\uFE0F";
    public const string Bald = "\uD83E\uDDB2";
    public const string BalletShoes = "\uD83E\uDE70";
    public const string Balloon = "\uD83C\uDF88";
    public const string BallotBoxWithBallot = "\uD83D\uDDF3\uFE0F";
    public const string Banana = "\uD83C\uDF4C";
    public const string Banjo = "\uD83E\uDE95";
    public const string Bank = "\uD83C\uDFE6";
    public const string BarChart = "\uD83D\uDCCA";
    public const string BarberPole = "\uD83D\uDC88";
    public const string Baseball = "\u26BE";
    public const string Basket = "\uD83E\uDDFA";
    public const string Basketball = "\uD83C\uDFC0";
    public const string Bat = "\uD83E\uDD87";
    public const string Bathtub = "\uD83D\uDEC1";
    public const string Battery = "\uD83D\uDD0B";
    public const string BeachWithUmbrella = "\uD83C\uDFD6\uFE0F";
    public const string BeamingFaceWithSmilingEyes = "\uD83D\uDE01";
    public const string Beans = "\uD83E\uDED8";
    public const string Bear = "\uD83D\uDC3B";
    public const string BeatingHeart = "\uD83D\uDC93";
    public const string Beaver = "\uD83E\uDDAB";
    public const string Bed = "\uD83D\uDECF\uFE0F";
    public const string BeerMug = "\uD83C\uDF7A";
    public const string Beetle = "\uD83E\uDEB2";
    public const string Bell = "\uD83D\uDD14";
    public const string BellPepper = "\uD83E\uDED1";
    public const string BellWithSlash = "\uD83D\uDD15";
    public const string BellhopBell = "\uD83D\uDECE\uFE0F";
    public const string BentoBox = "\uD83C\uDF71";
    public const string BeverageBox = "\uD83E\uDDC3";
    public const string Bicycle = "\uD83D\uDEB2";
    public const string Bikini = "\uD83D\uDC59";
    public const string BilledCap = "\uD83E\uDDE2";
    public const string Biohazard = "\u2623\uFE0F";
    public const string Bird = "\uD83D\uDC26";
    public const string BirthdayCake = "\uD83C\uDF82";
    public const string Bison = "\uD83E\uDDAC";
    public const string BitingLip = "\uD83E\uDEE6";
    public const string BlackCircle = "\u26AB";
    public const string BlackFlag = "\uD83C\uDFF4";
    public const string BlackHeart = "\uD83D\uDDA4";
    public const string BlackLargeSquare = "\u2B1B";
    public const string BlackMediumSmallSquare = "\u25FE";
    public const string BlackMediumSquare = "\u25FC\uFE0F";
    public const string BlackNib = "\u2712";
    public const string BlackSmallSquare = "\u25AA\uFE0F";
    public const string BlackSquareButton = "\uD83D\uDD32";
    public const string Blossom = "\uD83C\uDF3C";
    public const string Blowfish = "\uD83D\uDC21";
    public const string BlueBook = "\uD83D\uDCD8";
    public const string BlueCircle = "\uD83D\uDD35";
    public const string BlueHeart = "\uD83D\uDC99";
    public const string BlueSquare = "\uD83D\uDFE6";
    public const string Blueberries = "\uD83E\uDED0";
    public const string Boar = "\uD83D\uDC17";
    public const string Bomb = "\uD83D\uDCA3";
    public const string Bone = "\uD83E\uDDB4";
    public const string Bookmark = "\uD83D\uDD16";
    public const string BookmarkTabs = "\uD83D\uDCD1";
    public const string Books = "\uD83D\uDCDA";
    public const string Boomerang = "\uD83E\uDE83";
    public const string BottleWithPoppingCork = "\uD83C\uDF7E";
    public const string Bouquet = "\uD83D\uDC90";
    public const string BowAndArrow = "\uD83C\uDFF9";
    public const string BowlWithSpoon = "\uD83E\uDD63";
    public const string Bowling = "\uD83C\uDFB3";
    public const string BoxingGlove = "\uD83E\uDD4A";
    public const string Boy = "\uD83D\uDC66";
    public const string Brain = "\uD83E\uDDE0";
    public const string Bread = "\uD83C\uDF5E";
    public const string BreastFeeding = "\uD83E\uDD31";
    public const string Brick = "\uD83E\uDDF1";
    public const string BridgeAtNight = "\uD83C\uDF09";
    public const string Briefcase = "\uD83D\uDCBC";
    public const string Briefs = "\uD83E\uDE72";
    public const string BrightButton = "\uD83D\uDD06";
    public const string Broccoli = "\uD83E\uDD66";
    public const string BrokenHeart = "\uD83D\uDC94";
    public const string Broom = "\uD83E\uDDF9";
    public const string BrownCircle = "\uD83D\uDFE4";
    public const string BrownHeart = "\uD83E\uDD0E";
    public const string BrownSquare = "\uD83D\uDFEB";
    public const string BubbleTea = "\uD83E\uDDCB";
    public const string Bubbles = "\uD83E\uDEE7";
    public const string Bucket = "\uD83E\uDEA3";
    public const string Bug = "\uD83D\uDC1B";
    public const string BuildingConstruction = "\uD83C\uDFD7\uFE0F";
    public const string BulletTrain = "\uD83D\uDE85";
    public const string Bullseye = "\uD83C\uDFAF";
    public const string Burrito = "\uD83C\uDF2F";
    public const string Bus = "\uD83D\uDE8C";
    public const string BusStop = "\uD83D\uDE8F";
    public const string BustInSilhouette = "\uD83D\uDC64";
    public const string BustsInSilhouette = "\uD83D\uDC65";
    public const string Butter = "\uD83E\uDDC8";
    public const string Butterfly = "\uD83E\uDD8B";
    public const string Cactus = "\uD83C\uDF35";
    public const string Calendar = "\uD83D\uDCC5";
    public const string CallMeHand = "\uD83E\uDD19";
    public const string Camel = "\uD83D\uDC2A";
    public const string Camera = "\uD83D\uDCF7";
    public const string CameraWithFlash = "\uD83D\uDCF8";
    public const string Camping = "\uD83C\uDFD5\uFE0F";
    public const string Cancer = "\u264B";
    public const string Candle = "\uD83D\uDD6F\uFE0F";
    public const string Candy = "\uD83C\uDF6C";
    public const string CannedFood = "\uD83E\uDD6B";
    public const string Canoe = "\uD83D\uDEF6";
    public const string Capricorn = "\u2651";
    public const string CardFileBox = "\uD83D\uDDC3\uFE0F";
    public const string CardIndex = "\uD83D\uDCC7";
    public const string CardIndexDividers = "\uD83D\uDDC2\uFE0F";
    public const string CarouselHorse = "\uD83C\uDFA0";
    public const string CarpStreamer = "\uD83C\uDF8F";
    public const string CarpentrySaw = "\uD83E\uDE9A";
    public const string Carrot = "\uD83E\uDD55";
    public const string Castle = "\uD83C\uDFF0";
    public const string Cat = "\uD83D\uDC08";
    public const string CatFace = "\uD83D\uDC31";
    public const string CatWithTearsOfJoy = "\uD83D\uDE39";
    public const string CatWithWrySmile = "\uD83D\uDE3C";
    public const string Chains = "\u26D3\uFE0F";
    public const string Chair = "\uD83E\uDE91";
    public const string ChartDecreasing = "\uD83D\uDCC9";
    public const string ChartIncreasing = "\uD83D\uDCC8";
    public const string ChartIncreasingWithYen = "\uD83D\uDCB9";
    public const string CheckBoxWithCheck = "\u2611\uFE0F";
    public const string CheckMark = "\u2714";
    public const string CheckMarkButton = "\u2705";
    public const string CheeseWedge = "\uD83E\uDDC0";
    public const string ChequeredFlag = "\uD83C\uDFC1";
    public const string Cherries = "\uD83C\uDF52";
    public const string CherryBlossom = "\uD83C\uDF38";
    public const string ChessPawn = "\u265F\uFE0F";
    public const string Chestnut = "\uD83C\uDF30";
    public const string Chicken = "\uD83D\uDC14";
    public const string Child = "\uD83E\uDDD2";
    public const string ChildrenCrossing = "\uD83D\uDEB8";
    public const string Chipmunk = "\uD83D\uDC3F\uFE0F";
    public const string ChocolateBar = "\uD83C\uDF6B";
    public const string Chopsticks = "\uD83E\uDD62";
    public const string ChristmasTree = "\uD83C\uDF84";
    public const string Church = "\u26EA";
    public const string Cigarette = "\uD83D\uDEAC";
    public const string Cinema = "\uD83C\uDFA6";
    public const string CircledM = "\u24C2\uFE0F";
    public const string CircusTent = "\uD83C\uDFAA";
    public const string Cityscape = "\uD83C\uDFD9\uFE0F";
    public const string CityscapeAtDusk = "\uD83C\uDF06";
    public const string ClButton = "\uD83C\uDD91";
    public const string Clamp = "\uD83D\uDDDC\uFE0F";
    public const string ClapperBoard = "\uD83C\uDFAC";
    public const string ClappingHands = "\uD83D\uDC4F";
    public const string ClassicalBuilding = "\uD83C\uDFDB\uFE0F";
    public const string ClinkingBeerMugs = "\uD83C\uDF7B";
    public const string ClinkingGlasses = "\uD83E\uDD42";
    public const string Clipboard = "\uD83D\uDCCB";
    public const string ClockwiseVerticalArrows = "\uD83D\uDD03";
    public const string ClosedBook = "\uD83D\uDCD5";
    public const string ClosedMailboxWithLoweredFlag = "\uD83D\uDCEA";
    public const string ClosedMailboxWithRaisedFlag = "\uD83D\uDCEB";
    public const string ClosedUmbrella = "\uD83C\uDF02";
    public const string Cloud = "\u2601\uFE0F";
    public const string CloudWithLightning = "\uD83C\uDF29\uFE0F";
    public const string CloudWithLightningAndRain = "\u26C8\uFE0F";
    public const string CloudWithRain = "\uD83C\uDF27\uFE0F";
    public const string CloudWithSnow = "\uD83C\uDF28\uFE0F";
    public const string ClownFace = "\uD83E\uDD21";
    public const string ClubSuit = "\u2663\uFE0F";
    public const string ClutchBag = "\uD83D\uDC5D";
    public const string Coat = "\uD83E\uDDE5";
    public const string Cockroach = "\uD83E\uDEB3";
    public const string CocktailGlass = "\uD83C\uDF78";
    public const string Coconut = "\uD83E\uDD65";
    public const string Coffin = "\u26B0\uFE0F";
    public const string Coin = "\uD83E\uDE99";
    public const string ColdFace = "\uD83E\uDD76";
    public const string Collision = "\uD83D\uDCA5";
    public const string Comet = "\u2604\uFE0F";
    public const string Compass = "\uD83E\uDDED";
    public const string ComputerDisk = "\uD83D\uDCBD";
    public const string ComputerMouse = "\uD83D\uDDB1\uFE0F";
    public const string ConfettiBall = "\uD83C\uDF8A";
    public const string ConfoundedFace = "\uD83D\uDE16";
    public const string ConfusedFace = "\uD83D\uDE15";
    public const string Construction = "\uD83D\uDEA7";
    public const string ConstructionWorker = "\uD83D\uDC77";
    public const string ControlKnobs = "\uD83C\uDF9B\uFE0F";
    public const string ConvenienceStore = "\uD83C\uDFEA";
    public const string CookedRice = "\uD83C\uDF5A";
    public const string Cookie = "\uD83C\uDF6A";
    public const string Cooking = "\uD83C\uDF73";
    public const string CoolButton = "\uD83C\uDD92";
    public const string Copyright = "\u00A9\uFE0F";
    public const string Coral = "\uD83E\uDEB8";
    public const string CouchAndLamp = "\uD83D\uDECB\uFE0F";
    public const string CounterclockwiseArrowsButton = "\uD83D\uDD04";
    public const string CoupleWithHeart = "\uD83D\uDC91";
    public const string Cow = "\uD83D\uDC04";
    public const string CowFace = "\uD83D\uDC2E";
    public const string CowboyHatFace = "\uD83E\uDD20";
    public const string Crab = "\uD83E\uDD80";
    public const string Crayon = "\uD83D\uDD8D\uFE0F";
    public const string CreditCard = "\uD83D\uDCB3";
    public const string CrescentMoon = "\uD83C\uDF19";
    public const string Cricket = "\uD83E\uDD97";
    public const string CricketGame = "\uD83C\uDFCF";
    public const string Crocodile = "\uD83D\uDC0A";
    public const string Croissant = "\uD83E\uDD50";
    public const string CrossMark = "\u274C";
    public const string CrossMarkButton = "\u274E";
    public const string CrossedFingers = "\uD83E\uDD1E";
    public const string CrossedFlags = "\uD83C\uDF8C";
    public const string CrossedSwords = "\u2694\uFE0F";
    public const string Crown = "\uD83D\uDC51";
    public const string Crutch = "\uD83E\uDE7C";
    public const string CryingCat = "\uD83D\uDE3F";
    public const string CryingFace = "\uD83D\uDE22";
    public const string CrystalBall = "\uD83D\uDD2E";
    public const string Cucumber = "\uD83E\uDD52";
    public const string CupWithStraw = "\uD83E\uDD64";
    public const string Cupcake = "\uD83E\uDDC1";
    public const string CurlingStone = "\uD83E\uDD4C";
    public const string CurlyHair = "\uD83E\uDDB1";
    public const string CurlyLoop = "\u27B0";
    public const string CurrencyExchange = "\uD83D\uDCB1";
    public const string CurryRice = "\uD83C\uDF5B";
    public const string Custard = "\uD83C\uDF6E";
    public const string Customs = "\uD83D\uDEC3";
    public const string CutOfMeat = "\uD83E\uDD69";
    public const string Cyclone = "\uD83C\uDF00";
    public const string Dagger = "\uD83D\uDDE1\uFE0F";
    public const string Dango = "\uD83C\uDF61";
    public const string DarkSkinTone = "\uD83C\uDFFF";
    public const string DashingAway = "\uD83D\uDCA8";
    public const string DeafPerson = "\uD83E\uDDCF";
    public const string DeciduousTree = "\uD83C\uDF33";
    public const string Deer = "\uD83E\uDD8C";
    public const string DeliveryTruck = "\uD83D\uDE9A";
    public const string DepartmentStore = "\uD83C\uDFEC";
    public const string DerelictHouse = "\uD83C\uDFDA\uFE0F";
    public const string Desert = "\uD83C\uDFDC\uFE0F";
    public const string DesertIsland = "\uD83C\uDFDD\uFE0F";
    public const string DesktopComputer = "\uD83D\uDDA5\uFE0F";
    public const string Detective = "\uD83D\uDD75\uFE0F";
    public const string DiamondSuit = "\u2666\uFE0F";
    public const string DiamondWithADot = "\uD83D\uDCA0";
    public const string DimButton = "\uD83D\uDD05";
    public const string DisappointedFace = "\uD83D\uDE1E";
    public const string DisguisedFace = "\uD83E\uDD78";
    public const string DistortedFace = "\uD83E\uDEEA\uFE0F";
    public const string Divide = "\u2797";
    public const string DivingMask = "\uD83E\uDD3F";
    public const string DiyaLamp = "\uD83E\uDE94";
    public const string Dizzy = "\uD83D\uDCAB";
    public const string Dna = "\uD83E\uDDEC";
    public const string Dodo = "\uD83E\uDDA4";
    public const string Dog = "\uD83D\uDC15";
    public const string DogFace = "\uD83D\uDC36";
    public const string DollarBanknote = "\uD83D\uDCB5";
    public const string Dolphin = "\uD83D\uDC2C";
    public const string Donkey = "\uD83E\uDECF";
    public const string Door = "\uD83D\uDEAA";
    public const string DottedLineFace = "\uD83E\uDEE5";
    public const string DottedSixPointedStar = "\uD83D\uDD2F";
    public const string DoubleCurlyLoop = "\u27BF";
    public const string DoubleExclamationMark = "\u203C\uFE0F";
    public const string Doughnut = "\uD83C\uDF69";
    public const string Dove = "\uD83D\uDD4A\uFE0F";
    public const string DownArrow = "\u2B07";
    public const string DownLeftArrow = "\u2199\uFE0F";
    public const string DownRightArrow = "\u2198\uFE0F";
    public const string DowncastFaceWithSweat = "\uD83D\uDE13";
    public const string DownwardsButton = "\uD83D\uDD3D";
    public const string Dragon = "\uD83D\uDC09";
    public const string DragonFace = "\uD83D\uDC32";
    public const string Dress = "\uD83D\uDC57";
    public const string DroolingFace = "\uD83E\uDD24";
    public const string DropOfBlood = "\uD83E\uDE78";
    public const string Droplet = "\uD83D\uDCA7";
    public const string Drum = "\uD83E\uDD41";
    public const string Duck = "\uD83E\uDD86";
    public const string Dumpling = "\uD83E\uDD5F";
    public const string Dvd = "\uD83D\uDCC0";
    public const string EMail = "\uD83D\uDCE7";
    public const string Eagle = "\uD83E\uDD85";
    public const string Ear = "\uD83D\uDC42";
    public const string EarOfCorn = "\uD83C\uDF3D";
    public const string EarWithHearingAid = "\uD83E\uDDBB";
    public const string Egg = "\uD83E\uDD5A";
    public const string Eggplant = "\uD83C\uDF46";
    public const string EightOClock = "\uD83D\uDD57";
    public const string EightPointedStar = "\u2734";
    public const string EightSpokedAsterisk = "\u2733";
    public const string EightThirty = "\uD83D\uDD63";
    public const string EjectButton = "\u23CF\uFE0F";
    public const string ElectricPlug = "\uD83D\uDD0C";
    public const string Elephant = "\uD83D\uDC18";
    public const string Elevator = "\uD83D\uDED7";
    public const string ElevenOClock = "\uD83D\uDD5A";
    public const string ElevenThirty = "\uD83D\uDD66";
    public const string Elf = "\uD83E\uDDDD";
    public const string EmptyNest = "\uD83E\uDEB9";
    public const string EndArrow = "\uD83D\uDD1A";
    public const string EnragedFace = "\uD83D\uDE21";
    public const string Envelope = "\u2709";
    public const string EnvelopeWithArrow = "\uD83D\uDCE9";
    public const string EuroBanknote = "\uD83D\uDCB6";
    public const string EvergreenTree = "\uD83C\uDF32";
    public const string Ewe = "\uD83D\uDC11";
    public const string ExclamationQuestionMark = "\u2049\uFE0F";
    public const string ExplodingHead = "\uD83E\uDD2F";
    public const string ExpressionlessFace = "\uD83D\uDE11";
    public const string Eye = "\uD83D\uDC41\uFE0F";
    public const string Eyes = "\uD83D\uDC40";
    public const string FaceBlowingAKiss = "\uD83D\uDE18";
    public const string FaceHoldingBackTears = "\uD83E\uDD79";
    public const string FaceSavoringFood = "\uD83D\uDE0B";
    public const string FaceScreamingInFear = "\uD83D\uDE31";
    public const string FaceVomiting = "\uD83E\uDD2E";
    public const string FaceWithBagsUnderEyes = "\uD83E\uDEE9";
    public const string FaceWithCrossedOutEyes = "\uD83D\uDE35";
    public const string FaceWithDiagonalMouth = "\uD83E\uDEE4";
    public const string FaceWithHandOverMouth = "\uD83E\uDD2D";
    public const string FaceWithHeadBandage = "\uD83E\uDD15";
    public const string FaceWithMedicalMask = "\uD83D\uDE37";
    public const string FaceWithMonocle = "\uD83E\uDDD0";
    public const string FaceWithOpenEyesAndHandOverMouth = "\uD83E\uDEE2";
    public const string FaceWithOpenMouth = "\uD83D\uDE2E";
    public const string FaceWithPeekingEye = "\uD83E\uDEE3";
    public const string FaceWithRaisedEyebrow = "\uD83E\uDD28";
    public const string FaceWithRollingEyes = "\uD83D\uDE44";
    public const string FaceWithSteamFromNose = "\uD83D\uDE24";
    public const string FaceWithSymbolsOnMouth = "\uD83E\uDD2C";
    public const string FaceWithTearsOfJoy = "\uD83D\uDE02";
    public const string FaceWithThermometer = "\uD83E\uDD12";
    public const string FaceWithTongue = "\uD83D\uDE1B";
    public const string FaceWithoutMouth = "\uD83D\uDE36";
    public const string Factory = "\uD83C\uDFED";
    public const string Fairy = "\uD83E\uDDDA";
    public const string Falafel = "\uD83E\uDDC6";
    public const string FallenLeaf = "\uD83C\uDF42";
    public const string Family = "\uD83D\uDC6A";
    public const string FastDownButton = "\u23EC";
    public const string FastForwardButton = "\u23E9";
    public const string FastReverseButton = "\u23EA";
    public const string FastUpButton = "\u23EB";
    public const string FaxMachine = "\uD83D\uDCE0";
    public const string FearfulFace = "\uD83D\uDE28";
    public const string Feather = "\uD83E\uDEB6";
    public const string FemaleSign = "\u2640\uFE0F";
    public const string FerrisWheel = "\uD83C\uDFA1";
    public const string Ferry = "\u26F4\uFE0F";
    public const string FieldHockey = "\uD83C\uDFD1";
    public const string FightCloud = "\uD83E\uDEEF\uFE0F";
    public const string FileCabinet = "\uD83D\uDDC4\uFE0F";
    public const string FileFolder = "\uD83D\uDCC1";
    public const string FilmFrames = "\uD83C\uDF9E\uFE0F";
    public const string FilmProjector = "\uD83D\uDCFD\uFE0F";
    public const string Fingerprint = "\uD83E\uDEC6";
    public const string Fire = "\uD83D\uDD25";
    public const string FireEngine = "\uD83D\uDE92";
    public const string FireExtinguisher = "\uD83E\uDDEF";
    public const string Firecracker = "\uD83E\uDDE8";
    public const string Fireworks = "\uD83C\uDF86";
    public const string FirstPlaceMedal = "\uD83E\uDD47";
    public const string FirstQuarterMoon = "\uD83C\uDF13";
    public const string FirstQuarterMoonFace = "\uD83C\uDF1B";
    public const string Fish = "\uD83D\uDC1F";
    public const string FishCakeWithSwirl = "\uD83C\uDF65";
    public const string FishingPole = "\uD83C\uDFA3";
    public const string FiveOClock = "\uD83D\uDD54";
    public const string FiveThirty = "\uD83D\uDD60";
    public const string FlagInHole = "\u26F3";
    public const string Flamingo = "\uD83E\uDDA9";
    public const string Flashlight = "\uD83D\uDD26";
    public const string FlatShoe = "\uD83E\uDD7F";
    public const string Flatbread = "\uD83E\uDED3";
    public const string FleurDeLis = "\u269C\uFE0F";
    public const string FlexedBiceps = "\uD83D\uDCAA";
    public const string FloppyDisk = "\uD83D\uDCBE";
    public const string FlowerPlayingCards = "\uD83C\uDFB4";
    public const string FlushedFace = "\uD83D\uDE33";
    public const string Flute = "\uD83E\uDE88";
    public const string Fly = "\uD83E\uDEB0";
    public const string FlyingDisc = "\uD83E\uDD4F";
    public const string FlyingSaucer = "\uD83D\uDEF8";
    public const string Fog = "\uD83C\uDF2B\uFE0F";
    public const string Foggy = "\uD83C\uDF01";
    public const string FoldedHands = "\uD83D\uDE4F";
    public const string FoldingHandFan = "\uD83E\uDEAD";
    public const string Fondue = "\uD83E\uDED5";
    public const string Foot = "\uD83E\uDDB6";
    public const string Footprints = "\uD83D\uDC63";
    public const string ForkAndKnife = "\uD83C\uDF74";
    public const string ForkAndKnifeWithPlate = "\uD83C\uDF7D\uFE0F";
    public const string FortuneCookie = "\uD83E\uDD60";
    public const string Fountain = "\u26F2";
    public const string FountainPen = "\uD83D\uDD8B\uFE0F";
    public const string FourLeafClover = "\uD83C\uDF40";
    public const string FourOClock = "\uD83D\uDD53";
    public const string FourThirty = "\uD83D\uDD5F";
    public const string Fox = "\uD83E\uDD8A";
    public const string FramedPicture = "\uD83D\uDDBC\uFE0F";
    public const string FreeButton = "\uD83C\uDD93";
    public const string FrenchFries = "\uD83C\uDF5F";
    public const string FriedShrimp = "\uD83C\uDF64";
    public const string Frog = "\uD83D\uDC38";
    public const string FrontFacingBabyChick = "\uD83D\uDC25";
    public const string FrowningFace = "\u2639\uFE0F";
    public const string FrowningFaceWithOpenMouth = "\uD83D\uDE26";
    public const string FuelPump = "\u26FD";
    public const string FullMoon = "\uD83C\uDF15";
    public const string FullMoonFace = "\uD83C\uDF1D";
    public const string FuneralUrn = "\u26B1\uFE0F";
    public const string GameDie = "\uD83C\uDFB2";
    public const string Garlic = "\uD83E\uDDC4";
    public const string Gear = "\u2699\uFE0F";
    public const string GemStone = "\uD83D\uDC8E";
    public const string Gemini = "\u264A";
    public const string Genie = "\uD83E\uDDDE";
    public const string Ghost = "\uD83D\uDC7B";
    public const string GingerRoot = "\uD83E\uDEDA";
    public const string Giraffe = "\uD83E\uDD92";
    public const string Girl = "\uD83D\uDC67";
    public const string GlassOfMilk = "\uD83E\uDD5B";
    public const string Glasses = "\uD83D\uDC53";
    public const string GlobeShowingAmericas = "\uD83C\uDF0E";
    public const string GlobeShowingAsiaAustralia = "\uD83C\uDF0F";
    public const string GlobeShowingEuropeAfrica = "\uD83C\uDF0D";
    public const string GlobeWithMeridians = "\uD83C\uDF10";
    public const string Gloves = "\uD83E\uDDE4";
    public const string GlowingStar = "\uD83C\uDF1F";
    public const string GoalNet = "\uD83E\uDD45";
    public const string Goat = "\uD83D\uDC10";
    public const string Goblin = "\uD83D\uDC7A";
    public const string Goggles = "\uD83E\uDD7D";
    public const string Goose = "\uD83E\uDEBF";
    public const string Gorilla = "\uD83E\uDD8D";
    public const string GraduationCap = "\uD83C\uDF93";
    public const string Grapes = "\uD83C\uDF47";
    public const string GreenApple = "\uD83C\uDF4F";
    public const string GreenBook = "\uD83D\uDCD7";
    public const string GreenCircle = "\uD83D\uDFE2";
    public const string GreenHeart = "\uD83D\uDC9A";
    public const string GreenSalad = "\uD83E\uDD57";
    public const string GreenSquare = "\uD83D\uDFE9";
    public const string GreyHeart = "\uD83E\uDE76";
    public const string GrimacingFace = "\uD83D\uDE2C";
    public const string GrinningCat = "\uD83D\uDE3A";
    public const string GrinningCatWithSmilingEyes = "\uD83D\uDE38";
    public const string GrinningFace = "\uD83D\uDE00";
    public const string GrinningFaceWithBigEyes = "\uD83D\uDE03";
    public const string GrinningFaceWithSmilingEyes = "\uD83D\uDE04";
    public const string GrinningFaceWithSweat = "\uD83D\uDE05";
    public const string GrinningSquintingFace = "\uD83D\uDE06";
    public const string GrowingHeart = "\uD83D\uDC97";
    public const string Guard = "\uD83D\uDC82";
    public const string GuideDog = "\uD83E\uDDAE";
    public const string Guitar = "\uD83C\uDFB8";
    public const string HairPick = "\uD83E\uDEAE";
    public const string HairyCreature = "\uD83E\uDEC8\uFE0F";
    public const string Hamburger = "\uD83C\uDF54";
    public const string Hammer = "\uD83D\uDD28";
    public const string HammerAndPick = "\u2692\uFE0F";
    public const string HammerAndWrench = "\uD83D\uDEE0\uFE0F";
    public const string Hamsa = "\uD83E\uDEAC";
    public const string Hamster = "\uD83D\uDC39";
    public const string HandWithFingersSplayed = "\uD83D\uDD90\uFE0F";
    public const string HandWithIndexFingerAndThumbCrossed = "\uD83E\uDEF0";
    public const string Handbag = "\uD83D\uDC5C";
    public const string Handshake = "\uD83E\uDD1D";
    public const string Harp = "\uD83E\uDE89";
    public const string HatchingChick = "\uD83D\uDC23";
    public const string Headphone = "\uD83C\uDFA7";
    public const string Headstone = "\uD83E\uDEA6";
    public const string HearNoEvilMonkey = "\uD83D\uDE49";
    public const string HeartDecoration = "\uD83D\uDC9F";
    public const string HeartExclamation = "\u2763";
    public const string HeartHands = "\uD83E\uDEF6";
    public const string HeartSuit = "\u2665\uFE0F";
    public const string HeartWithArrow = "\uD83D\uDC98";
    public const string HeartWithRibbon = "\uD83D\uDC9D";
    public const string HeavyDollarSign = "\uD83D\uDCB2";
    public const string HeavyEqualsSign = "\uD83D\uDFF0";
    public const string Hedgehog = "\uD83E\uDD94";
    public const string Helicopter = "\uD83D\uDE81";
    public const string Herb = "\uD83C\uDF3F";
    public const string Hibiscus = "\uD83C\uDF3A";
    public const string HighHeeledShoe = "\uD83D\uDC60";
    public const string HighSpeedTrain = "\uD83D\uDE84";
    public const string HighVoltage = "\u26A1";
    public const string HikingBoot = "\uD83E\uDD7E";
    public const string HinduTemple = "\uD83D\uDED5";
    public const string Hippopotamus = "\uD83E\uDD9B";
    public const string Hole = "\uD83D\uDD73\uFE0F";
    public const string HollowRedCircle = "\u2B55";
    public const string HoneyPot = "\uD83C\uDF6F";
    public const string Honeybee = "\uD83D\uDC1D";
    public const string Hook = "\uD83E\uDE9D";
    public const string HorizontalTrafficLight = "\uD83D\uDEA5";
    public const string Horse = "\uD83D\uDC0E";
    public const string HorseFace = "\uD83D\uDC34";
    public const string HorseRacing = "\uD83C\uDFC7";
    public const string Hospital = "\uD83C\uDFE5";
    public const string HotBeverage = "\u2615";
    public const string HotDog = "\uD83C\uDF2D";
    public const string HotFace = "\uD83E\uDD75";
    public const string HotPepper = "\uD83C\uDF36\uFE0F";
    public const string HotSprings = "\u2668\uFE0F";
    public const string Hotel = "\uD83C\uDFE8";
    public const string HourglassDone = "\u231B";
    public const string HourglassNotDone = "\u23F3";
    public const string House = "\uD83C\uDFE0";
    public const string HouseWithGarden = "\uD83C\uDFE1";
    public const string Houses = "\uD83C\uDFD8\uFE0F";
    public const string HuggingFace = "\uD83E\uDD17";
    public const string HundredPoints = "\uD83D\uDCAF";
    public const string HushedFace = "\uD83D\uDE2F";
    public const string Hut = "\uD83D\uDED6";
    public const string Hyacinth = "\uD83E\uDEBB";
    public const string Ice = "\uD83E\uDDCA";
    public const string IceCream = "\uD83C\uDF68";
    public const string IceHockey = "\uD83C\uDFD2";
    public const string IceSkate = "\u26F8\uFE0F";
    public const string IdButton = "\uD83C\uDD94";
    public const string IdentificationCard = "\uD83E\uDEAA";
    public const string InboxTray = "\uD83D\uDCE5";
    public const string IncomingEnvelope = "\uD83D\uDCE8";
    public const string IndexPointingAtTheViewer = "\uD83E\uDEF5";
    public const string IndexPointingUp = "\u261D\uFE0F";
    public const string Infinity = "\u267E\uFE0F";
    public const string Information = "\u2139\uFE0F";
    public const string InputLatinLetters = "\uD83D\uDD24";
    public const string InputLatinLowercase = "\uD83D\uDD21";
    public const string InputLatinUppercase = "\uD83D\uDD20";
    public const string InputNumbers = "\uD83D\uDD22";
    public const string InputSymbols = "\uD83D\uDD23";
    public const string JackOLantern = "\uD83C\uDF83";
    public const string JapaneseAcceptableButton = "\uD83C\uDE51";
    public const string JapaneseApplicationButton = "\uD83C\uDE38";
    public const string JapaneseBargainButton = "\uD83C\uDE50";
    public const string JapaneseCastle = "\uD83C\uDFEF";
    public const string JapaneseCongratulationsButton = "\u3297";
    public const string JapaneseDiscountButton = "\uD83C\uDE39";
    public const string JapaneseDolls = "\uD83C\uDF8E";
    public const string JapaneseFreeOfChargeButton = "\uD83C\uDE1A";
    public const string JapaneseHereButton = "\uD83C\uDE01";
    public const string JapaneseMonthlyAmountButton = "\uD83C\uDE37\uFE0F";
    public const string JapaneseNoVacancyButton = "\uD83C\uDE35";
    public const string JapaneseNotFreeOfChargeButton = "\uD83C\uDE36";
    public const string JapaneseOpenForBusinessButton = "\uD83C\uDE3A";
    public const string JapanesePassingGradeButton = "\uD83C\uDE34";
    public const string JapanesePostOffice = "\uD83C\uDFE3";
    public const string JapaneseProhibitedButton = "\uD83C\uDE32";
    public const string JapaneseReservedButton = "\uD83C\uDE2F";
    public const string JapaneseSecretButton = "\u3299";
    public const string JapaneseServiceChargeButton = "\uD83C\uDE02\uFE0F";
    public const string JapaneseSymbolForBeginner = "\uD83D\uDD30";
    public const string JapaneseVacancyButton = "\uD83C\uDE33";
    public const string Jar = "\uD83E\uDED9";
    public const string Jeans = "\uD83D\uDC56";
    public const string Jellyfish = "\uD83E\uDEBC";
    public const string Joker = "\uD83C\uDCCF";
    public const string Joystick = "\uD83D\uDD79\uFE0F";
    public const string Kaaba = "\uD83D\uDD4B";
    public const string Kangaroo = "\uD83E\uDD98";
    public const string Key = "\uD83D\uDD11";
    public const string Keyboard = "\u2328\uFE0F";
    public const string Keycap10 = "\uD83D\uDD1F";
    public const string Khanda = "\uD83E\uDEAF";
    public const string KickScooter = "\uD83D\uDEF4";
    public const string Kimono = "\uD83D\uDC58";
    public const string Kiss = "\uD83D\uDC8F";
    public const string KissMark = "\uD83D\uDC8B";
    public const string KissingCat = "\uD83D\uDE3D";
    public const string KissingFace = "\uD83D\uDE17";
    public const string KissingFaceWithClosedEyes = "\uD83D\uDE1A";
    public const string KissingFaceWithSmilingEyes = "\uD83D\uDE19";
    public const string KitchenKnife = "\uD83D\uDD2A";
    public const string Kite = "\uD83E\uDE81";
    public const string KiwiFruit = "\uD83E\uDD5D";
    public const string KnockedOutFace = "\uD83D\uDE35";
    public const string Knot = "\uD83E\uDEA2";
    public const string Koala = "\uD83D\uDC28";
    public const string LabCoat = "\uD83E\uDD7C";
    public const string Label = "\uD83C\uDFF7\uFE0F";
    public const string Lacrosse = "\uD83E\uDD4D";
    public const string Ladder = "\uD83E\uDE9C";
    public const string LadyBeetle = "\uD83D\uDC1E";
    public const string Landslide = "\uD83D\uDED8\uFE0F";
    public const string Laptop = "\uD83D\uDCBB";
    public const string LargeBlueDiamond = "\uD83D\uDD37";
    public const string LargeOrangeDiamond = "\uD83D\uDD36";
    public const string LastQuarterMoon = "\uD83C\uDF17";
    public const string LastQuarterMoonFace = "\uD83C\uDF1C";
    public const string LastTrackButton = "\u23EE\uFE0F";
    public const string LatinCross = "\u271D";
    public const string LeafFlutteringInWind = "\uD83C\uDF43";
    public const string LeaflessTree = "\uD83E\uDEBE";
    public const string LeafyGreen = "\uD83E\uDD6C";
    public const string Ledger = "\uD83D\uDCD2";
    public const string LeftArrow = "\u2B05";
    public const string LeftArrowCurvingRight = "\u21AA\uFE0F";
    public const string LeftFacingFist = "\uD83E\uDD1B";
    public const string LeftLuggage = "\uD83D\uDEC5";
    public const string LeftRightArrow = "\u2194\uFE0F";
    public const string LeftSpeechBubble = "\uD83D\uDDE8\uFE0F";
    public const string LeftwardsHand = "\uD83E\uDEF2";
    public const string LeftwardsPushingHand = "\uD83E\uDEF7";
    public const string Leg = "\uD83E\uDDB5";
    public const string Lemon = "\uD83C\uDF4B";
    public const string Leo = "\u264C";
    public const string Leopard = "\uD83D\uDC06";
    public const string LevelSlider = "\uD83C\uDF9A\uFE0F";
    public const string Libra = "\u264E";
    public const string LightBlueHeart = "\uD83E\uDE75";
    public const string LightBulb = "\uD83D\uDCA1";
    public const string LightRail = "\uD83D\uDE88";
    public const string LightSkinTone = "\uD83C\uDFFB";
    public const string Link = "\uD83D\uDD17";
    public const string LinkedPaperclips = "\uD83D\uDD87\uFE0F";
    public const string Lion = "\uD83E\uDD81";
    public const string Lipstick = "\uD83D\uDC84";
    public const string LitterInBinSign = "\uD83D\uDEAE";
    public const string Lizard = "\uD83E\uDD8E";
    public const string Llama = "\uD83E\uDD99";
    public const string Lobster = "\uD83E\uDD9E";
    public const string Locked = "\uD83D\uDD12";
    public const string LockedWithKey = "\uD83D\uDD10";
    public const string LockedWithPen = "\uD83D\uDD0F";
    public const string Locomotive = "\uD83D\uDE82";
    public const string Lollipop = "\uD83C\uDF6D";
    public const string LongDrum = "\uD83E\uDE98";
    public const string LotionBottle = "\uD83E\uDDF4";
    public const string Lotus = "\uD83E\uDEB7";
    public const string LoudlyCryingFace = "\uD83D\uDE2D";
    public const string Loudspeaker = "\uD83D\uDCE2";
    public const string LoveHotel = "\uD83C\uDFE9";
    public const string LoveLetter = "\uD83D\uDC8C";
    public const string LoveYouGesture = "\uD83E\uDD1F";
    public const string LowBattery = "\uD83E\uDEAB";
    public const string Luggage = "\uD83E\uDDF3";
    public const string Lungs = "\uD83E\uDEC1";
    public const string LyingFace = "\uD83E\uDD25";
    public const string Mage = "\uD83E\uDDD9";
    public const string MagicWand = "\uD83E\uDE84";
    public const string Magnet = "\uD83E\uDDF2";
    public const string MagnifyingGlassTiltedLeft = "\uD83D\uDD0D";
    public const string MagnifyingGlassTiltedRight = "\uD83D\uDD0E";
    public const string MahjongRedDragon = "\uD83C\uDC04";
    public const string MaleSign = "\u2642\uFE0F";
    public const string Mammoth = "\uD83E\uDDA3";
    public const string Man = "\uD83D\uDC68";
    public const string ManDancing = "\uD83D\uDD7A";
    public const string Mango = "\uD83E\uDD6D";
    public const string MansShoe = "\uD83D\uDC5E";
    public const string MantelpieceClock = "\uD83D\uDD70\uFE0F";
    public const string ManualWheelchair = "\uD83E\uDDBD";
    public const string MapOfJapan = "\uD83D\uDDFE";
    public const string MapleLeaf = "\uD83C\uDF41";
    public const string Maracas = "\uD83E\uDE87";
    public const string MartialArtsUniform = "\uD83E\uDD4B";
    public const string Mate = "\uD83E\uDDC9";
    public const string MeatOnBone = "\uD83C\uDF56";
    public const string MechanicalArm = "\uD83E\uDDBE";
    public const string MechanicalLeg = "\uD83E\uDDBF";
    public const string MedicalSymbol = "\u2695\uFE0F";
    public const string MediumDarkSkinTone = "\uD83C\uDFFE";
    public const string MediumLightSkinTone = "\uD83C\uDFFC";
    public const string MediumSkinTone = "\uD83C\uDFFD";
    public const string Megaphone = "\uD83D\uDCE3";
    public const string Melon = "\uD83C\uDF48";
    public const string MeltingFace = "\uD83E\uDEE0";
    public const string Memo = "\uD83D\uDCDD";
    public const string MenHoldingHands = "\uD83D\uDC6C";
    public const string Menorah = "\uD83D\uDD4E";
    public const string MensRoom = "\uD83D\uDEB9";
    public const string Merperson = "\uD83E\uDDDC";
    public const string Metro = "\uD83D\uDE87";
    public const string Microbe = "\uD83E\uDDA0";
    public const string Microphone = "\uD83C\uDFA4";
    public const string Microscope = "\uD83D\uDD2C";
    public const string MiddleFinger = "\uD83D\uDD95";
    public const string MilitaryHelmet = "\uD83E\uDE96";
    public const string MilitaryMedal = "\uD83C\uDF96\uFE0F";
    public const string MilkyWay = "\uD83C\uDF0C";
    public const string Minibus = "\uD83D\uDE90";
    public const string Minus = "\u2796";
    public const string Mirror = "\uD83E\uDE9E";
    public const string MirrorBall = "\uD83E\uDEA9";
    public const string Moai = "\uD83D\uDDFF";
    public const string MobilePhone = "\uD83D\uDCF1";
    public const string MobilePhoneOff = "\uD83D\uDCF4";
    public const string MobilePhoneWithArrow = "\uD83D\uDCF2";
    public const string MoneyBag = "\uD83D\uDCB0";
    public const string MoneyMouthFace = "\uD83E\uDD11";
    public const string MoneyWithWings = "\uD83D\uDCB8";
    public const string Monkey = "\uD83D\uDC12";
    public const string MonkeyFace = "\uD83D\uDC35";
    public const string Monorail = "\uD83D\uDE9D";
    public const string MoonCake = "\uD83E\uDD6E";
    public const string MoonViewingCeremony = "\uD83C\uDF91";
    public const string Moose = "\uD83E\uDECE";
    public const string Mosque = "\uD83D\uDD4C";
    public const string Mosquito = "\uD83E\uDD9F";
    public const string MotorBoat = "\uD83D\uDEE5\uFE0F";
    public const string MotorScooter = "\uD83D\uDEF5";
    public const string Motorcycle = "\uD83C\uDFCD\uFE0F";
    public const string MotorizedWheelchair = "\uD83E\uDDBC";
    public const string Motorway = "\uD83D\uDEE3\uFE0F";
    public const string MountFuji = "\uD83D\uDDFB";
    public const string Mountain = "\u26F0\uFE0F";
    public const string MountainCableway = "\uD83D\uDEA0";
    public const string MountainRailway = "\uD83D\uDE9E";
    public const string Mouse = "\uD83D\uDC01";
    public const string MouseFace = "\uD83D\uDC2D";
    public const string MouseTrap = "\uD83E\uDEA4";
    public const string Mouth = "\uD83D\uDC44";
    public const string MovieCamera = "\uD83C\uDFA5";
    public const string MrsClaus = "\uD83E\uDD36";
    public const string Multiply = "\u2716";
    public const string Mushroom = "\uD83C\uDF44";
    public const string MusicalKeyboard = "\uD83C\uDFB9";
    public const string MusicalNote = "\uD83C\uDFB5";
    public const string MusicalNotes = "\uD83C\uDFB6";
    public const string MusicalScore = "\uD83C\uDFBC";
    public const string MutedSpeaker = "\uD83D\uDD07";
    public const string NailPolish = "\uD83D\uDC85";
    public const string NameBadge = "\uD83D\uDCDB";
    public const string NationalPark = "\uD83C\uDFDE\uFE0F";
    public const string NauseatedFace = "\uD83E\uDD22";
    public const string NazarAmulet = "\uD83E\uDDFF";
    public const string Necktie = "\uD83D\uDC54";
    public const string NerdFace = "\uD83E\uDD13";
    public const string NestWithEggs = "\uD83E\uDEBA";
    public const string NestingDolls = "\uD83E\uDE86";
    public const string NeutralFace = "\uD83D\uDE10";
    public const string NewButton = "\uD83C\uDD95";
    public const string NewMoon = "\uD83C\uDF11";
    public const string NewMoonFace = "\uD83C\uDF1A";
    public const string Newspaper = "\uD83D\uDCF0";
    public const string NextTrackButton = "\u23ED\uFE0F";
    public const string NgButton = "\uD83C\uDD96";
    public const string NightWithStars = "\uD83C\uDF03";
    public const string NineOClock = "\uD83D\uDD58";
    public const string NineThirty = "\uD83D\uDD64";
    public const string Ninja = "\uD83E\uDD77";
    public const string NoBicycles = "\uD83D\uDEB3";
    public const string NoEntry = "\u26D4";
    public const string NoLittering = "\uD83D\uDEAF";
    public const string NoMobilePhones = "\uD83D\uDCF5";
    public const string NoOneUnderEighteen = "\uD83D\uDD1E";
    public const string NoPedestrians = "\uD83D\uDEB7";
    public const string NoSmoking = "\uD83D\uDEAD";
    public const string NonPotableWater = "\uD83D\uDEB1";
    public const string Nose = "\uD83D\uDC43";
    public const string Notebook = "\uD83D\uDCD3";
    public const string NotebookWithDecorativeCover = "\uD83D\uDCD4";
    public const string NutAndBolt = "\uD83D\uDD29";
    public const string OButtonBloodType = "\uD83C\uDD7E\uFE0F";
    public const string Octopus = "\uD83D\uDC19";
    public const string Oden = "\uD83C\uDF62";
    public const string OfficeBuilding = "\uD83C\uDFE2";
    public const string Ogre = "\uD83D\uDC79";
    public const string OilDrum = "\uD83D\uDEE2\uFE0F";
    public const string OkButton = "\uD83C\uDD97";
    public const string OkHand = "\uD83D\uDC4C";
    public const string OldKey = "\uD83D\uDDDD\uFE0F";
    public const string OldMan = "\uD83D\uDC74";
    public const string OldWoman = "\uD83D\uDC75";
    public const string OlderPerson = "\uD83E\uDDD3";
    public const string Olive = "\uD83E\uDED2";
    public const string Om = "\uD83D\uDD49\uFE0F";
    public const string OnArrow = "\uD83D\uDD1B";
    public const string OncomingAutomobile = "\uD83D\uDE98";
    public const string OncomingBus = "\uD83D\uDE8D";
    public const string OncomingFist = "\uD83D\uDC4A";
    public const string OncomingPoliceCar = "\uD83D\uDE94";
    public const string OncomingTaxi = "\uD83D\uDE96";
    public const string OneOClock = "\uD83D\uDD50";
    public const string OnePieceSwimsuit = "\uD83E\uDE71";
    public const string OneThirty = "\uD83D\uDD5C";
    public const string Onion = "\uD83E\uDDC5";
    public const string OpenBook = "\uD83D\uDCD6";
    public const string OpenFileFolder = "\uD83D\uDCC2";
    public const string OpenHands = "\uD83D\uDC50";
    public const string OpenMailboxWithLoweredFlag = "\uD83D\uDCED";
    public const string OpenMailboxWithRaisedFlag = "\uD83D\uDCEC";
    public const string Ophiuchus = "\u26CE";
    public const string OpticalDisk = "\uD83D\uDCBF";
    public const string OrangeBook = "\uD83D\uDCD9";
    public const string OrangeCircle = "\uD83D\uDFE0";
    public const string OrangeHeart = "\uD83E\uDDE1";
    public const string OrangeSquare = "\uD83D\uDFE7";
    public const string Orangutan = "\uD83E\uDDA7";
    public const string Orca = "\uD83E\uDECD\uFE0F";
    public const string OrthodoxCross = "\u2626\uFE0F";
    public const string Otter = "\uD83E\uDDA6";
    public const string OutboxTray = "\uD83D\uDCE4";
    public const string Owl = "\uD83E\uDD89";
    public const string Ox = "\uD83D\uDC02";
    public const string Oyster = "\uD83E\uDDAA";
    public const string PButton = "\uD83C\uDD7F\uFE0F";
    public const string Package = "\uD83D\uDCE6";
    public const string PageFacingUp = "\uD83D\uDCC4";
    public const string PageWithCurl = "\uD83D\uDCC3";
    public const string Pager = "\uD83D\uDCDF";
    public const string Paintbrush = "\uD83D\uDD8C\uFE0F";
    public const string PalmDownHand = "\uD83E\uDEF3";
    public const string PalmTree = "\uD83C\uDF34";
    public const string PalmUpHand = "\uD83E\uDEF4";
    public const string PalmsUpTogether = "\uD83E\uDD32";
    public const string Pancakes = "\uD83E\uDD5E";
    public const string Panda = "\uD83D\uDC3C";
    public const string Paperclip = "\uD83D\uDCCE";
    public const string Parachute = "\uD83E\uDE82";
    public const string Parrot = "\uD83E\uDD9C";
    public const string PartAlternationMark = "\u303D";
    public const string PartyPopper = "\uD83C\uDF89";
    public const string PartyingFace = "\uD83E\uDD73";
    public const string PassengerShip = "\uD83D\uDEF3\uFE0F";
    public const string PassportControl = "\uD83D\uDEC2";
    public const string PauseButton = "\u23F8\uFE0F";
    public const string PawPrints = "\uD83D\uDC3E";
    public const string PeaPod = "\uD83E\uDEDB";
    public const string PeaceSymbol = "\u262E\uFE0F";
    public const string Peach = "\uD83C\uDF51";
    public const string Peacock = "\uD83E\uDD9A";
    public const string Peanuts = "\uD83E\uDD5C";
    public const string Pear = "\uD83C\uDF50";
    public const string Pen = "\uD83D\uDD8A\uFE0F";
    public const string Pencil = "\u270F";
    public const string Penguin = "\uD83D\uDC27";
    public const string PensiveFace = "\uD83D\uDE14";
    public const string PeopleHugging = "\uD83E\uDEC2";
    public const string PeopleWithBunnyEars = "\uD83D\uDC6F";
    public const string PeopleWrestling = "\uD83E\uDD3C";
    public const string PerformingArts = "\uD83C\uDFAD";
    public const string PerseveringFace = "\uD83D\uDE23";
    public const string Person = "\uD83E\uDDD1";
    public const string PersonBeard = "\uD83E\uDDD4";
    public const string PersonBiking = "\uD83D\uDEB4";
    public const string PersonBlondHair = "\uD83D\uDC71";
    public const string PersonBouncingBall = "\u26F9\uFE0F";
    public const string PersonBowing = "\uD83D\uDE47";
    public const string PersonCartwheeling = "\uD83E\uDD38";
    public const string PersonClimbing = "\uD83E\uDDD7";
    public const string PersonFacepalming = "\uD83E\uDD26";
    public const string PersonFencing = "\uD83E\uDD3A";
    public const string PersonFrowning = "\uD83D\uDE4D";
    public const string PersonGesturingNo = "\uD83D\uDE45";
    public const string PersonGesturingOk = "\uD83D\uDE46";
    public const string PersonGettingHaircut = "\uD83D\uDC87";
    public const string PersonGettingMassage = "\uD83D\uDC86";
    public const string PersonGolfing = "\uD83C\uDFCC\uFE0F";
    public const string PersonInBed = "\uD83D\uDECC";
    public const string PersonInLotusPosition = "\uD83E\uDDD8";
    public const string PersonInSteamyRoom = "\uD83E\uDDD6";
    public const string PersonInSuitLevitating = "\uD83D\uDD74\uFE0F";
    public const string PersonInTuxedo = "\uD83E\uDD35";
    public const string PersonJuggling = "\uD83E\uDD39";
    public const string PersonKneeling = "\uD83E\uDDCE";
    public const string PersonLiftingWeights = "\uD83C\uDFCB\uFE0F";
    public const string PersonMountainBiking = "\uD83D\uDEB5";
    public const string PersonPlayingHandball = "\uD83E\uDD3E";
    public const string PersonPlayingWaterPolo = "\uD83E\uDD3D";
    public const string PersonPouting = "\uD83D\uDE4E";
    public const string PersonRaisingHand = "\uD83D\uDE4B";
    public const string PersonRowingBoat = "\uD83D\uDEA3";
    public const string PersonRunning = "\uD83C\uDFC3";
    public const string PersonShrugging = "\uD83E\uDD37";
    public const string PersonStanding = "\uD83E\uDDCD";
    public const string PersonSurfing = "\uD83C\uDFC4";
    public const string PersonSwimming = "\uD83C\uDFCA";
    public const string PersonTakingBath = "\uD83D\uDEC0";
    public const string PersonTippingHand = "\uD83D\uDC81";
    public const string PersonWalking = "\uD83D\uDEB6";
    public const string PersonWearingTurban = "\uD83D\uDC73";
    public const string PersonWithCrown = "\uD83E\uDEC5";
    public const string PersonWithSkullcap = "\uD83D\uDC72";
    public const string PersonWithVeil = "\uD83D\uDC70";
    public const string PetriDish = "\uD83E\uDDEB";
    public const string Pick = "\u26CF\uFE0F";
    public const string PickupTruck = "\uD83D\uDEFB";
    public const string Pie = "\uD83E\uDD67";
    public const string Pig = "\uD83D\uDC16";
    public const string PigFace = "\uD83D\uDC37";
    public const string PigNose = "\uD83D\uDC3D";
    public const string PileOfPoo = "\uD83D\uDCA9";
    public const string Pill = "\uD83D\uDC8A";
    public const string PinchedFingers = "\uD83E\uDD0C";
    public const string PinchingHand = "\uD83E\uDD0F";
    public const string PineDecoration = "\uD83C\uDF8D";
    public const string Pineapple = "\uD83C\uDF4D";
    public const string PingPong = "\uD83C\uDFD3";
    public const string PinkHeart = "\uD83E\uDE77";
    public const string Pisces = "\u2653";
    public const string Pizza = "\uD83C\uDF55";
    public const string Piñata = "\uD83E\uDE85";
    public const string Placard = "\uD83E\uDEA7";
    public const string PlaceOfWorship = "\uD83D\uDED0";
    public const string PlayButton = "\u25B6\uFE0F";
    public const string PlayOrPauseButton = "\u23EF\uFE0F";
    public const string PlaygroundSlide = "\uD83D\uDEDD";
    public const string PleadingFace = "\uD83E\uDD7A";
    public const string Plunger = "\uD83E\uDEA0";
    public const string Plus = "\u2795";
    public const string PoliceCar = "\uD83D\uDE93";
    public const string PoliceCarLight = "\uD83D\uDEA8";
    public const string PoliceOfficer = "\uD83D\uDC6E";
    public const string Poodle = "\uD83D\uDC29";
    public const string Pool8Ball = "\uD83C\uDFB1";
    public const string Popcorn = "\uD83C\uDF7F";
    public const string PostOffice = "\uD83C\uDFE4";
    public const string PostalHorn = "\uD83D\uDCEF";
    public const string Postbox = "\uD83D\uDCEE";
    public const string PotOfFood = "\uD83C\uDF72";
    public const string PotableWater = "\uD83D\uDEB0";
    public const string Potato = "\uD83E\uDD54";
    public const string PottedPlant = "\uD83E\uDEB4";
    public const string PoultryLeg = "\uD83C\uDF57";
    public const string PoundBanknote = "\uD83D\uDCB7";
    public const string PouringLiquid = "\uD83E\uDED7";
    public const string PoutingCat = "\uD83D\uDE3E";
    public const string PoutingFace = "\uD83D\uDE21";
    public const string PrayerBeads = "\uD83D\uDCFF";
    public const string PregnantMan = "\uD83E\uDEC3";
    public const string PregnantPerson = "\uD83E\uDEC4";
    public const string PregnantWoman = "\uD83E\uDD30";
    public const string Pretzel = "\uD83E\uDD68";
    public const string Prince = "\uD83E\uDD34";
    public const string Princess = "\uD83D\uDC78";
    public const string Printer = "\uD83D\uDDA8\uFE0F";
    public const string Prohibited = "\uD83D\uDEAB";
    public const string PurpleCircle = "\uD83D\uDFE3";
    public const string PurpleHeart = "\uD83D\uDC9C";
    public const string PurpleSquare = "\uD83D\uDFEA";
    public const string Purse = "\uD83D\uDC5B";
    public const string Pushpin = "\uD83D\uDCCC";
    public const string PuzzlePiece = "\uD83E\uDDE9";
    public const string Rabbit = "\uD83D\uDC07";
    public const string RabbitFace = "\uD83D\uDC30";
    public const string Raccoon = "\uD83E\uDD9D";
    public const string RacingCar = "\uD83C\uDFCE\uFE0F";
    public const string Radio = "\uD83D\uDCFB";
    public const string RadioButton = "\uD83D\uDD18";
    public const string Radioactive = "\u2622\uFE0F";
    public const string RailwayCar = "\uD83D\uDE83";
    public const string RailwayTrack = "\uD83D\uDEE4\uFE0F";
    public const string Rainbow = "\uD83C\uDF08";
    public const string RaisedBackOfHand = "\uD83E\uDD1A";
    public const string RaisedFist = "\u270A";
    public const string RaisedHand = "\u270B";
    public const string RaisingHands = "\uD83D\uDE4C";
    public const string Ram = "\uD83D\uDC0F";
    public const string Rat = "\uD83D\uDC00";
    public const string Razor = "\uD83E\uDE92";
    public const string Receipt = "\uD83E\uDDFE";
    public const string RecordButton = "\u23FA\uFE0F";
    public const string RecyclingSymbol = "\u267B\uFE0F";
    public const string RedApple = "\uD83C\uDF4E";
    public const string RedCircle = "\uD83D\uDD34";
    public const string RedEnvelope = "\uD83E\uDDE7";
    public const string RedExclamationMark = "\u2757";
    public const string RedHair = "\uD83E\uDDB0";
    public const string RedHeart = "\u2764";
    public const string RedPaperLantern = "\uD83C\uDFEE";
    public const string RedQuestionMark = "\u2753";
    public const string RedSquare = "\uD83D\uDFE5";
    public const string RedTrianglePointedDown = "\uD83D\uDD3B";
    public const string RedTrianglePointedUp = "\uD83D\uDD3A";
    public const string RegionalIndicatorA = "\uD83C\uDDE6";
    public const string RegionalIndicatorB = "\uD83C\uDDE7";
    public const string RegionalIndicatorC = "\uD83C\uDDE8";
    public const string RegionalIndicatorD = "\uD83C\uDDE9";
    public const string RegionalIndicatorE = "\uD83C\uDDEA";
    public const string RegionalIndicatorF = "\uD83C\uDDEB";
    public const string RegionalIndicatorG = "\uD83C\uDDEC";
    public const string RegionalIndicatorH = "\uD83C\uDDED";
    public const string RegionalIndicatorI = "\uD83C\uDDEE";
    public const string RegionalIndicatorJ = "\uD83C\uDDEF";
    public const string RegionalIndicatorK = "\uD83C\uDDF0";
    public const string RegionalIndicatorL = "\uD83C\uDDF1";
    public const string RegionalIndicatorM = "\uD83C\uDDF2";
    public const string RegionalIndicatorN = "\uD83C\uDDF3";
    public const string RegionalIndicatorO = "\uD83C\uDDF4";
    public const string RegionalIndicatorP = "\uD83C\uDDF5";
    public const string RegionalIndicatorQ = "\uD83C\uDDF6";
    public const string RegionalIndicatorR = "\uD83C\uDDF7";
    public const string RegionalIndicatorS = "\uD83C\uDDF8";
    public const string RegionalIndicatorT = "\uD83C\uDDF9";
    public const string RegionalIndicatorU = "\uD83C\uDDFA";
    public const string RegionalIndicatorV = "\uD83C\uDDFB";
    public const string RegionalIndicatorW = "\uD83C\uDDFC";
    public const string RegionalIndicatorX = "\uD83C\uDDFD";
    public const string RegionalIndicatorY = "\uD83C\uDDFE";
    public const string RegionalIndicatorZ = "\uD83C\uDDFF";
    public const string Registered = "\u00AE\uFE0F";
    public const string RelievedFace = "\uD83D\uDE0C";
    public const string ReminderRibbon = "\uD83C\uDF97\uFE0F";
    public const string RepeatButton = "\uD83D\uDD01";
    public const string RepeatSingleButton = "\uD83D\uDD02";
    public const string RescueWorkersHelmet = "\u26D1\uFE0F";
    public const string Restroom = "\uD83D\uDEBB";
    public const string ReverseButton = "\u25C0\uFE0F";
    public const string RevolvingHearts = "\uD83D\uDC9E";
    public const string Rhinoceros = "\uD83E\uDD8F";
    public const string Ribbon = "\uD83C\uDF80";
    public const string RiceBall = "\uD83C\uDF59";
    public const string RiceCracker = "\uD83C\uDF58";
    public const string RightAngerBubble = "\uD83D\uDDEF\uFE0F";
    public const string RightArrow = "\u27A1";
    public const string RightArrowCurvingDown = "\u2935";
    public const string RightArrowCurvingLeft = "\u21A9\uFE0F";
    public const string RightArrowCurvingUp = "\u2934";
    public const string RightFacingFist = "\uD83E\uDD1C";
    public const string RightwardsHand = "\uD83E\uDEF1";
    public const string RightwardsPushingHand = "\uD83E\uDEF8";
    public const string Ring = "\uD83D\uDC8D";
    public const string RingBuoy = "\uD83D\uDEDF";
    public const string RingedPlanet = "\uD83E\uDE90";
    public const string RoastedSweetPotato = "\uD83C\uDF60";
    public const string Robot = "\uD83E\uDD16";
    public const string Rock = "\uD83E\uDEA8";
    public const string Rocket = "\uD83D\uDE80";
    public const string RollOfPaper = "\uD83E\uDDFB";
    public const string RolledUpNewspaper = "\uD83D\uDDDE\uFE0F";
    public const string RollerCoaster = "\uD83C\uDFA2";
    public const string RollerSkate = "\uD83D\uDEFC";
    public const string RollingOnTheFloorLaughing = "\uD83E\uDD23";
    public const string Rooster = "\uD83D\uDC13";
    public const string RootVegetable = "\uD83E\uDEDC";
    public const string Rose = "\uD83C\uDF39";
    public const string Rosette = "\uD83C\uDFF5\uFE0F";
    public const string RoundPushpin = "\uD83D\uDCCD";
    public const string RugbyFootball = "\uD83C\uDFC9";
    public const string RunningShirt = "\uD83C\uDFBD";
    public const string RunningShoe = "\uD83D\uDC5F";
    public const string SadButRelievedFace = "\uD83D\uDE25";
    public const string SafetyPin = "\uD83E\uDDF7";
    public const string SafetyVest = "\uD83E\uDDBA";
    public const string Sagittarius = "\u2650";
    public const string Sailboat = "\u26F5";
    public const string Sake = "\uD83C\uDF76";
    public const string Salt = "\uD83E\uDDC2";
    public const string SalutingFace = "\uD83E\uDEE1";
    public const string Sandwich = "\uD83E\uDD6A";
    public const string SantaClaus = "\uD83C\uDF85";
    public const string Sari = "\uD83E\uDD7B";
    public const string Satellite = "\uD83D\uDEF0\uFE0F";
    public const string SatelliteAntenna = "\uD83D\uDCE1";
    public const string Sauropod = "\uD83E\uDD95";
    public const string Saxophone = "\uD83C\uDFB7";
    public const string Scarf = "\uD83E\uDDE3";
    public const string School = "\uD83C\uDFEB";
    public const string Scissors = "\u2702";
    public const string Scorpio = "\u264F";
    public const string Scorpion = "\uD83E\uDD82";
    public const string Screwdriver = "\uD83E\uDE9B";
    public const string Scroll = "\uD83D\uDCDC";
    public const string Seal = "\uD83E\uDDAD";
    public const string Seat = "\uD83D\uDCBA";
    public const string SecondPlaceMedal = "\uD83E\uDD48";
    public const string SeeNoEvilMonkey = "\uD83D\uDE48";
    public const string Seedling = "\uD83C\uDF31";
    public const string Selfie = "\uD83E\uDD33";
    public const string SevenOClock = "\uD83D\uDD56";
    public const string SevenThirty = "\uD83D\uDD62";
    public const string SewingNeedle = "\uD83E\uDEA1";
    public const string ShakingFace = "\uD83E\uDEE8";
    public const string ShallowPanOfFood = "\uD83E\uDD58";
    public const string Shamrock = "\u2618\uFE0F";
    public const string Shark = "\uD83E\uDD88";
    public const string ShavedIce = "\uD83C\uDF67";
    public const string SheafOfRice = "\uD83C\uDF3E";
    public const string Shield = "\uD83D\uDEE1\uFE0F";
    public const string ShintoShrine = "\u26E9\uFE0F";
    public const string Ship = "\uD83D\uDEA2";
    public const string ShootingStar = "\uD83C\uDF20";
    public const string ShoppingBags = "\uD83D\uDECD\uFE0F";
    public const string ShoppingCart = "\uD83D\uDED2";
    public const string Shortcake = "\uD83C\uDF70";
    public const string Shorts = "\uD83E\uDE73";
    public const string Shovel = "\uD83E\uDE8F";
    public const string Shower = "\uD83D\uDEBF";
    public const string Shrimp = "\uD83E\uDD90";
    public const string ShuffleTracksButton = "\uD83D\uDD00";
    public const string ShushingFace = "\uD83E\uDD2B";
    public const string SignOfTheHorns = "\uD83E\uDD18";
    public const string SixOClock = "\uD83D\uDD55";
    public const string SixThirty = "\uD83D\uDD61";
    public const string Skateboard = "\uD83D\uDEF9";
    public const string Skier = "\u26F7\uFE0F";
    public const string Skis = "\uD83C\uDFBF";
    public const string Skull = "\uD83D\uDC80";
    public const string SkullAndCrossbones = "\u2620\uFE0F";
    public const string Skunk = "\uD83E\uDDA8";
    public const string Sled = "\uD83D\uDEF7";
    public const string SleepingFace = "\uD83D\uDE34";
    public const string SleepyFace = "\uD83D\uDE2A";
    public const string SlightlyFrowningFace = "\uD83D\uDE41";
    public const string SlightlySmilingFace = "\uD83D\uDE42";
    public const string SlotMachine = "\uD83C\uDFB0";
    public const string Sloth = "\uD83E\uDDA5";
    public const string SmallAirplane = "\uD83D\uDEE9\uFE0F";
    public const string SmallBlueDiamond = "\uD83D\uDD39";
    public const string SmallOrangeDiamond = "\uD83D\uDD38";
    public const string SmilingCatWithHeartEyes = "\uD83D\uDE3B";
    public const string SmilingFace = "\u263A\uFE0F";
    public const string SmilingFaceWithHalo = "\uD83D\uDE07";
    public const string SmilingFaceWithHeartEyes = "\uD83D\uDE0D";
    public const string SmilingFaceWithHearts = "\uD83E\uDD70";
    public const string SmilingFaceWithHorns = "\uD83D\uDE08";
    public const string SmilingFaceWithOpenHands = "\uD83E\uDD17";
    public const string SmilingFaceWithSmilingEyes = "\uD83D\uDE0A";
    public const string SmilingFaceWithSunglasses = "\uD83D\uDE0E";
    public const string SmilingFaceWithTear = "\uD83E\uDD72";
    public const string SmirkingFace = "\uD83D\uDE0F";
    public const string Snail = "\uD83D\uDC0C";
    public const string Snake = "\uD83D\uDC0D";
    public const string SneezingFace = "\uD83E\uDD27";
    public const string SnowCappedMountain = "\uD83C\uDFD4\uFE0F";
    public const string Snowboarder = "\uD83C\uDFC2";
    public const string Snowflake = "\u2744";
    public const string Snowman = "\u2603\uFE0F";
    public const string SnowmanWithoutSnow = "\u26C4";
    public const string Soap = "\uD83E\uDDFC";
    public const string SoccerBall = "\u26BD";
    public const string Socks = "\uD83E\uDDE6";
    public const string SoftIceCream = "\uD83C\uDF66";
    public const string Softball = "\uD83E\uDD4E";
    public const string SoonArrow = "\uD83D\uDD1C";
    public const string SosButton = "\uD83C\uDD98";
    public const string SpadeSuit = "\u2660\uFE0F";
    public const string Spaghetti = "\uD83C\uDF5D";
    public const string Sparkle = "\u2747";
    public const string Sparkler = "\uD83C\uDF87";
    public const string Sparkles = "\u2728";
    public const string SparklingHeart = "\uD83D\uDC96";
    public const string SpeakNoEvilMonkey = "\uD83D\uDE4A";
    public const string SpeakerHighVolume = "\uD83D\uDD0A";
    public const string SpeakerLowVolume = "\uD83D\uDD08";
    public const string SpeakerMediumVolume = "\uD83D\uDD09";
    public const string SpeakingHead = "\uD83D\uDDE3\uFE0F";
    public const string SpeechBalloon = "\uD83D\uDCAC";
    public const string Speedboat = "\uD83D\uDEA4";
    public const string Spider = "\uD83D\uDD77\uFE0F";
    public const string SpiderWeb = "\uD83D\uDD78\uFE0F";
    public const string SpiralCalendar = "\uD83D\uDDD3\uFE0F";
    public const string SpiralNotepad = "\uD83D\uDDD2\uFE0F";
    public const string SpiralShell = "\uD83D\uDC1A";
    public const string Splatter = "\uD83E\uDEDF";
    public const string Sponge = "\uD83E\uDDFD";
    public const string Spoon = "\uD83E\uDD44";
    public const string SportUtilityVehicle = "\uD83D\uDE99";
    public const string SportsMedal = "\uD83C\uDFC5";
    public const string SpoutingWhale = "\uD83D\uDC33";
    public const string Squid = "\uD83E\uDD91";
    public const string SquintingFaceWithTongue = "\uD83D\uDE1D";
    public const string Stadium = "\uD83C\uDFDF\uFE0F";
    public const string Star = "\u2B50";
    public const string StarAndCrescent = "\u262A\uFE0F";
    public const string StarOfDavid = "\u2721";
    public const string StarStruck = "\uD83E\uDD29";
    public const string Station = "\uD83D\uDE89";
    public const string StatueOfLiberty = "\uD83D\uDDFD";
    public const string SteamingBowl = "\uD83C\uDF5C";
    public const string Stethoscope = "\uD83E\uDE7A";
    public const string StopButton = "\u23F9\uFE0F";
    public const string StopSign = "\uD83D\uDED1";
    public const string Stopwatch = "\u23F1\uFE0F";
    public const string StraightRuler = "\uD83D\uDCCF";
    public const string Strawberry = "\uD83C\uDF53";
    public const string StudioMicrophone = "\uD83C\uDF99\uFE0F";
    public const string StuffedFlatbread = "\uD83E\uDD59";
    public const string Sun = "\u2600\uFE0F";
    public const string SunBehindCloud = "\u26C5";
    public const string SunBehindLargeCloud = "\uD83C\uDF25\uFE0F";
    public const string SunBehindRainCloud = "\uD83C\uDF26\uFE0F";
    public const string SunBehindSmallCloud = "\uD83C\uDF24\uFE0F";
    public const string SunWithFace = "\uD83C\uDF1E";
    public const string Sunflower = "\uD83C\uDF3B";
    public const string Sunglasses = "\uD83D\uDD76\uFE0F";
    public const string Sunrise = "\uD83C\uDF05";
    public const string SunriseOverMountains = "\uD83C\uDF04";
    public const string Sunset = "\uD83C\uDF07";
    public const string Superhero = "\uD83E\uDDB8";
    public const string Supervillain = "\uD83E\uDDB9";
    public const string Sushi = "\uD83C\uDF63";
    public const string SuspensionRailway = "\uD83D\uDE9F";
    public const string Swan = "\uD83E\uDDA2";
    public const string SweatDroplets = "\uD83D\uDCA6";
    public const string Synagogue = "\uD83D\uDD4D";
    public const string Syringe = "\uD83D\uDC89";
    public const string TRex = "\uD83E\uDD96";
    public const string TShirt = "\uD83D\uDC55";
    public const string Taco = "\uD83C\uDF2E";
    public const string TakeoutBox = "\uD83E\uDD61";
    public const string Tamale = "\uD83E\uDED4";
    public const string TanabataTree = "\uD83C\uDF8B";
    public const string Tangerine = "\uD83C\uDF4A";
    public const string Taurus = "\u2649";
    public const string Taxi = "\uD83D\uDE95";
    public const string TeacupWithoutHandle = "\uD83C\uDF75";
    public const string Teapot = "\uD83E\uDED6";
    public const string TearOffCalendar = "\uD83D\uDCC6";
    public const string TeddyBear = "\uD83E\uDDF8";
    public const string Telephone = "\u260E\uFE0F";
    public const string TelephoneReceiver = "\uD83D\uDCDE";
    public const string Telescope = "\uD83D\uDD2D";
    public const string Television = "\uD83D\uDCFA";
    public const string TenOClock = "\uD83D\uDD59";
    public const string TenThirty = "\uD83D\uDD65";
    public const string Tennis = "\uD83C\uDFBE";
    public const string Tent = "\u26FA";
    public const string TestTube = "\uD83E\uDDEA";
    public const string Thermometer = "\uD83C\uDF21\uFE0F";
    public const string ThinkingFace = "\uD83E\uDD14";
    public const string ThirdPlaceMedal = "\uD83E\uDD49";
    public const string ThongSandal = "\uD83E\uDE74";
    public const string ThoughtBalloon = "\uD83D\uDCAD";
    public const string Thread = "\uD83E\uDDF5";
    public const string ThreeOClock = "\uD83D\uDD52";
    public const string ThreeThirty = "\uD83D\uDD5E";
    public const string ThumbsDown = "\uD83D\uDC4E";
    public const string ThumbsUp = "\uD83D\uDC4D";
    public const string Ticket = "\uD83C\uDFAB";
    public const string Tiger = "\uD83D\uDC05";
    public const string TigerFace = "\uD83D\uDC2F";
    public const string TimerClock = "\u23F2\uFE0F";
    public const string TiredFace = "\uD83D\uDE2B";
    public const string Toilet = "\uD83D\uDEBD";
    public const string TokyoTower = "\uD83D\uDDFC";
    public const string Tomato = "\uD83C\uDF45";
    public const string Tongue = "\uD83D\uDC45";
    public const string Toolbox = "\uD83E\uDDF0";
    public const string Tooth = "\uD83E\uDDB7";
    public const string Toothbrush = "\uD83E\uDEA5";
    public const string TopArrow = "\uD83D\uDD1D";
    public const string TopHat = "\uD83C\uDFA9";
    public const string Tornado = "\uD83C\uDF2A\uFE0F";
    public const string Trackball = "\uD83D\uDDB2\uFE0F";
    public const string Tractor = "\uD83D\uDE9C";
    public const string TradeMark = "\u2122\uFE0F";
    public const string Train = "\uD83D\uDE86";
    public const string Tram = "\uD83D\uDE8A";
    public const string TramCar = "\uD83D\uDE8B";
    public const string TransgenderSymbol = "\u26A7\uFE0F";
    public const string TreasureChest = "\uD83E\uDE8E\uFE0F";
    public const string TriangularFlag = "\uD83D\uDEA9";
    public const string TriangularRuler = "\uD83D\uDCD0";
    public const string TridentEmblem = "\uD83D\uDD31";
    public const string Troll = "\uD83E\uDDCC";
    public const string Trolleybus = "\uD83D\uDE8E";
    public const string Trombone = "\uD83E\uDE8A\uFE0F";
    public const string Trophy = "\uD83C\uDFC6";
    public const string TropicalDrink = "\uD83C\uDF79";
    public const string TropicalFish = "\uD83D\uDC20";
    public const string Trumpet = "\uD83C\uDFBA";
    public const string Tulip = "\uD83C\uDF37";
    public const string TumblerGlass = "\uD83E\uDD43";
    public const string Turkey = "\uD83E\uDD83";
    public const string Turtle = "\uD83D\uDC22";
    public const string TwelveOClock = "\uD83D\uDD5B";
    public const string TwelveThirty = "\uD83D\uDD67";
    public const string TwoHearts = "\uD83D\uDC95";
    public const string TwoHumpCamel = "\uD83D\uDC2B";
    public const string TwoOClock = "\uD83D\uDD51";
    public const string TwoThirty = "\uD83D\uDD5D";
    public const string Umbrella = "\u2602\uFE0F";
    public const string UmbrellaOnGround = "\u26F1\uFE0F";
    public const string UmbrellaWithRainDrops = "\u2614";
    public const string UnamusedFace = "\uD83D\uDE12";
    public const string Unicorn = "\uD83E\uDD84";
    public const string Unlocked = "\uD83D\uDD13";
    public const string UpArrow = "\u2B06";
    public const string UpButton = "\uD83C\uDD99";
    public const string UpDownArrow = "\u2195\uFE0F";
    public const string UpLeftArrow = "\u2196\uFE0F";
    public const string UpRightArrow = "\u2197\uFE0F";
    public const string UpsideDownFace = "\uD83D\uDE43";
    public const string UpwardsButton = "\uD83D\uDD3C";
    public const string Vampire = "\uD83E\uDDDB";
    public const string VerticalTrafficLight = "\uD83D\uDEA6";
    public const string VibrationMode = "\uD83D\uDCF3";
    public const string VictoryHand = "\u270C";
    public const string VideoCamera = "\uD83D\uDCF9";
    public const string VideoGame = "\uD83C\uDFAE";
    public const string Videocassette = "\uD83D\uDCFC";
    public const string Violin = "\uD83C\uDFBB";
    public const string Virgo = "\u264D";
    public const string Volcano = "\uD83C\uDF0B";
    public const string Volleyball = "\uD83C\uDFD0";
    public const string VsButton = "\uD83C\uDD9A";
    public const string VulcanSalute = "\uD83D\uDD96";
    public const string Waffle = "\uD83E\uDDC7";
    public const string WaningCrescentMoon = "\uD83C\uDF18";
    public const string WaningGibbousMoon = "\uD83C\uDF16";
    public const string Warning = "\u26A0\uFE0F";
    public const string Wastebasket = "\uD83D\uDDD1\uFE0F";
    public const string Watch = "\u231A";
    public const string WaterBuffalo = "\uD83D\uDC03";
    public const string WaterCloset = "\uD83D\uDEBE";
    public const string WaterPistol = "\uD83D\uDD2B";
    public const string WaterWave = "\uD83C\uDF0A";
    public const string Watermelon = "\uD83C\uDF49";
    public const string WavingHand = "\uD83D\uDC4B";
    public const string WavyDash = "\u3030";
    public const string WaxingCrescentMoon = "\uD83C\uDF12";
    public const string WaxingGibbousMoon = "\uD83C\uDF14";
    public const string WearyCat = "\uD83D\uDE40";
    public const string WearyFace = "\uD83D\uDE29";
    public const string Wedding = "\uD83D\uDC92";
    public const string Whale = "\uD83D\uDC0B";
    public const string Wheel = "\uD83D\uDEDE";
    public const string WheelOfDharma = "\u2638\uFE0F";
    public const string WheelchairSymbol = "\u267F";
    public const string WhiteCane = "\uD83E\uDDAF";
    public const string WhiteCircle = "\u26AA";
    public const string WhiteExclamationMark = "\u2755";
    public const string WhiteFlag = "\uD83C\uDFF3\uFE0F";
    public const string WhiteFlower = "\uD83D\uDCAE";
    public const string WhiteHair = "\uD83E\uDDB3";
    public const string WhiteHeart = "\uD83E\uDD0D";
    public const string WhiteLargeSquare = "\u2B1C";
    public const string WhiteMediumSmallSquare = "\u25FD";
    public const string WhiteMediumSquare = "\u25FB\uFE0F";
    public const string WhiteQuestionMark = "\u2754";
    public const string WhiteSmallSquare = "\u25AB\uFE0F";
    public const string WhiteSquareButton = "\uD83D\uDD33";
    public const string WiltedFlower = "\uD83E\uDD40";
    public const string WindChime = "\uD83C\uDF90";
    public const string WindFace = "\uD83C\uDF2C\uFE0F";
    public const string Window = "\uD83E\uDE9F";
    public const string WineGlass = "\uD83C\uDF77";
    public const string Wing = "\uD83E\uDEBD";
    public const string WinkingFace = "\uD83D\uDE09";
    public const string WinkingFaceWithTongue = "\uD83D\uDE1C";
    public const string Wireless = "\uD83D\uDEDC";
    public const string Wolf = "\uD83D\uDC3A";
    public const string Woman = "\uD83D\uDC69";
    public const string WomanAndManHoldingHands = "\uD83D\uDC6B";
    public const string WomanDancing = "\uD83D\uDC83";
    public const string WomanWithHeadscarf = "\uD83E\uDDD5";
    public const string WomansBoot = "\uD83D\uDC62";
    public const string WomansClothes = "\uD83D\uDC5A";
    public const string WomansHat = "\uD83D\uDC52";
    public const string WomansSandal = "\uD83D\uDC61";
    public const string WomenHoldingHands = "\uD83D\uDC6D";
    public const string WomensRoom = "\uD83D\uDEBA";
    public const string Wood = "\uD83E\uDEB5";
    public const string WoozyFace = "\uD83E\uDD74";
    public const string WorldMap = "\uD83D\uDDFA\uFE0F";
    public const string Worm = "\uD83E\uDEB1";
    public const string WorriedFace = "\uD83D\uDE1F";
    public const string WrappedGift = "\uD83C\uDF81";
    public const string Wrench = "\uD83D\uDD27";
    public const string WritingHand = "\u270D";
    public const string XRay = "\uD83E\uDE7B";
    public const string Yarn = "\uD83E\uDDF6";
    public const string YawningFace = "\uD83E\uDD71";
    public const string YellowCircle = "\uD83D\uDFE1";
    public const string YellowHeart = "\uD83D\uDC9B";
    public const string YellowSquare = "\uD83D\uDFE8";
    public const string YenBanknote = "\uD83D\uDCB4";
    public const string YinYang = "\u262F\uFE0F";
    public const string YoYo = "\uD83E\uDE80";
    public const string ZanyFace = "\uD83E\uDD2A";
    public const string Zebra = "\uD83E\uDD93";
    public const string ZipperMouthFace = "\uD83E\uDD10";
    public const string Zombie = "\uD83E\uDDDF";
    public const string Zzz = "\uD83D\uDCA4";
}
```

## `Spectre.Console.Rx.ExceptionExtensions`

Contains extension methods for Exception.

```csharp
public static class ExceptionExtensions
{
    public static IRenderable GetRenderable(this Exception exception, ExceptionFormats format = ExceptionFormats.Default);
    public static IRenderable GetRenderable(this Exception exception, ExceptionSettings settings);
}
```

## `Spectre.Console.Rx.ExceptionFormats`

Represents how an exception is formatted.

```csharp
public enum ExceptionFormats
{
    Default = 0,
    NoStackTrace = 16,
    ShortenEverything = 7,
    ShortenMethods = 4,
    ShortenPaths = 1,
    ShortenTypes = 2,
    ShowLinks = 8,
}
```

## `Spectre.Console.Rx.ExceptionInfoResolver`

Used to resolve information from an Exception.

```csharp
public class ExceptionInfoResolver
{
    public ExceptionInfoResolver();
    public virtual int GetFileLineNumber(StackFrame frame);
    public virtual string GetMethodName(MethodBase method);
    public virtual string GetParameterName(ParameterInfo parameter);
    public virtual string? GetFileName(StackFrame frame);
}
```

## `Spectre.Console.Rx.ExceptionSettings`

Exception settings.

```csharp
public sealed class ExceptionSettings
{
    public ExceptionFormats Format { get; init; }
    public ExceptionInfoResolver Resolver { get; init; }
    public ExceptionSettings();
    public ExceptionStyle Style { get; init; }
}
```

## `Spectre.Console.Rx.ExceptionStyle`

Represent an exception style.

```csharp
public sealed class ExceptionStyle
{
    public ExceptionStyle();
    public Style Dimmed { get; set; }
    public Style Exception { get; set; }
    public Style LineNumber { get; set; }
    public Style Message { get; set; }
    public Style Method { get; set; }
    public Style NonEmphasized { get; set; }
    public Style ParameterName { get; set; }
    public Style ParameterType { get; set; }
    public Style Parenthesis { get; set; }
    public Style Path { get; set; }
}
```

## `Spectre.Console.Rx.ExpandableExtensions`

Contains extension methods for IExpandable.

```csharp
public static class ExpandableExtensions
{
    public static T Collapse<T>(this T obj) where T : class, IExpandable;
    public static T Expand<T>(this T obj) where T : class, IExpandable;
}
```

## `Spectre.Console.Rx.FigletFont`

Represents a Figlet font.

```csharp
public sealed class FigletFont
{
    public char Hardblank { get; }
    public int Baseline { get; }
    public int Count { get; }
    public int Height { get; }
    public int MaxWidth { get; }
    public int SmushingRules { get; }
    public static FigletFont Default { get; }
    public static FigletFont Load(Stream stream);
    public static FigletFont Load(string path);
    public static FigletFont Parse(string source);
}
```

## `Spectre.Console.Rx.FigletLayoutMode`

Represents the different Figlet layout modes.

```csharp
public enum FigletLayoutMode
{
    Fitted = 1,
    FullSize = 0,
    Smushed = 2,
}
```

## `Spectre.Console.Rx.FigletText`

Represents text rendered with a Figlet font.

```csharp
public sealed class FigletText : IHasJustification, Renderable
{
    protected override IEnumerable<Segment> Render(RenderOptions options, int maxWidth);
    public Color? Color { get; set; }
    public FigletLayoutMode LayoutMode { get; set; }
    public FigletText(FigletFont font, string text);
    public FigletText(string text);
    public Justify? Justification { get; set; }
    public bool Pad { get; set; }
}
```

## `Spectre.Console.Rx.FigletTextExtensions`

Contains extension methods for FigletText.

```csharp
public static class FigletTextExtensions
{
    public static FigletText Color(this FigletText text, Color? color);
    public static FigletText Fitted(this FigletText text);
    public static FigletText FullSize(this FigletText text);
    public static FigletText LayoutMode(this FigletText text, FigletLayoutMode mode);
    public static FigletText Smushed(this FigletText text);
}
```

## `Spectre.Console.Rx.FileSizeBase`

Determines possible file size base prefixes. (base 2/base 10).

```csharp
public enum FileSizeBase
{
    Binary = 1024,
    Decimal = 1000,
}
```

## `Spectre.Console.Rx.Grid`

A renderable grid.

```csharp
public sealed class Grid : IExpandable, JustInTimeRenderable
{
    protected override IRenderable Build();
    protected override bool HasDirtyChildren();
    public Grid AddColumn();
    public Grid AddColumn(GridColumn column);
    public Grid AddRow(params IRenderable[] columns);
    public Grid();
    public IReadOnlyList<GridColumn> Columns { get; }
    public IReadOnlyList<GridRow> Rows { get; }
    public bool Expand { get; set; }
    public int? Width { get; set; }
}
```

## `Spectre.Console.Rx.GridColumn`

Represents a grid column.

```csharp
public sealed class GridColumn : IColumn, IHasDirtyState
{
    public GridColumn();
    public Justify? Alignment { get; set; }
    public Padding? Padding { get; set; }
    public bool NoWrap { get; set; }
    public int? Width { get; set; }
}
```

## `Spectre.Console.Rx.GridExtensions`

Contains extension methods for Grid.

```csharp
public static class GridExtensions
{
    public static Grid AddColumns(this Grid grid, int count);
    public static Grid AddColumns(this Grid grid, params GridColumn[] columns);
    public static Grid AddEmptyRow(this Grid grid);
    public static Grid AddRow(this Grid grid, params string[] columns);
    public static Grid Width(this Grid grid, int? width);
}
```

## `Spectre.Console.Rx.GridRow`

Represents a grid row.

```csharp
public sealed class GridRow : IEnumerable<IRenderable>
{
    public GridRow(IEnumerable<IRenderable> items);
    public IEnumerator<IRenderable> GetEnumerator();
    public IRenderable this[int index] { get; }
}
```

## `Spectre.Console.Rx.HasBorderExtensions`

Contains extension methods for IHasBorder.

```csharp
public static class HasBorderExtensions
{
    public static T BorderColor<T>(this T obj, Color color) where T : class, IHasBorder;
    public static T BorderStyle<T>(this T obj, Style style) where T : class, IHasBorder;
    public static T NoSafeBorder<T>(this T obj) where T : class, IHasBorder;
    public static T SafeBorder<T>(this T obj) where T : class, IHasBorder;
}
```

## `Spectre.Console.Rx.HasBoxBorderExtensions`

Contains extension methods for IHasBoxBorder.

```csharp
public static class HasBoxBorderExtensions
{
    public static T AsciiBorder<T>(this T obj) where T : class, IHasBoxBorder;
    public static T BeveledBorder<T>(this T obj) where T : class, IHasBoxBorder;
    public static T Border<T>(this T obj, BoxBorder border) where T : class, IHasBoxBorder;
    public static T DashedBorder<T>(this T obj) where T : class, IHasBoxBorder;
    public static T DashedWideBorder<T>(this T obj) where T : class, IHasBoxBorder;
    public static T DottedBorder<T>(this T obj) where T : class, IHasBoxBorder;
    public static T DoubleBorder<T>(this T obj) where T : class, IHasBoxBorder;
    public static T DoubleHorizontalBorder<T>(this T obj) where T : class, IHasBoxBorder;
    public static T DoubleVerticalBorder<T>(this T obj) where T : class, IHasBoxBorder;
    public static T HeavyBorder<T>(this T obj) where T : class, IHasBoxBorder;
    public static T HeavyDashedBorder<T>(this T obj) where T : class, IHasBoxBorder;
    public static T HeavyDashedWideBorder<T>(this T obj) where T : class, IHasBoxBorder;
    public static T HeavyDottedBorder<T>(this T obj) where T : class, IHasBoxBorder;
    public static T HeavyHorizontalBorder<T>(this T obj) where T : class, IHasBoxBorder;
    public static T HeavyVerticalBorder<T>(this T obj) where T : class, IHasBoxBorder;
    public static T McGuganHorizontalBorder<T>(this T obj) where T : class, IHasBoxBorder;
    public static T McGuganVerticalBorder<T>(this T obj) where T : class, IHasBoxBorder;
    public static T NearBorder<T>(this T obj) where T : class, IHasBoxBorder;
    public static T NoBorder<T>(this T obj) where T : class, IHasBoxBorder;
    public static T RoundedBorder<T>(this T obj) where T : class, IHasBoxBorder;
    public static T RoundedDashedBorder<T>(this T obj) where T : class, IHasBoxBorder;
    public static T RoundedDashedWideBorder<T>(this T obj) where T : class, IHasBoxBorder;
    public static T RoundedDottedBorder<T>(this T obj) where T : class, IHasBoxBorder;
    public static T SquareBorder<T>(this T obj) where T : class, IHasBoxBorder;
}
```

## `Spectre.Console.Rx.HasCultureExtensions`

Contains extension methods for IHasCulture.

```csharp
public static class HasCultureExtensions
{
    public static T Culture<T>(this T obj, CultureInfo culture) where T : class, IHasCulture;
    public static T Culture<T>(this T obj, int culture) where T : class, IHasCulture;
    public static T Culture<T>(this T obj, string name) where T : class, IHasCulture;
}
```

## `Spectre.Console.Rx.HasJustificationExtensions`

Contains extension methods for IHasJustification.

```csharp
public static class HasJustificationExtensions
{
    public static T Centered<T>(this T obj) where T : class, IHasJustification;
    public static T Justify<T>(this T obj, Justify? alignment) where T : class, IHasJustification;
    public static T LeftJustified<T>(this T obj) where T : class, IHasJustification;
    public static T RightJustified<T>(this T obj) where T : class, IHasJustification;
}
```

## `Spectre.Console.Rx.HasTableBorderExtensions`

Contains extension methods for IHasTableBorder.

```csharp
public static class HasTableBorderExtensions
{
    public static T Ascii2Border<T>(this T obj) where T : class, IHasTableBorder;
    public static T AsciiBorder<T>(this T obj) where T : class, IHasTableBorder;
    public static T AsciiDoubleHeadBorder<T>(this T obj) where T : class, IHasTableBorder;
    public static T Border<T>(this T obj, TableBorder border) where T : class, IHasTableBorder;
    public static T DoubleBorder<T>(this T obj) where T : class, IHasTableBorder;
    public static T DoubleEdgeBorder<T>(this T obj) where T : class, IHasTableBorder;
    public static T HeavyBorder<T>(this T obj) where T : class, IHasTableBorder;
    public static T HeavyEdgeBorder<T>(this T obj) where T : class, IHasTableBorder;
    public static T HeavyHeadBorder<T>(this T obj) where T : class, IHasTableBorder;
    public static T HorizontalBorder<T>(this T obj) where T : class, IHasTableBorder;
    public static T MarkdownBorder<T>(this T obj) where T : class, IHasTableBorder;
    public static T MinimalBorder<T>(this T obj) where T : class, IHasTableBorder;
    public static T MinimalDoubleHeadBorder<T>(this T obj) where T : class, IHasTableBorder;
    public static T MinimalHeavyHeadBorder<T>(this T obj) where T : class, IHasTableBorder;
    public static T MinimalistBorder<T>(this T obj) where T : class, IHasTableBorder;
    public static T NoBorder<T>(this T obj) where T : class, IHasTableBorder;
    public static T RoundedBorder<T>(this T obj) where T : class, IHasTableBorder;
    public static T SimpleBorder<T>(this T obj) where T : class, IHasTableBorder;
    public static T SimpleHeavyBorder<T>(this T obj) where T : class, IHasTableBorder;
    public static T SquareBorder<T>(this T obj) where T : class, IHasTableBorder;
}
```

## `Spectre.Console.Rx.HasTreeNodeExtensions`

Contains extension methods for IHasTreeNodes.

```csharp
public static class HasTreeNodeExtensions
{
    public static TreeNode AddNode<T>(this T obj, IRenderable renderable) where T : IHasTreeNodes;
    public static TreeNode AddNode<T>(this T obj, TreeNode node) where T : IHasTreeNodes;
    public static TreeNode AddNode<T>(this T obj, string markup) where T : IHasTreeNodes;
    public static void AddNodes<T>(this T obj, IEnumerable<IRenderable> nodes) where T : IHasTreeNodes;
    public static void AddNodes<T>(this T obj, IEnumerable<TreeNode> nodes) where T : IHasTreeNodes;
    public static void AddNodes<T>(this T obj, IEnumerable<string> nodes) where T : IHasTreeNodes;
    public static void AddNodes<T>(this T obj, params IRenderable[] nodes) where T : IHasTreeNodes;
    public static void AddNodes<T>(this T obj, params TreeNode[] nodes) where T : IHasTreeNodes;
    public static void AddNodes<T>(this T obj, params string[] nodes) where T : IHasTreeNodes;
}
```

## `Spectre.Console.Rx.HorizontalAlignment`

Represents horizontal alignment.

```csharp
public enum HorizontalAlignment
{
    Center = 1,
    Left = 0,
    Right = 2,
}
```

## `Spectre.Console.Rx.IAlignable`

Represents something that is alignable.

```csharp
public interface IAlignable
{
    public Justify? Alignment { get; set; }
}
```

## `Spectre.Console.Rx.IAnsiConsole`

Represents a console.

```csharp
public interface IAnsiConsole
{
    public IAnsiConsoleCursor Cursor { get; }
    public IAnsiConsoleInput Input { get; }
    public IExclusivityMode ExclusivityMode { get; }
    public Profile Profile { get; }
    public RenderPipeline Pipeline { get; }
    public void Clear(bool home);
    public void Write(IRenderable renderable);
    public void WriteAnsi(Action<AnsiWriter> action);
}
```

## `Spectre.Console.Rx.IAnsiConsoleCursor`

Represents the console's cursor.

```csharp
public interface IAnsiConsoleCursor
{
    public void Move(CursorDirection direction, int steps);
    public void SetPosition(int column, int line);
    public void Show(bool show);
}
```

## `Spectre.Console.Rx.IAnsiConsoleInput`

Represents the console's input mechanism.

```csharp
public interface IAnsiConsoleInput
{
    public ConsoleKeyInfo? ReadKey(bool intercept);
    public Task<ConsoleKeyInfo?> ReadKeyAsync(bool intercept, CancellationToken cancellationToken);
    public bool IsKeyAvailable();
}
```

## `Spectre.Console.Rx.IAnsiConsoleOutput`

Represents console output.

```csharp
public interface IAnsiConsoleOutput
{
    public TextWriter Writer { get; }
    public bool IsTerminal { get; }
    public int Height { get; }
    public int Width { get; }
    public void SetEncoding(Encoding encoding);
}
```

## `Spectre.Console.Rx.IBarChartItem`

Represents a bar chart item.

```csharp
public interface IBarChartItem
{
    public Color? Color { get; }
    public double Value { get; }
    public string Label { get; }
}
```

## `Spectre.Console.Rx.IBreakdownChartItem`

Represents a breakdown chart item.

```csharp
public interface IBreakdownChartItem
{
    public Color Color { get; }
    public double Value { get; }
    public string Label { get; }
}
```

## `Spectre.Console.Rx.IColumn`

Represents a column.

```csharp
public interface IColumn : IAlignable, IPaddable
{
    public bool NoWrap { get; set; }
    public int? Width { get; set; }
}
```

## `Spectre.Console.Rx.IContext`

IContext.

```csharp
public interface IContext : IDisposable
{
    public bool IsFinished { get; }
    public void Refresh();
}
```

## `Spectre.Console.Rx.IExclusivityMode`

Represents an exclusivity mode.

```csharp
public interface IExclusivityMode
{
    public T? Run<T>(Func<T?> func);
    public Task<T?> RunAsync<T>(Func<Task<T?>> func);
}
```

## `Spectre.Console.Rx.IExpandable`

Represents something that is expandable.

```csharp
public interface IExpandable
{
    public bool Expand { get; set; }
}
```

## `Spectre.Console.Rx.IHasBorder`

Represents something that has a border.

```csharp
public interface IHasBorder
{
    public Style? BorderStyle { get; set; }
    public bool UseSafeBorder { get; set; }
}
```

## `Spectre.Console.Rx.IHasBoxBorder`

Represents something that has a box border.

```csharp
public interface IHasBoxBorder
{
    public BoxBorder Border { get; set; }
}
```

## `Spectre.Console.Rx.IHasCulture`

Represents something that has a culture.

```csharp
public interface IHasCulture
{
    public CultureInfo? Culture { get; set; }
}
```

## `Spectre.Console.Rx.IHasJustification`

Represents something that has justification.

```csharp
public interface IHasJustification
{
    public Justify? Justification { get; set; }
}
```

## `Spectre.Console.Rx.IHasTableBorder`

Represents something that has a border.

```csharp
public interface IHasTableBorder : IHasBorder
{
    public TableBorder Border { get; set; }
}
```

## `Spectre.Console.Rx.IHasTreeNodes`

Represents something that has tree nodes.

```csharp
public interface IHasTreeNodes
{
    public List<TreeNode> Nodes { get; }
}
```

## `Spectre.Console.Rx.IHasVisibility`

Represents something that can be hidden.

```csharp
public interface IHasVisibility
{
    public bool IsVisible { get; set; }
}
```

## `Spectre.Console.Rx.IMultiSelectionItem<T>`

Represent a multi selection prompt item.

```csharp
public interface IMultiSelectionItem<T> : ISelectionItem<T>
{
    public IMultiSelectionItem<T> Select();
    public bool IsSelected { get; }
}
```

## `Spectre.Console.Rx.IOverflowable`

Represents something that can overflow.

```csharp
public interface IOverflowable
{
    public Overflow? Overflow { get; set; }
}
```

## `Spectre.Console.Rx.IPaddable`

Represents something that is paddable.

```csharp
public interface IPaddable
{
    public Padding? Padding { get; set; }
}
```

## `Spectre.Console.Rx.IProfileEnricher`

Represents something that can enrich a profile.

```csharp
public interface IProfileEnricher
{
    public bool Enabled(IDictionary<string, string> environmentVariables);
    public string Name { get; }
    public void Enrich(Profile profile);
}
```

## `Spectre.Console.Rx.IPrompt<T>`

Represents a prompt.

```csharp
public interface IPrompt<T>
{
    public T? Show(IAnsiConsole console);
    public Task<T?> ShowAsync(IAnsiConsole console, CancellationToken cancellationToken);
}
```

## `Spectre.Console.Rx.IReadOnlyCapabilities`

Represents (read-only) terminal capabilities.

```csharp
public interface IReadOnlyCapabilities : IReadOnlyAnsiCapabilities
{
    public bool Interactive { get; }
    public bool Legacy { get; }
    public bool Unicode { get; }
}
```

## `Spectre.Console.Rx.ISelectionItem<T>`

Represent a selection item.

```csharp
public interface ISelectionItem<T>
{
    public ISelectionItem<T> AddChild(T child);
}
```

## `Spectre.Console.Rx.ISpectreConsoleScheduler`

ISpectreConsoleScheduler.

```csharp
public interface ISpectreConsoleScheduler : IDisposable, ISequencer, IServiceProvider, IStopwatchProvider
{
    public SynchronizationContext SynchronizationContext { get; }
    public Task Sleep(TimeSpan delay, CancellationToken cancellationToken = default);
    public bool IsRunning { get; }
    public void Start();
    public void Stop();
}
```

## `Spectre.Console.Rx.InteractionSupport`

Determines interactivity support.

```csharp
public enum InteractionSupport
{
    Detect = 0,
    No = 2,
    Yes = 1,
}
```

## `Spectre.Console.Rx.Justify`

Represents text justification.

```csharp
public enum Justify
{
    Center = 2,
    Left = 0,
    Right = 1,
}
```

## `Spectre.Console.Rx.Layout`

Represents a renderable to divide a fixed height into rows or columns.

```csharp
public sealed class Layout : IHasVisibility, IRatioResolvable, Renderable
{
    protected override IEnumerable<Segment> Render(RenderOptions options, int maxWidth);
    public Layout GetLayout(string name);
    public Layout SplitColumns(params Layout[] children);
    public Layout SplitRows(params Layout[] children);
    public Layout Update(IRenderable renderable);
    public Layout this[string name] { get; }
    public Layout(IRenderable renderable);
    public Layout(string name);
    public Layout(string? name = null, IRenderable? renderable = null);
    public bool IsVisible { get; set; }
    public int MinimumSize { get; set; }
    public int Ratio { get; set; }
    public int? Size { get; set; }
    public string? Name { get; set; }
}
```

## `Spectre.Console.Rx.LayoutExtensions`

Contains extension methods for Layout.

```csharp
public static class LayoutExtensions
{
    public static Layout MinimumSize(this Layout layout, int size);
    public static Layout Ratio(this Layout layout, int ratio);
    public static Layout Size(this Layout layout, int size);
}
```

## `Spectre.Console.Rx.LiveDisplay`

Represents a live display.

```csharp
public sealed class LiveDisplay
{
    public LiveDisplay(IAnsiConsole console, IRenderable target);
    public T? Start<T>(Func<LiveDisplayContext, T?> func);
    public Task StartAsync(Func<LiveDisplayContext, Task> func);
    public Task<T?> StartAsync<T>(Func<LiveDisplayContext, Task<T?>> func);
    public VerticalOverflow Overflow { get; set; }
    public VerticalOverflowCropping Cropping { get; set; }
    public bool AutoClear { get; set; }
    public void Start(Action<LiveDisplayContext> action);
}
```

## `Spectre.Console.Rx.LiveDisplayContext`

Represents a context that can be used to interact with a LiveDisplay.

```csharp
public sealed class LiveDisplayContext
{
    public void Refresh();
    public void UpdateTarget(IRenderable? target);
}
```

## `Spectre.Console.Rx.LiveDisplayExtensions`

Contains extension methods for LiveDisplay.

```csharp
public static class LiveDisplayExtensions
{
    public static LiveDisplay AutoClear(this LiveDisplay live, bool enabled);
    public static LiveDisplay Cropping(this LiveDisplay live, VerticalOverflowCropping cropping);
    public static LiveDisplay Overflow(this LiveDisplay live, VerticalOverflow overflow);
}
```

## `Spectre.Console.Rx.Markup`

A renderable piece of markup text.

```csharp
public sealed class Markup : IHasJustification, IOverflowable, Renderable
{
    protected override IEnumerable<Segment> Render(RenderOptions options, int maxWidth);
    protected override Measurement Measure(RenderOptions options, int maxWidth);
    public Justify? Justification { get; set; }
    public Markup(string text, Style? style = default);
    public Overflow? Overflow { get; set; }
    public int Length { get; }
    public int Lines { get; }
    public static Markup FromInterpolated(FormattableString value, Style? style = default);
    public static Markup FromInterpolated(IFormatProvider provider, FormattableString value, Style? style = default);
    public static string Escape(string text);
    public static string Remove(string text);
}
```

## `Spectre.Console.Rx.MultiSelectionPrompt<T>`

Represents a multi selection list prompt.

```csharp
public sealed class MultiSelectionPrompt<T> : IListPromptStrategy<T>, IPrompt<List<T>>
{
    public Func<List<T>>? CancelResult { get; set; }
    public Func<T, string>? Converter { get; set; }
    public IEnumerable<T> GetParents(T item);
    public IMultiSelectionItem<T> AddChoice(T item);
    public List<T> Show(IAnsiConsole console);
    public MultiSelectionPrompt(IEqualityComparer<T>? comparer = null);
    public SelectionMode Mode { get; set; }
    public Style? HighlightStyle { get; set; }
    public T? DefaultValue { get; set; }
    public T? GetParent(T item);
    public Task<List<T>> ShowAsync(IAnsiConsole console, CancellationToken cancellationToken);
    public bool Required { get; set; }
    public bool WrapAround { get; set; }
    public int PageSize { get; set; }
    public string? InstructionsText { get; set; }
    public string? MoreChoicesText { get; set; }
    public string? Title { get; set; }
}
```

## `Spectre.Console.Rx.MultiSelectionPromptExtensions`

Contains extension methods for MultiSelectionPrompt.

```csharp
public static class MultiSelectionPromptExtensions
{
    public static MultiSelectionPrompt<T> AddCancelResult<T>(this MultiSelectionPrompt<T> obj);
    public static MultiSelectionPrompt<T> AddCancelResult<T>(this MultiSelectionPrompt<T> obj, Func<List<T>> cancelResultFunc);
    public static MultiSelectionPrompt<T> AddCancelResult<T>(this MultiSelectionPrompt<T> obj, List<T> cancelResult);
    public static MultiSelectionPrompt<T> AddCancelResult<T>(this MultiSelectionPrompt<T> obj, T cancelResult);
    public static MultiSelectionPrompt<T> AddChoiceGroup<T>(this MultiSelectionPrompt<T> obj, T group, IEnumerable<T> choices);
    public static MultiSelectionPrompt<T> AddChoiceGroup<T>(this MultiSelectionPrompt<T> obj, T group, params T[] choices);
    public static MultiSelectionPrompt<T> AddChoices<T>(this MultiSelectionPrompt<T> obj, IEnumerable<T> choices);
    public static MultiSelectionPrompt<T> AddChoices<T>(this MultiSelectionPrompt<T> obj, T choice, Action<IMultiSelectionItem<T>> configurator);
    public static MultiSelectionPrompt<T> AddChoices<T>(this MultiSelectionPrompt<T> obj, params T[] choices);
    public static MultiSelectionPrompt<T> DefaultValue<T>(this MultiSelectionPrompt<T> obj, T? defaultValue);
    public static MultiSelectionPrompt<T> HighlightStyle<T>(this MultiSelectionPrompt<T> obj, Style highlightStyle);
    public static MultiSelectionPrompt<T> InstructionsText<T>(this MultiSelectionPrompt<T> obj, string? text);
    public static MultiSelectionPrompt<T> Mode<T>(this MultiSelectionPrompt<T> obj, SelectionMode mode);
    public static MultiSelectionPrompt<T> MoreChoicesText<T>(this MultiSelectionPrompt<T> obj, string? text);
    public static MultiSelectionPrompt<T> NotRequired<T>(this MultiSelectionPrompt<T> obj);
    public static MultiSelectionPrompt<T> PageSize<T>(this MultiSelectionPrompt<T> obj, int pageSize);
    public static MultiSelectionPrompt<T> Required<T>(this MultiSelectionPrompt<T> obj);
    public static MultiSelectionPrompt<T> Required<T>(this MultiSelectionPrompt<T> obj, bool required);
    public static MultiSelectionPrompt<T> Select<T>(this MultiSelectionPrompt<T> obj, T item);
    public static MultiSelectionPrompt<T> Title<T>(this MultiSelectionPrompt<T> obj, string? title);
    public static MultiSelectionPrompt<T> UseConverter<T>(this MultiSelectionPrompt<T> obj, Func<T, string>? displaySelector);
    public static MultiSelectionPrompt<T> WrapAround<T>(this MultiSelectionPrompt<T> obj, bool shouldWrap = true);
}
```

## `Spectre.Console.Rx.Overflow`

Represents text overflow.

```csharp
public enum Overflow
{
    Crop = 1,
    Ellipsis = 2,
    Fold = 0,
}
```

## `Spectre.Console.Rx.OverflowableExtensions`

Contains extension methods for IOverflowable.

```csharp
public static class OverflowableExtensions
{
    public static T Crop<T>(this T obj) where T : class, IOverflowable;
    public static T Ellipsis<T>(this T obj) where T : class, IOverflowable;
    public static T Fold<T>(this T obj) where T : class, IOverflowable;
    public static T Overflow<T>(this T obj, Overflow overflow) where T : class, IOverflowable;
}
```

## `Spectre.Console.Rx.PaddableExtensions`

Contains extension methods for IPaddable.

```csharp
public static class PaddableExtensions
{
    public static T PadBottom<T>(this T obj, int bottom) where T : class, IPaddable;
    public static T PadLeft<T>(this T obj, int left) where T : class, IPaddable;
    public static T PadRight<T>(this T obj, int right) where T : class, IPaddable;
    public static T PadTop<T>(this T obj, int top) where T : class, IPaddable;
    public static T Padding<T>(this T obj, Padding padding) where T : class, IPaddable;
    public static T Padding<T>(this T obj, int horizontal, int vertical) where T : class, IPaddable;
    public static T Padding<T>(this T obj, int left, int top, int right, int bottom) where T : class, IPaddable;
}
```

## `Spectre.Console.Rx.Padder`

Represents padding around a IRenderable object.

```csharp
public sealed class Padder : IExpandable, IPaddable, Renderable
{
    protected override IEnumerable<Segment> Render(RenderOptions options, int maxWidth);
    protected override Measurement Measure(RenderOptions options, int maxWidth);
    public Padder(IRenderable child, Padding? padding = default);
    public Padding? Padding { get; set; }
    public bool Expand { get; set; }
}
```

## `Spectre.Console.Rx.Padding`

Represents padding.

```csharp
public struct Padding : IEquatable<Padding>
{
    public Padding(int horizontal, int vertical);
    public Padding(int left, int top, int right, int bottom);
    public Padding(int size);
    public bool Equals(Padding other);
    public int Bottom { get; }
    public int GetHeight();
    public int GetWidth();
    public int Left { get; }
    public int Right { get; }
    public int Top { get; }
    public override bool Equals(object? obj);
    public override int GetHashCode();
    public static bool operator ==(Padding left, Padding right);
    public static bool operator !=(Padding left, Padding right);
}
```

## `Spectre.Console.Rx.PaddingExtensions`

Contains extension methods for Padding.

```csharp
public static class PaddingExtensions
{
    public static int GetBottomSafe(this Padding? padding);
    public static int GetLeftSafe(this Padding? padding);
    public static int GetRightSafe(this Padding? padding);
    public static int GetTopSafe(this Padding? padding);
}
```

## `Spectre.Console.Rx.Panel`

A renderable panel.

```csharp
public sealed class Panel : IExpandable, IHasBorder, IHasBoxBorder, IPaddable, Renderable
{
    protected override IEnumerable<Segment> Render(RenderOptions options, int maxWidth);
    protected override Measurement Measure(RenderOptions options, int maxWidth);
    public BoxBorder Border { get; set; }
    public Padding? Padding { get; set; }
    public Panel(IRenderable content);
    public Panel(string text);
    public PanelHeader? Header { get; set; }
    public Style? BorderStyle { get; set; }
    public bool Expand { get; set; }
    public bool UseSafeBorder { get; set; }
    public int? Height { get; set; }
    public int? Width { get; set; }
}
```

## `Spectre.Console.Rx.PanelExtensions`

Contains extension methods for Panel.

```csharp
public static class PanelExtensions
{
    public static Panel Header(this Panel panel, PanelHeader header);
    public static Panel Header(this Panel panel, string text, Justify? alignment = default);
    public static Panel HeaderAlignment(this Panel panel, Justify alignment);
}
```

## `Spectre.Console.Rx.PanelHeader`

Represents a panel header.

```csharp
public sealed class PanelHeader : IHasJustification
{
    public Justify? Justification { get; set; }
    public PanelHeader SetAlignment(Justify alignment);
    public PanelHeader SetStyle(Style? style);
    public PanelHeader SetStyle(string style);
    public PanelHeader(string text, Justify? alignment = default);
    public string Text { get; }
}
```

## `Spectre.Console.Rx.Paragraph`

A paragraph of text where different parts of the paragraph can have individual styling.

```csharp
public sealed class Paragraph : IHasJustification, IOverflowable, Renderable
{
    protected override IEnumerable<Segment> Render(RenderOptions options, int maxWidth);
    protected override Measurement Measure(RenderOptions options, int maxWidth);
    public Justify? Justification { get; set; }
    public Overflow? Overflow { get; set; }
    public Paragraph Append(string text, Style? style = default, Link? link = null);
    public Paragraph();
    public Paragraph(string text, Style? style = default, Link? link = null);
    public int Length { get; }
    public int Lines { get; }
}
```

## `Spectre.Console.Rx.PercentageColumn`

A column showing task progress in percentage.

```csharp
public sealed class PercentageColumn : ProgressColumn
{
    public PercentageColumn();
    public Style CompletedStyle { get; set; }
    public Style Style { get; set; }
    public override IRenderable Render(RenderOptions options, ProgressTask task, TimeSpan deltaTime);
    public override int? GetColumnWidth(RenderOptions options);
}
```

## `Spectre.Console.Rx.PercentageColumnExtensions`

Contains extension methods for PercentageColumn.

```csharp
public static class PercentageColumnExtensions
{
    public static PercentageColumn CompletedStyle(this PercentageColumn column, Style style);
    public static PercentageColumn Style(this PercentageColumn column, Style style);
}
```

## `Spectre.Console.Rx.Profile`

Represents a console profile.

```csharp
public sealed class Profile
{
    public Capabilities Capabilities { get; set; }
    public Encoding Encoding { get; set; }
    public IAnsiConsoleOutput Out { get; set; }
    public IReadOnlyCollection<string> Enrichers { get; }
    public Profile(IAnsiConsoleOutput out, Capabilities capabilities, Encoding encoding);
    public bool Supports(ColorSystem colorSystem);
    public int Height { get; set; }
    public int Width { get; set; }
    public void ResetSize();
}
```

## `Spectre.Console.Rx.ProfileEnrichment`

Contains settings for profile enrichment.

```csharp
public sealed class ProfileEnrichment
{
    public List<IProfileEnricher>? Enrichers { get; set; }
    public ProfileEnrichment();
    public bool UseDefaultEnrichers { get; set; }
}
```

## `Spectre.Console.Rx.Progress`

Represents a task list.

```csharp
public sealed class Progress
{
    public Func<IRenderable, IReadOnlyList<ProgressTask>, IRenderable> RenderHook { get; set; }
    public Progress(IAnsiConsole console, TimeProvider? timeProvider = null);
    public T? Start<T>(Func<ProgressContext, T?> func);
    public Task StartAsync(Func<ProgressContext, Task> action);
    public Task<T?> StartAsync<T>(Func<ProgressContext, Task<T?>> action);
    public TimeSpan RefreshRate { get; set; }
    public bool AutoClear { get; set; }
    public bool AutoRefresh { get; set; }
    public bool ExcludeVerticalPadding { get; set; }
    public bool HideCompleted { get; set; }
    public void Start(Action<ProgressContext> action);
}
```

## `Spectre.Console.Rx.ProgressBarColumn`

A column showing task progress as a progress bar.

```csharp
public sealed class ProgressBarColumn : ProgressColumn
{
    public ProgressBarColumn();
    public Style CompletedStyle { get; set; }
    public Style FinishedStyle { get; set; }
    public Style IndeterminateStyle { get; set; }
    public Style RemainingStyle { get; set; }
    public int? Width { get; set; }
    public override IRenderable Render(RenderOptions options, ProgressTask task, TimeSpan deltaTime);
}
```

## `Spectre.Console.Rx.ProgressBarColumnExtensions`

Contains extension methods for ProgressBarColumn.

```csharp
public static class ProgressBarColumnExtensions
{
    public static ProgressBarColumn CompletedStyle(this ProgressBarColumn column, Style style);
    public static ProgressBarColumn FinishedStyle(this ProgressBarColumn column, Style style);
    public static ProgressBarColumn RemainingStyle(this ProgressBarColumn column, Style style);
}
```

## `Spectre.Console.Rx.ProgressColumn`

Represents a progress column.

```csharp
public abstract class ProgressColumn
{
    protected ProgressColumn();
    protected internal virtual bool NoWrap { get; }
    public abstract IRenderable Render(RenderOptions options, ProgressTask task, TimeSpan deltaTime);
    public virtual int? GetColumnWidth(RenderOptions options);
}
```

## `Spectre.Console.Rx.ProgressContext`

Represents a context that can be used to interact with a Progress.

```csharp
public sealed class ProgressContext
{
    public ProgressTask AddTask(string description, ProgressTaskSettings settings);
    public ProgressTask AddTask(string description, bool autoStart = true, double maxValue = 100);
    public ProgressTask AddTaskAfter(string description, ProgressTask referenceProgressTask, bool autoStart = true, double maxValue = 100);
    public ProgressTask AddTaskAfter(string description, ProgressTaskSettings settings, ProgressTask referenceProgressTask);
    public ProgressTask AddTaskAt(string description, ProgressTaskSettings settings, int index);
    public ProgressTask AddTaskAt(string description, int index, bool autoStart = true, double maxValue = 100);
    public ProgressTask AddTaskBefore(string description, ProgressTask referenceProgressTask, bool autoStart = true, double maxValue = 100);
    public ProgressTask AddTaskBefore(string description, ProgressTaskSettings settings, ProgressTask referenceProgressTask);
    public bool IsFinished { get; }
    public bool RemoveTask(ProgressTask task);
    public void Refresh();
}
```

## `Spectre.Console.Rx.ProgressExtensions`

Contains extension methods for Progress.

```csharp
public static class ProgressExtensions
{
    public static Progress AutoClear(this Progress progress, bool enabled);
    public static Progress AutoRefresh(this Progress progress, bool enabled);
    public static Progress Columns(this Progress progress, params ProgressColumn[] columns);
    public static Progress ExcludeVerticalPadding(this Progress progress);
    public static Progress ExcludeVerticalPadding(this Progress progress, bool enabled);
    public static Progress HideCompleted(this Progress progress, bool enabled);
    public static Progress IncludeVerticalPadding(this Progress progress);
    public static Progress UseRenderHook(this Progress progress, Func<IRenderable, IReadOnlyList<ProgressTask>, IRenderable> renderHook);
}
```

## `Spectre.Console.Rx.ProgressTask`

Represents a progress task.

```csharp
public sealed class ProgressTask : IProgress<double>
{
    public DateTime? StartTime { get; }
    public DateTime? StopTime { get; }
    public ProgressTask(int id, string description, double maxValue, bool autoStart = true, TimeProvider? timeProvider = null);
    public ProgressTaskState State { get; }
    public TimeSpan MaxSamplingAge { get; set; }
    public TimeSpan MaxTimeForSpeedCache { get; set; }
    public TimeSpan? ElapsedTime { get; }
    public TimeSpan? RemainingTime { get; }
    public bool IsFinished { get; }
    public bool IsIndeterminate { get; set; }
    public bool IsStarted { get; }
    public bool? HideWhenCompleted { get; set; }
    public double MaxValue { get; set; }
    public double Percentage { get; }
    public double Value { get; set; }
    public double? Speed { get; }
    public int Id { get; }
    public int MaxSamplesKept { get; set; }
    public object? Tag { get; set; }
    public string Description { get; set; }
    public void Increment(double value);
    public void StartTask();
    public void StopTask();
}
```

## `Spectre.Console.Rx.ProgressTaskExtensions`

Contains extension methods for ProgressTask.

```csharp
public static class ProgressTaskExtensions
{
    public static ProgressTask Description(this ProgressTask task, string description);
    public static ProgressTask HideWhenCompleted(this ProgressTask task, bool hideWhenCompleted = true);
    public static ProgressTask IsIndeterminate(this ProgressTask task, bool indeterminate = true);
    public static ProgressTask MaxValue(this ProgressTask task, double value);
    public static ProgressTask Tag(this ProgressTask task, object? tag);
    public static ProgressTask Value(this ProgressTask task, double value);
}
```

## `Spectre.Console.Rx.ProgressTaskSettings`

Represents settings for a progress task.

```csharp
public sealed class ProgressTaskSettings
{
    public ProgressTaskSettings();
    public bool AutoStart { get; set; }
    public double MaxValue { get; set; }
}
```

## `Spectre.Console.Rx.ProgressTaskState`

Represents progress task state.

```csharp
public sealed class ProgressTaskState
{
    public ProgressTaskState();
    public T Get<T>(string key) where T : struct;
    public T Update<T>(string key, Func<T, T> func) where T : struct;
}
```

## `Spectre.Console.Rx.ProportionalWidth`

Represents a relative weight used to divide the width remaining after fixed and content-sized columns have been measured.

```csharp
public struct ProportionalWidth : IEquatable<ProportionalWidth>
{
    public ProportionalWidth(double weight);
    public bool Equals(ProportionalWidth other);
    public double Weight { get; }
    public override bool Equals(object? obj);
    public override int GetHashCode();
    public static bool operator ==(ProportionalWidth left, ProportionalWidth right);
    public static bool operator !=(ProportionalWidth left, ProportionalWidth right);
}
```

## `Spectre.Console.Rx.ReactiveConsoleObservableExtensions`

Awaitable helpers for reactive console observables.

```csharp
public static class ReactiveConsoleObservableExtensions
{
    public static Task RunAsync<TContext>(this IObservable<TContext?> source, Action<TContext?> onNext, CancellationToken ct = default);
    public static Task RunAsync<TContext>(this IObservable<TContext?> source, Func<TContext?, CancellationToken, Task> onNext, CancellationToken ct = default);
    public static Task RunAsync<TContext>(this IObservable<TContext?> source, Func<TContext?, Task> onNext, CancellationToken ct = default);
}
```

## `Spectre.Console.Rx.Recorder`

A console recorder used to record output from a console.

```csharp
public class Recorder : IAnsiConsole, IDisposable
{
    public IAnsiConsoleCursor Cursor { get; }
    public IAnsiConsoleInput Input { get; }
    public IExclusivityMode ExclusivityMode { get; }
    public Profile Profile { get; }
    public Recorder(IAnsiConsole console);
    public RenderPipeline Pipeline { get; }
    public string Export(IAnsiConsoleEncoder encoder);
    public void Clear(bool home);
    public void Dispose();
    public void Write(IRenderable renderable);
    public void WriteAnsi(Action<AnsiWriter> action);
}
```

## `Spectre.Console.Rx.RecorderExtensions`

Contains extension methods for Recorder.

```csharp
public static class RecorderExtensions
{
    public static string ExportHtml(this Recorder recorder);
    public static string ExportText(this Recorder recorder);
}
```

## `Spectre.Console.Rx.Region`

Represents a region.

```csharp
public struct Region
{
    public Region(int x, int y, int width, int height);
    public int Height { get; }
    public int Width { get; }
    public int X { get; }
    public int Y { get; }
}
```

## `Spectre.Console.Rx.RemainingTimeColumn`

A column showing the remaining time of a task. Displays "**:**:**" if the task is indeterminate or the remaining time is greater than 99 hours.

```csharp
public sealed class RemainingTimeColumn : ProgressColumn
{
    protected internal override bool NoWrap { get; }
    public RemainingTimeColumn();
    public Style Style { get; set; }
    public override IRenderable Render(RenderOptions options, ProgressTask task, TimeSpan deltaTime);
    public override int? GetColumnWidth(RenderOptions options);
}
```

## `Spectre.Console.Rx.RemainingTimeColumnExtensions`

Contains extension methods for RemainingTimeColumn.

```csharp
public static class RemainingTimeColumnExtensions
{
    public static RemainingTimeColumn Style(this RemainingTimeColumn column, Style style);
}
```

## `Spectre.Console.Rx.Rendering.Ascii2TableBorder`

Represents another old school ASCII border.

```csharp
public sealed class Ascii2TableBorder : TableBorder
{
    public Ascii2TableBorder();
    public override string GetPart(TableBorderPart part);
}
```

## `Spectre.Console.Rx.Rendering.AsciiBoxBorder`

Represents an old school ASCII border.

```csharp
public sealed class AsciiBoxBorder : BoxBorder
{
    public AsciiBoxBorder();
    public override string GetPart(BoxBorderPart part);
}
```

## `Spectre.Console.Rx.Rendering.AsciiDoubleHeadTableBorder`

Represents an old school ASCII border with a double header border.

```csharp
public sealed class AsciiDoubleHeadTableBorder : TableBorder
{
    public AsciiDoubleHeadTableBorder();
    public override string GetPart(TableBorderPart part);
}
```

## `Spectre.Console.Rx.Rendering.AsciiTableBorder`

Represents an old school ASCII border.

```csharp
public sealed class AsciiTableBorder : TableBorder
{
    public AsciiTableBorder();
    public override string GetPart(TableBorderPart part);
}
```

## `Spectre.Console.Rx.Rendering.AsciiTreeGuide`

An ASCII tree guide.

```csharp
public sealed class AsciiTreeGuide : TreeGuide
{
    public AsciiTreeGuide();
    public override string GetPart(TreeGuidePart part);
}
```

## `Spectre.Console.Rx.Rendering.BeveledBoxBorder`

Represents a beveled border using thin block edges and diagonal corners.

```csharp
public sealed class BeveledBoxBorder : BoxBorder
{
    public BeveledBoxBorder();
    public override BoxBorder? SafeBorder { get; }
    public override string GetPart(BoxBorderPart part);
}
```

## `Spectre.Console.Rx.Rendering.BoldLineTreeGuide`

A tree guide made up of bold lines.

```csharp
public sealed class BoldLineTreeGuide : TreeGuide
{
    public BoldLineTreeGuide();
    public override TreeGuide? SafeTreeGuide { get; }
    public override string GetPart(TreeGuidePart part);
}
```

## `Spectre.Console.Rx.Rendering.BoxBorderPart`

Represents the different parts of a box border.

```csharp
public enum BoxBorderPart
{
    Bottom = 6,
    BottomLeft = 5,
    BottomRight = 7,
    Left = 3,
    Right = 4,
    Top = 1,
    TopLeft = 0,
    TopRight = 2,
}
```

## `Spectre.Console.Rx.Rendering.DashedBoxBorder`

Represents a dashed border with square corners.

```csharp
public sealed class DashedBoxBorder : BoxBorder
{
    public DashedBoxBorder();
    public override BoxBorder? SafeBorder { get; }
    public override string GetPart(BoxBorderPart part);
}
```

## `Spectre.Console.Rx.Rendering.DashedWideBoxBorder`

Represents a wide-dashed border with square corners.

```csharp
public sealed class DashedWideBoxBorder : BoxBorder
{
    public DashedWideBoxBorder();
    public override BoxBorder? SafeBorder { get; }
    public override string GetPart(BoxBorderPart part);
}
```

## `Spectre.Console.Rx.Rendering.DottedBoxBorder`

Represents a dotted border with square corners.

```csharp
public sealed class DottedBoxBorder : BoxBorder
{
    public DottedBoxBorder();
    public override BoxBorder? SafeBorder { get; }
    public override string GetPart(BoxBorderPart part);
}
```

## `Spectre.Console.Rx.Rendering.DoubleBoxBorder`

Represents a double border.

```csharp
public sealed class DoubleBoxBorder : BoxBorder
{
    public DoubleBoxBorder();
    public override string GetPart(BoxBorderPart part);
}
```

## `Spectre.Console.Rx.Rendering.DoubleEdgeTableBorder`

Represents a border with a double edge.

```csharp
public sealed class DoubleEdgeTableBorder : TableBorder
{
    public DoubleEdgeTableBorder();
    public override string GetPart(TableBorderPart part);
}
```

## `Spectre.Console.Rx.Rendering.DoubleHorizontalBoxBorder`

Represents a border with double horizontal edges and single vertical edges.

```csharp
public sealed class DoubleHorizontalBoxBorder : BoxBorder
{
    public DoubleHorizontalBoxBorder();
    public override BoxBorder? SafeBorder { get; }
    public override string GetPart(BoxBorderPart part);
}
```

## `Spectre.Console.Rx.Rendering.DoubleLineTreeGuide`

A tree guide made up of double lines.

```csharp
public sealed class DoubleLineTreeGuide : TreeGuide
{
    public DoubleLineTreeGuide();
    public override TreeGuide? SafeTreeGuide { get; }
    public override string GetPart(TreeGuidePart part);
}
```

## `Spectre.Console.Rx.Rendering.DoubleTableBorder`

Represents a double border.

```csharp
public sealed class DoubleTableBorder : TableBorder
{
    public DoubleTableBorder();
    public override string GetPart(TableBorderPart part);
}
```

## `Spectre.Console.Rx.Rendering.DoubleVerticalBoxBorder`

Represents a border with double vertical edges and single horizontal edges.

```csharp
public sealed class DoubleVerticalBoxBorder : BoxBorder
{
    public DoubleVerticalBoxBorder();
    public override BoxBorder? SafeBorder { get; }
    public override string GetPart(BoxBorderPart part);
}
```

## `Spectre.Console.Rx.Rendering.HeavyBoxBorder`

Represents a heavy border.

```csharp
public sealed class HeavyBoxBorder : BoxBorder
{
    public HeavyBoxBorder();
    public override BoxBorder? SafeBorder { get; }
    public override string GetPart(BoxBorderPart part);
}
```

## `Spectre.Console.Rx.Rendering.HeavyDashedBoxBorder`

Represents a heavy dashed border.

```csharp
public sealed class HeavyDashedBoxBorder : BoxBorder
{
    public HeavyDashedBoxBorder();
    public override BoxBorder? SafeBorder { get; }
    public override string GetPart(BoxBorderPart part);
}
```

## `Spectre.Console.Rx.Rendering.HeavyDashedWideBoxBorder`

Represents a heavy wide-dashed border.

```csharp
public sealed class HeavyDashedWideBoxBorder : BoxBorder
{
    public HeavyDashedWideBoxBorder();
    public override BoxBorder? SafeBorder { get; }
    public override string GetPart(BoxBorderPart part);
}
```

## `Spectre.Console.Rx.Rendering.HeavyDottedBoxBorder`

Represents a heavy dotted border.

```csharp
public sealed class HeavyDottedBoxBorder : BoxBorder
{
    public HeavyDottedBoxBorder();
    public override BoxBorder? SafeBorder { get; }
    public override string GetPart(BoxBorderPart part);
}
```

## `Spectre.Console.Rx.Rendering.HeavyEdgeTableBorder`

Represents a border with a heavy edge.

```csharp
public sealed class HeavyEdgeTableBorder : TableBorder
{
    public HeavyEdgeTableBorder();
    public override TableBorder? SafeBorder { get; }
    public override string GetPart(TableBorderPart part);
}
```

## `Spectre.Console.Rx.Rendering.HeavyHeadTableBorder`

Represents a border with a heavy header.

```csharp
public sealed class HeavyHeadTableBorder : TableBorder
{
    public HeavyHeadTableBorder();
    public override TableBorder? SafeBorder { get; }
    public override string GetPart(TableBorderPart part);
}
```

## `Spectre.Console.Rx.Rendering.HeavyHorizontalBoxBorder`

Represents a border with heavy horizontal edges and light vertical edges.

```csharp
public sealed class HeavyHorizontalBoxBorder : BoxBorder
{
    public HeavyHorizontalBoxBorder();
    public override BoxBorder? SafeBorder { get; }
    public override string GetPart(BoxBorderPart part);
}
```

## `Spectre.Console.Rx.Rendering.HeavyTableBorder`

Represents a heavy border.

```csharp
public sealed class HeavyTableBorder : TableBorder
{
    public HeavyTableBorder();
    public override TableBorder? SafeBorder { get; }
    public override string GetPart(TableBorderPart part);
}
```

## `Spectre.Console.Rx.Rendering.HeavyVerticalBoxBorder`

Represents a border with heavy vertical edges and light horizontal edges.

```csharp
public sealed class HeavyVerticalBoxBorder : BoxBorder
{
    public HeavyVerticalBoxBorder();
    public override BoxBorder? SafeBorder { get; }
    public override string GetPart(BoxBorderPart part);
}
```

## `Spectre.Console.Rx.Rendering.HorizontalTableBorder`

Represents a horizontal border.

```csharp
public sealed class HorizontalTableBorder : TableBorder
{
    public HorizontalTableBorder();
    public override string GetPart(TableBorderPart part);
}
```

## `Spectre.Console.Rx.Rendering.IAnsiConsoleEncoder`

Represents a console encoder that can encode recorded segments into a string.

```csharp
public interface IAnsiConsoleEncoder
{
    public string Encode(IAnsiConsole console, IEnumerable<IRenderable> renderable);
}
```

## `Spectre.Console.Rx.Rendering.IHasDirtyState`

Represents something that can be dirty.

```csharp
public interface IHasDirtyState
{
    public bool IsDirty { get; }
}
```

## `Spectre.Console.Rx.Rendering.IRenderHook`

Represents a render hook.

```csharp
public interface IRenderHook
{
    public IEnumerable<IRenderable> Process(RenderOptions options, IEnumerable<IRenderable> renderables);
}
```

## `Spectre.Console.Rx.Rendering.IRenderable`

Represents something that can be rendered to the console.

```csharp
public interface IRenderable
{
    public IEnumerable<Segment> Render(RenderOptions options, int maxWidth);
    public Measurement Measure(RenderOptions options, int maxWidth);
}
```

## `Spectre.Console.Rx.Rendering.JustInTimeRenderable`

Represents something renderable that's reconstructed when its state change in any way.

```csharp
public abstract class JustInTimeRenderable : Renderable
{
    protected JustInTimeRenderable();
    protected abstract IRenderable Build();
    protected override IEnumerable<Segment> Render(RenderOptions context, int width);
    protected override Measurement Measure(RenderOptions context, int maxWidth);
    protected virtual bool HasDirtyChildren();
    protected void MarkAsDirty();
    protected void MarkAsDirty(Action action);
}
```

## `Spectre.Console.Rx.Rendering.LineTreeGuide`

A tree guide made up of lines.

```csharp
public sealed class LineTreeGuide : TreeGuide
{
    public LineTreeGuide();
    public override string GetPart(TreeGuidePart part);
}
```

## `Spectre.Console.Rx.Rendering.MarkdownTableBorder`

Represents a Markdown border.

```csharp
public sealed class MarkdownTableBorder : TableBorder
{
    public MarkdownTableBorder();
    public override bool SupportsRowSeparator { get; }
    public override string GetColumnRow(TablePart part, IReadOnlyList<int> widths, IReadOnlyList<IColumn> columns);
    public override string GetPart(TableBorderPart part);
}
```

## `Spectre.Console.Rx.Rendering.McGuganHorizontalBoxBorder`

Represents the horizontal variant of the McGugan border, which draws thin block edges inside the content's bounds. Named after Will McGugan.

```csharp
public sealed class McGuganHorizontalBoxBorder : BoxBorder
{
    public McGuganHorizontalBoxBorder();
    public override BoxBorder? SafeBorder { get; }
    public override string GetPart(BoxBorderPart part);
}
```

## `Spectre.Console.Rx.Rendering.McGuganVerticalBoxBorder`

Represents the vertical variant of the McGugan border, which draws thin block edges inside the content's bounds. Named after Will McGugan.

```csharp
public sealed class McGuganVerticalBoxBorder : BoxBorder
{
    public McGuganVerticalBoxBorder();
    public override BoxBorder? SafeBorder { get; }
    public override string GetPart(BoxBorderPart part);
}
```

## `Spectre.Console.Rx.Rendering.Measurement`

Represents a measurement.

```csharp
public struct Measurement : IEquatable<Measurement>
{
    public Measurement(int min, int max);
    public bool Equals(Measurement other);
    public int Max { get; }
    public int Min { get; }
    public override bool Equals(object? obj);
    public override int GetHashCode();
    public static bool operator ==(Measurement left, Measurement right);
    public static bool operator !=(Measurement left, Measurement right);
}
```

## `Spectre.Console.Rx.Rendering.MinimalDoubleHeadTableBorder`

Represents a minimal border with a double header border.

```csharp
public sealed class MinimalDoubleHeadTableBorder : TableBorder
{
    public MinimalDoubleHeadTableBorder();
    public override string GetPart(TableBorderPart part);
}
```

## `Spectre.Console.Rx.Rendering.MinimalHeavyHeadTableBorder`

Represents a minimal border with a heavy header.

```csharp
public sealed class MinimalHeavyHeadTableBorder : TableBorder
{
    public MinimalHeavyHeadTableBorder();
    public override TableBorder? SafeBorder { get; }
    public override string GetPart(TableBorderPart part);
}
```

## `Spectre.Console.Rx.Rendering.MinimalTableBorder`

Represents a minimal border.

```csharp
public sealed class MinimalTableBorder : TableBorder
{
    public MinimalTableBorder();
    public override string GetPart(TableBorderPart part);
}
```

## `Spectre.Console.Rx.Rendering.MinimalistTableBorder`

Represents a minimalist border.

```csharp
public sealed class MinimalistTableBorder : TableBorder
{
    public MinimalistTableBorder();
    public override bool SupportsRowSeparator { get; }
    public override bool UsePadding { get; }
    public override string GetColumnRow(TablePart part, IReadOnlyList<int> widths, IReadOnlyList<IColumn> columns);
    public override string GetPart(TableBorderPart part);
}
```

## `Spectre.Console.Rx.Rendering.NearBoxBorder`

Represents a "near" border that hugs the content using thin block elements, drawn on the inside edges with empty corners.

```csharp
public sealed class NearBoxBorder : BoxBorder
{
    public NearBoxBorder();
    public override BoxBorder? SafeBorder { get; }
    public override string GetPart(BoxBorderPart part);
}
```

## `Spectre.Console.Rx.Rendering.NoBoxBorder`

Represents an invisible border.

```csharp
public sealed class NoBoxBorder : BoxBorder
{
    public NoBoxBorder();
    public override string GetPart(BoxBorderPart part);
}
```

## `Spectre.Console.Rx.Rendering.NoTableBorder`

Represents an invisible border.

```csharp
public sealed class NoTableBorder : TableBorder
{
    public NoTableBorder();
    public override bool SupportsRowSeparator { get; }
    public override bool Visible { get; }
    public override string GetPart(TableBorderPart part);
}
```

## `Spectre.Console.Rx.Rendering.RenderHookScope`

Represents a render hook scope.

```csharp
public sealed class RenderHookScope : IDisposable
{
    public RenderHookScope(IAnsiConsole console, IRenderHook hook);
    public void Dispose();
}
```

## `Spectre.Console.Rx.Rendering.RenderOptions`

Represents render options.

```csharp
public class RenderOptions : IEquatable<RenderOptions>
{
    protected RenderOptions(RenderOptions original);
    protected virtual Type EqualityContract { get; }
    protected virtual bool PrintMembers(StringBuilder builder);
    public ColorSystem ColorSystem { get; }
    public IReadOnlyCapabilities Capabilities { get; init; }
    public Justify? Justification { get; init; }
    public RenderOptions(IReadOnlyCapabilities Capabilities, Size ConsoleSize);
    public Size ConsoleSize { get; init; }
    public bool Ansi { get; }
    public bool Unicode { get; }
    public int? Height { get; init; }
    public override bool Equals(object? obj);
    public override int GetHashCode();
    public override string ToString();
    public static RenderOptions Create(IAnsiConsole console, IReadOnlyCapabilities? capabilities = null);
    public static bool operator ==(RenderOptions? left, RenderOptions? right);
    public static bool operator !=(RenderOptions? left, RenderOptions? right);
    public virtual RenderOptions <Clone>$();
    public virtual bool Equals(RenderOptions? other);
    public void Deconstruct(out IReadOnlyCapabilities Capabilities, out Size ConsoleSize);
}
```

## `Spectre.Console.Rx.Rendering.RenderPipeline`

Represents the render pipeline.

```csharp
public sealed class RenderPipeline
{
    public IEnumerable<IRenderable> Process(RenderOptions options, IEnumerable<IRenderable> renderables);
    public RenderPipeline();
    public void Attach(IRenderHook hook);
    public void Detach(IRenderHook hook);
}
```

## `Spectre.Console.Rx.Rendering.Renderable`

Base class for a renderable object implementing IRenderable.

```csharp
public abstract class Renderable : IRenderable
{
    protected Renderable();
    protected abstract IEnumerable<Segment> Render(RenderOptions options, int maxWidth);
    protected virtual Measurement Measure(RenderOptions options, int maxWidth);
}
```

## `Spectre.Console.Rx.Rendering.RenderableExtensions`

Contains extension methods for IRenderable.

```csharp
public static class RenderableExtensions
{
    public static IEnumerable<Segment> GetSegments(this IRenderable renderable, IAnsiConsole console);
}
```

## `Spectre.Console.Rx.Rendering.RoundedBoxBorder`

Represents a rounded border.

```csharp
public sealed class RoundedBoxBorder : BoxBorder
{
    public RoundedBoxBorder();
    public override BoxBorder? SafeBorder { get; }
    public override string GetPart(BoxBorderPart part);
}
```

## `Spectre.Console.Rx.Rendering.RoundedDashedBoxBorder`

Represents a dashed border with rounded corners.

```csharp
public sealed class RoundedDashedBoxBorder : BoxBorder
{
    public RoundedDashedBoxBorder();
    public override BoxBorder? SafeBorder { get; }
    public override string GetPart(BoxBorderPart part);
}
```

## `Spectre.Console.Rx.Rendering.RoundedDashedWideBoxBorder`

Represents a wide-dashed border with rounded corners.

```csharp
public sealed class RoundedDashedWideBoxBorder : BoxBorder
{
    public RoundedDashedWideBoxBorder();
    public override BoxBorder? SafeBorder { get; }
    public override string GetPart(BoxBorderPart part);
}
```

## `Spectre.Console.Rx.Rendering.RoundedDottedBoxBorder`

Represents a dotted border with rounded corners.

```csharp
public sealed class RoundedDottedBoxBorder : BoxBorder
{
    public RoundedDottedBoxBorder();
    public override BoxBorder? SafeBorder { get; }
    public override string GetPart(BoxBorderPart part);
}
```

## `Spectre.Console.Rx.Rendering.RoundedTableBorder`

Represents a rounded border.

```csharp
public sealed class RoundedTableBorder : TableBorder
{
    public RoundedTableBorder();
    public override TableBorder? SafeBorder { get; }
    public override string GetPart(TableBorderPart part);
}
```

## `Spectre.Console.Rx.Rendering.Segment`

Represents a renderable segment.

```csharp
public class Segment
{
    public Link? Link { get; }
    public Segment Clone();
    public Segment StripLineEndings();
    public Segment(string text);
    public Segment(string text, Style style, Link? link = null);
    public Style Style { get; }
    public ValueTuple<Segment, Segment?> Split(int offset);
    public bool IsControlCode { get; }
    public bool IsLineBreak { get; }
    public bool IsWhiteSpace { get; }
    public int CellCount();
    public static List<Segment> SplitOverflow(Segment segment, Overflow? overflow, int maxWidth);
    public static List<Segment> Truncate(IEnumerable<Segment> segments, int maxWidth);
    public static List<SegmentLine> SplitLines(IEnumerable<Segment> segments);
    public static List<SegmentLine> SplitLines(IEnumerable<Segment> segments, int maxWidth, int? height = default);
    public static Segment Control(string control);
    public static Segment Empty { get; }
    public static Segment LineBreak { get; }
    public static Segment Padding(int size);
    public static Segment? Truncate(Segment? segment, int maxWidth);
    public static int CellCount(IEnumerable<Segment> segments);
    public string Text { get; }
}
```

## `Spectre.Console.Rx.Rendering.SegmentLine`

Represents a collection of segments.

```csharp
public sealed class SegmentLine : List<Segment>
{
    public SegmentLine();
    public SegmentLine(IEnumerable<Segment> segments);
    public int CellCount();
    public int Length { get; }
    public void Prepend(Segment segment);
}
```

## `Spectre.Console.Rx.Rendering.SegmentLineEnumerator`

An enumerator for SegmentLine collections.

```csharp
public sealed class SegmentLineEnumerator : IEnumerable<Segment>
{
    public IEnumerator<Segment> GetEnumerator();
    public SegmentLineEnumerator(IEnumerable<SegmentLine> lines);
}
```

## `Spectre.Console.Rx.Rendering.SegmentLineIterator`

An iterator for SegmentLine collections.

```csharp
public sealed class SegmentLineIterator : IEnumerator<Segment>
{
    public Segment Current { get; }
    public SegmentLineIterator(IEnumerable<SegmentLine> lines);
    public bool MoveNext();
    public void Dispose();
    public void Reset();
}
```

## `Spectre.Console.Rx.Rendering.SimpleHeavyTableBorder`

Represents a simple border with heavy lines.

```csharp
public sealed class SimpleHeavyTableBorder : TableBorder
{
    public SimpleHeavyTableBorder();
    public override TableBorder? SafeBorder { get; }
    public override string GetPart(TableBorderPart part);
}
```

## `Spectre.Console.Rx.Rendering.SimpleTableBorder`

Represents a simple border.

```csharp
public sealed class SimpleTableBorder : TableBorder
{
    public SimpleTableBorder();
    public override string GetPart(TableBorderPart part);
}
```

## `Spectre.Console.Rx.Rendering.SquareBoxBorder`

Represents a square border.

```csharp
public sealed class SquareBoxBorder : BoxBorder
{
    public SquareBoxBorder();
    public override string GetPart(BoxBorderPart part);
}
```

## `Spectre.Console.Rx.Rendering.SquareTableBorder`

Represents a square border.

```csharp
public sealed class SquareTableBorder : TableBorder
{
    public SquareTableBorder();
    public override string GetPart(TableBorderPart part);
}
```

## `Spectre.Console.Rx.Rendering.TableBorderPart`

Represents the different parts of a table border.

```csharp
public enum TableBorderPart
{
    CellLeft = 15,
    CellRight = 17,
    CellSeparator = 16,
    FooterBottom = 19,
    FooterBottomLeft = 18,
    FooterBottomRight = 21,
    FooterBottomSeparator = 20,
    FooterTop = 12,
    FooterTopLeft = 11,
    FooterTopRight = 14,
    FooterTopSeparator = 13,
    HeaderBottom = 8,
    HeaderBottomLeft = 7,
    HeaderBottomRight = 10,
    HeaderBottomSeparator = 9,
    HeaderLeft = 4,
    HeaderRight = 6,
    HeaderSeparator = 5,
    HeaderTop = 1,
    HeaderTopLeft = 0,
    HeaderTopRight = 3,
    HeaderTopSeparator = 2,
    RowCenter = 23,
    RowLeft = 22,
    RowRight = 25,
    RowSeparator = 24,
}
```

## `Spectre.Console.Rx.Rendering.TablePart`

Represents different parts of a table.

```csharp
public enum TablePart
{
    Bottom = 4,
    FooterSeparator = 3,
    HeaderSeparator = 1,
    RowSeparator = 2,
    Top = 0,
}
```

## `Spectre.Console.Rx.Rendering.TreeGuidePart`

Defines the different rendering parts of a Tree.

```csharp
public enum TreeGuidePart
{
    Continue = 1,
    End = 3,
    Fork = 2,
    Space = 0,
}
```

## `Spectre.Console.Rx.Rows`

Renders things in rows.

```csharp
public sealed class Rows : IExpandable, Renderable
{
    protected override IEnumerable<Segment> Render(RenderOptions options, int maxWidth);
    protected override Measurement Measure(RenderOptions options, int maxWidth);
    public Rows(IEnumerable<IRenderable> children);
    public Rows(params IRenderable[] items);
    public bool Expand { get; set; }
}
```

## `Spectre.Console.Rx.Rule`

A renderable horizontal rule.

```csharp
public sealed class Rule : IHasBoxBorder, IHasJustification, Renderable
{
    protected override IEnumerable<Segment> Render(RenderOptions options, int maxWidth);
    public BoxBorder Border { get; set; }
    public Justify? Justification { get; set; }
    public Rule();
    public Rule(string title);
    public Style? Style { get; set; }
    public string? Title { get; set; }
}
```

## `Spectre.Console.Rx.RuleExtensions`

Contains extension methods for RuleExtensions.

```csharp
public static class RuleExtensions
{
    public static Rule RuleStyle(this Rule rule, Style style);
    public static Rule RuleTitle(this Rule rule, string title);
}
```

## `Spectre.Console.Rx.SelectionMode`

Represents how selections are made in a hierarchical prompt.

```csharp
public enum SelectionMode
{
    Independent = 1,
    Leaf = 0,
}
```

## `Spectre.Console.Rx.SelectionPrompt<T>`

Represents a single list prompt.

```csharp
public sealed class SelectionPrompt<T> : IListPromptStrategy<T>, IPrompt<T>
{
    public Func<T, string>? Converter { get; set; }
    public Func<T>? CancelResult { get; set; }
    public ISelectionItem<T> AddChoice(T item);
    public SelectionMode Mode { get; set; }
    public SelectionPrompt(IEqualityComparer<T>? comparer = null);
    public Style? DisabledStyle { get; set; }
    public Style? HighlightStyle { get; set; }
    public Style? SearchHighlightStyle { get; set; }
    public T Show(IAnsiConsole console);
    public T? DefaultValue { get; set; }
    public Task<T> ShowAsync(IAnsiConsole console, CancellationToken cancellationToken);
    public bool SearchEnabled { get; set; }
    public bool WrapAround { get; set; }
    public int PageSize { get; set; }
    public string? MoreChoicesText { get; set; }
    public string? SearchPlaceholderText { get; set; }
    public string? Title { get; set; }
}
```

## `Spectre.Console.Rx.SelectionPromptExtensions`

Contains extension methods for SelectionPrompt.

```csharp
public static class SelectionPromptExtensions
{
    public static SelectionPrompt<T> AddCancelResult<T>(this SelectionPrompt<T> obj, Func<T> cancelResultFunc);
    public static SelectionPrompt<T> AddCancelResult<T>(this SelectionPrompt<T> obj, T cancelResult);
    public static SelectionPrompt<T> AddChoiceGroup<T>(this SelectionPrompt<T> obj, T group, IEnumerable<T> choices);
    public static SelectionPrompt<T> AddChoiceGroup<T>(this SelectionPrompt<T> obj, T group, params T[] choices);
    public static SelectionPrompt<T> AddChoices<T>(this SelectionPrompt<T> obj, IEnumerable<T> choices);
    public static SelectionPrompt<T> AddChoices<T>(this SelectionPrompt<T> obj, params T[] choices);
    public static SelectionPrompt<T> DefaultValue<T>(this SelectionPrompt<T> obj, T? defaultValue);
    public static SelectionPrompt<T> DisableSearch<T>(this SelectionPrompt<T> obj);
    public static SelectionPrompt<T> EnableSearch<T>(this SelectionPrompt<T> obj);
    public static SelectionPrompt<T> HighlightStyle<T>(this SelectionPrompt<T> obj, Style highlightStyle);
    public static SelectionPrompt<T> Mode<T>(this SelectionPrompt<T> obj, SelectionMode mode);
    public static SelectionPrompt<T> MoreChoicesText<T>(this SelectionPrompt<T> obj, string? text);
    public static SelectionPrompt<T> PageSize<T>(this SelectionPrompt<T> obj, int pageSize);
    public static SelectionPrompt<T> SearchPlaceholderText<T>(this SelectionPrompt<T> obj, string? text);
    public static SelectionPrompt<T> Title<T>(this SelectionPrompt<T> obj, string? title);
    public static SelectionPrompt<T> UseConverter<T>(this SelectionPrompt<T> obj, Func<T, string>? displaySelector);
    public static SelectionPrompt<T> WrapAround<T>(this SelectionPrompt<T> obj, bool shouldWrap = true);
}
```

## `Spectre.Console.Rx.Size`

Represents a size.

```csharp
public struct Size
{
    public Size(int width, int height);
    public int Height { get; }
    public int Width { get; }
}
```

## `Spectre.Console.Rx.SpectreConsoleScheduler`

SpectreConsoleScheduler.

```csharp
public class SpectreConsoleScheduler : ISpectreConsoleScheduler, IThreadAffineSequencer
{
    protected virtual void Dispose(bool disposing);
    public DateTimeOffset Now { get; }
    public IDisposable Schedule<TState>(TState? state, DateTimeOffset dueTime, Func<ISequencer, TState?, IDisposable> action);
    public IDisposable Schedule<TState>(TState? state, Func<ISequencer, TState?, IDisposable> action);
    public IDisposable Schedule<TState>(TState? state, TimeSpan dueTime, Func<ISequencer, TState?, IDisposable> action);
    public IStopwatch StartStopwatch();
    public SpectreConsoleScheduler();
    public SynchronizationContext SynchronizationContext { get; }
    public Task Sleep(TimeSpan delay, CancellationToken cancellationToken = default);
    public bool CheckAccess();
    public bool IsRunning { get; }
    public int ThreadId { get; }
    public long Timestamp { get; }
    public object? GetService(Type serviceType);
    public static ISpectreConsoleScheduler Instance { get; }
    public void Dispose();
    public void Schedule(IWorkItem item);
    public void Schedule(IWorkItem item, long dueTimestamp);
    public void Start();
    public void Stop();
}
```

## `Spectre.Console.Rx.Spinner`

Represents a spinner used in a SpinnerColumn.

```csharp
public abstract class Spinner
{
    protected Spinner();
    public abstract IReadOnlyList<string> Frames { get; }
    public abstract TimeSpan Interval { get; }
    public abstract bool IsUnicode { get; }
}
```

## `Spectre.Console.Rx.Spinner.Known`

Contains well-known spinners.

```csharp
public static class Spinner.Known
{
    public static Spinner Aesthetic { get; }
    public static Spinner Arc { get; }
    public static Spinner Arrow { get; }
    public static Spinner Arrow2 { get; }
    public static Spinner Arrow3 { get; }
    public static Spinner Ascii { get; }
    public static Spinner Balloon { get; }
    public static Spinner Balloon2 { get; }
    public static Spinner BetaWave { get; }
    public static Spinner Binary { get; }
    public static Spinner BluePulse { get; }
    public static Spinner Bounce { get; }
    public static Spinner BouncingBall { get; }
    public static Spinner BouncingBar { get; }
    public static Spinner BoxBounce { get; }
    public static Spinner BoxBounce2 { get; }
    public static Spinner Christmas { get; }
    public static Spinner Circle { get; }
    public static Spinner CircleHalves { get; }
    public static Spinner CircleQuarters { get; }
    public static Spinner Clock { get; }
    public static Spinner Default { get; }
    public static Spinner Dots { get; }
    public static Spinner Dots10 { get; }
    public static Spinner Dots11 { get; }
    public static Spinner Dots12 { get; }
    public static Spinner Dots13 { get; }
    public static Spinner Dots14 { get; }
    public static Spinner Dots2 { get; }
    public static Spinner Dots3 { get; }
    public static Spinner Dots4 { get; }
    public static Spinner Dots5 { get; }
    public static Spinner Dots6 { get; }
    public static Spinner Dots7 { get; }
    public static Spinner Dots8 { get; }
    public static Spinner Dots8Bit { get; }
    public static Spinner Dots9 { get; }
    public static Spinner DotsCircle { get; }
    public static Spinner Dqpb { get; }
    public static Spinner DwarfFortress { get; }
    public static Spinner Earth { get; }
    public static Spinner FingerDance { get; }
    public static Spinner FistBump { get; }
    public static Spinner Flip { get; }
    public static Spinner Grenade { get; }
    public static Spinner GrowHorizontal { get; }
    public static Spinner GrowVertical { get; }
    public static Spinner Hamburger { get; }
    public static Spinner Hearts { get; }
    public static Spinner Layer { get; }
    public static Spinner Line { get; }
    public static Spinner Line2 { get; }
    public static Spinner Material { get; }
    public static Spinner Mindblown { get; }
    public static Spinner Monkey { get; }
    public static Spinner Moon { get; }
    public static Spinner Noise { get; }
    public static Spinner OrangeBluePulse { get; }
    public static Spinner OrangePulse { get; }
    public static Spinner Pipe { get; }
    public static Spinner Point { get; }
    public static Spinner Pong { get; }
    public static Spinner Runner { get; }
    public static Spinner Sand { get; }
    public static Spinner Shark { get; }
    public static Spinner SimpleDots { get; }
    public static Spinner SimpleDotsScrolling { get; }
    public static Spinner Smiley { get; }
    public static Spinner SoccerHeader { get; }
    public static Spinner Speaker { get; }
    public static Spinner SquareCorners { get; }
    public static Spinner Squish { get; }
    public static Spinner Star { get; }
    public static Spinner Star2 { get; }
    public static Spinner TimeTravel { get; }
    public static Spinner Toggle { get; }
    public static Spinner Toggle10 { get; }
    public static Spinner Toggle11 { get; }
    public static Spinner Toggle12 { get; }
    public static Spinner Toggle13 { get; }
    public static Spinner Toggle2 { get; }
    public static Spinner Toggle3 { get; }
    public static Spinner Toggle4 { get; }
    public static Spinner Toggle5 { get; }
    public static Spinner Toggle6 { get; }
    public static Spinner Toggle7 { get; }
    public static Spinner Toggle8 { get; }
    public static Spinner Toggle9 { get; }
    public static Spinner Triangle { get; }
    public static Spinner Weather { get; }
}
```

## `Spectre.Console.Rx.SpinnerColumn`

A column showing a spinner.

```csharp
public sealed class SpinnerColumn : ProgressColumn
{
    protected internal override bool NoWrap { get; }
    public Spinner Spinner { get; set; }
    public SpinnerColumn();
    public SpinnerColumn(Spinner spinner);
    public Style? CompletedStyle { get; set; }
    public Style? PendingStyle { get; set; }
    public Style? Style { get; set; }
    public override IRenderable Render(RenderOptions options, ProgressTask task, TimeSpan deltaTime);
    public override int? GetColumnWidth(RenderOptions options);
    public string? CompletedText { get; set; }
    public string? PendingText { get; set; }
}
```

## `Spectre.Console.Rx.SpinnerColumnExtensions`

Contains extension methods for SpinnerColumn.

```csharp
public static class SpinnerColumnExtensions
{
    public static SpinnerColumn CompletedStyle(this SpinnerColumn column, Style? style);
    public static SpinnerColumn CompletedText(this SpinnerColumn column, string? text);
    public static SpinnerColumn Style(this SpinnerColumn column, Style? style);
}
```

## `Spectre.Console.Rx.SpinnerExtensions`

Provides extension methods for running tasks with a spinner animation.

```csharp
public static class SpinnerExtensions
{
    public static Task Spinner(this Task task, Spinner? spinner = null, Style? style = default, IAnsiConsole? ansiConsole = null);
    public static Task<T> Spinner<T>(this Task<T> task, Spinner? spinner = null, Style? style = default, IAnsiConsole? ansiConsole = null);
}
```

## `Spectre.Console.Rx.Status`

Represents a status display.

```csharp
public sealed class Status
{
    public Spinner? Spinner { get; set; }
    public Status(IAnsiConsole console);
    public Style? SpinnerStyle { get; set; }
    public T? Start<T>(string status, Func<StatusContext, T?> func);
    public Task StartAsync(string status, Func<StatusContext, Task> action);
    public Task<T?> StartAsync<T>(string status, Func<StatusContext, Task<T?>> func);
    public bool AutoRefresh { get; set; }
    public void Start(string status, Action<StatusContext> action);
}
```

## `Spectre.Console.Rx.StatusContext`

Represents a context that can be used to interact with a Status.

```csharp
public sealed class StatusContext
{
    public Spinner Spinner { get; set; }
    public Style? SpinnerStyle { get; set; }
    public string Status { get; set; }
    public void Refresh();
}
```

## `Spectre.Console.Rx.StatusContextExtensions`

Contains extension methods for StatusContext.

```csharp
public static class StatusContextExtensions
{
    public static StatusContext Spinner(this StatusContext context, Spinner spinner);
    public static StatusContext SpinnerStyle(this StatusContext context, Style? style);
    public static StatusContext Status(this StatusContext context, string status);
}
```

## `Spectre.Console.Rx.StatusExtensions`

Contains extension methods for Status.

```csharp
public static class StatusExtensions
{
    public static Status AutoRefresh(this Status status, bool enabled);
    public static Status Spinner(this Status status, Spinner spinner);
    public static Status SpinnerStyle(this Status status, Style? style);
}
```

## `Spectre.Console.Rx.StringExtensions`

Contains extension methods for String.

```csharp
public static class StringExtensions
{
    public static int GetCellWidth(this string text);
    public static string Mask(this string value, char? mask);
}
```

## `Spectre.Console.Rx.Table`

A renderable table.

```csharp
public sealed class Table : IExpandable, IHasTableBorder, Renderable
{
    protected override IEnumerable<Segment> Render(RenderOptions options, int maxWidth);
    protected override Measurement Measure(RenderOptions options, int maxWidth);
    public IReadOnlyList<TableColumn> Columns { get; }
    public Style? BorderStyle { get; set; }
    public Table AddColumn(TableColumn column);
    public Table();
    public TableBorder Border { get; set; }
    public TableRowCollection Rows { get; }
    public TableTitle? Caption { get; set; }
    public TableTitle? Title { get; set; }
    public bool Expand { get; set; }
    public bool ShowFooters { get; set; }
    public bool ShowHeaders { get; set; }
    public bool ShowRowSeparators { get; set; }
    public bool UseSafeBorder { get; set; }
    public int? Width { get; set; }
}
```

## `Spectre.Console.Rx.TableBorder`

Represents a border.

```csharp
public abstract class TableBorder
{
    protected TableBorder();
    protected ValueTuple<string, string, string, string> GetTableParts(TablePart part);
    public abstract string GetPart(TableBorderPart part);
    public static TableBorder Ascii { get; }
    public static TableBorder Ascii2 { get; }
    public static TableBorder AsciiDoubleHead { get; }
    public static TableBorder Double { get; }
    public static TableBorder DoubleEdge { get; }
    public static TableBorder Heavy { get; }
    public static TableBorder HeavyEdge { get; }
    public static TableBorder HeavyHead { get; }
    public static TableBorder Horizontal { get; }
    public static TableBorder Markdown { get; }
    public static TableBorder Minimal { get; }
    public static TableBorder MinimalDoubleHead { get; }
    public static TableBorder MinimalHeavyHead { get; }
    public static TableBorder Minimalist { get; }
    public static TableBorder None { get; }
    public static TableBorder Rounded { get; }
    public static TableBorder Simple { get; }
    public static TableBorder SimpleHeavy { get; }
    public static TableBorder Square { get; }
    public virtual TableBorder? SafeBorder { get; }
    public virtual bool SupportsRowSeparator { get; }
    public virtual bool UsePadding { get; }
    public virtual bool Visible { get; }
    public virtual string GetColumnRow(TablePart part, IReadOnlyList<int> widths, IReadOnlyList<IColumn> columns);
}
```

## `Spectre.Console.Rx.TableBorderExtensions`

Contains extension methods for TableBorder.

```csharp
public static class TableBorderExtensions
{
    public static TableBorder GetSafeBorder(this TableBorder border, bool safe);
}
```

## `Spectre.Console.Rx.TableCell`

Represents a table cell that can span multiple columns.

```csharp
public sealed class TableCell : IRenderable
{
    public IRenderable Content { get; }
    public TableCell Span(int span);
    public TableCell(IRenderable content);
    public TableCell(string markup);
    public int ColumnSpan { get; set; }
    public static implicit operator TableCell(string markup);
}
```

## `Spectre.Console.Rx.TableColumn`

Represents a table column.

```csharp
public sealed class TableColumn : IColumn
{
    public IRenderable Header { get; set; }
    public IRenderable? Footer { get; set; }
    public Justify? Alignment { get; set; }
    public Padding? Padding { get; set; }
    public TableColumn(IRenderable header);
    public TableColumn(string header);
    public bool NoWrap { get; set; }
    public int? Width { get; set; }
}
```

## `Spectre.Console.Rx.TableColumnExtensions`

Contains extension methods for TableColumn.

```csharp
public static class TableColumnExtensions
{
    public static TableColumn Footer(this TableColumn column, IRenderable footer);
    public static TableColumn Footer(this TableColumn column, string footer);
    public static TableColumn Header(this TableColumn column, IRenderable header);
    public static TableColumn Header(this TableColumn column, string header);
}
```

## `Spectre.Console.Rx.TableExtensions`

Contains extension methods for Table.

```csharp
public static class TableExtensions
{
    public static Table AddColumn(this Table table, string column, Action<TableColumn>? configure = null);
    public static Table AddColumns(this Table table, params TableColumn[] columns);
    public static Table AddColumns(this Table table, params string[] columns);
    public static Table AddEmptyRow(this Table table);
    public static Table AddRow(this Table table, IEnumerable<IRenderable> columns);
    public static Table AddRow(this Table table, params IRenderable[] columns);
    public static Table AddRow(this Table table, params string[] columns);
    public static Table Caption(this Table table, TableTitle caption);
    public static Table Caption(this Table table, string text, Style? style = default);
    public static Table HideFooters(this Table table);
    public static Table HideHeaders(this Table table);
    public static Table HideRowSeparators(this Table table);
    public static Table InsertRow(this Table table, int index, IEnumerable<IRenderable> columns);
    public static Table InsertRow(this Table table, int index, params IRenderable[] columns);
    public static Table InsertRow(this Table table, int index, params string[] columns);
    public static Table RemoveRow(this Table table, int index);
    public static Table ShowFooters(this Table table);
    public static Table ShowHeaders(this Table table);
    public static Table ShowRowSeparators(this Table table);
    public static Table Title(this Table table, TableTitle title);
    public static Table Title(this Table table, string text, Style? style = default);
    public static Table UpdateCell(this Table table, int rowIndex, int columnIndex, IRenderable cellData);
    public static Table UpdateCell(this Table table, int rowIndex, int columnIndex, string cellData);
    public static Table Width(this Table table, int? width);
}
```

## `Spectre.Console.Rx.TableRow`

Represents a table row.

```csharp
public sealed class TableRow : IEnumerable<IRenderable>
{
    public IEnumerator<IRenderable> GetEnumerator();
    public IRenderable this[int index] { get; }
    public TableRow(IEnumerable<IRenderable> items);
    public int Count { get; }
}
```

## `Spectre.Console.Rx.TableRowCollection`

Represents a collection holding table rows.

```csharp
public sealed class TableRowCollection : IReadOnlyList<TableRow>
{
    public IEnumerator<TableRow> GetEnumerator();
    public int Add(IEnumerable<IRenderable> columns);
    public int Count { get; }
    public int Insert(int index, IEnumerable<IRenderable> columns);
    public void Clear();
    public void RemoveAt(int index);
    public void Update(int row, int column, IRenderable cellData);
}
```

## `Spectre.Console.Rx.TableTitle`

Represents a table title such as a heading or footnote.

```csharp
public sealed class TableTitle
{
    public Style? Style { get; set; }
    public TableTitle SetStyle(Style? style);
    public TableTitle SetStyle(string style);
    public TableTitle(string text, Style? style = default);
    public string Text { get; }
}
```

## `Spectre.Console.Rx.TaskDescriptionColumn`

A column showing the task description.

```csharp
public sealed class TaskDescriptionColumn : ProgressColumn
{
    protected internal override bool NoWrap { get; }
    public Justify Alignment { get; set; }
    public TaskDescriptionColumn();
    public bool Wrap { get; set; }
    public override IRenderable Render(RenderOptions options, ProgressTask task, TimeSpan deltaTime);
}
```

## `Spectre.Console.Rx.Text`

A renderable piece of text.

```csharp
public sealed class Text : IHasJustification, IOverflowable, Renderable
{
    protected override IEnumerable<Segment> Render(RenderOptions options, int maxWidth);
    protected override Measurement Measure(RenderOptions options, int maxWidth);
    public Justify? Justification { get; set; }
    public Overflow? Overflow { get; set; }
    public Text(string text, Style? style = default);
    public int Length { get; }
    public int Lines { get; }
    public static Text Empty { get; }
    public static Text NewLine { get; }
}
```

## `Spectre.Console.Rx.TextPath`

Representation of a file system path.

```csharp
public sealed class TextPath : IHasJustification, IRenderable
{
    public IEnumerable<Segment> Render(RenderOptions options, int maxWidth);
    public Justify? Justification { get; set; }
    public Measurement Measure(RenderOptions options, int maxWidth);
    public Style? LeafStyle { get; set; }
    public Style? RootStyle { get; set; }
    public Style? SeparatorStyle { get; set; }
    public Style? StemStyle { get; set; }
    public TextPath(string path);
}
```

## `Spectre.Console.Rx.TextPathExtensions`

Contains extension methods for TextPath.

```csharp
public static class TextPathExtensions
{
    public static TextPath LeafColor(this TextPath obj, Color color);
    public static TextPath LeafStyle(this TextPath obj, Style style);
    public static TextPath RootColor(this TextPath obj, Color color);
    public static TextPath RootStyle(this TextPath obj, Style style);
    public static TextPath SeparatorColor(this TextPath obj, Color color);
    public static TextPath SeparatorStyle(this TextPath obj, Style style);
    public static TextPath StemColor(this TextPath obj, Color color);
    public static TextPath StemStyle(this TextPath obj, Style style);
}
```

## `Spectre.Console.Rx.TextPrompt<T>`

Represents a prompt.

```csharp
public sealed class TextPrompt<T> : IHasCulture, IPrompt<T>
{
    public CultureInfo? Culture { get; set; }
    public Func<T?, ValidationResult>? Validator { get; set; }
    public Func<T?, string>? Converter { get; set; }
    public List<T?> Choices { get; }
    public Style? ChoicesStyle { get; set; }
    public Style? DefaultValueStyle { get; set; }
    public Style? PromptStyle { get; set; }
    public T? Show(IAnsiConsole console);
    public Task<T?> ShowAsync(IAnsiConsole console, CancellationToken cancellationToken);
    public TextPrompt(string prompt, StringComparer? comparer = null);
    public bool AllowEmpty { get; set; }
    public bool ClearOnFinish { get; set; }
    public bool EditableDefaultValue { get; set; }
    public bool IsSecret { get; set; }
    public bool ShowChoices { get; set; }
    public bool ShowDefaultValue { get; set; }
    public char? Mask { get; set; }
    public string InvalidChoiceMessage { get; set; }
    public string ValidationErrorMessage { get; set; }
}
```

## `Spectre.Console.Rx.TextPromptExtensions`

Contains extension methods for TextPrompt.

```csharp
public static class TextPromptExtensions
{
    public static TextPrompt<T?> AddChoice<T>(this TextPrompt<T?> obj, T? choice);
    public static TextPrompt<T?> AddChoices<T>(this TextPrompt<T?> obj, IEnumerable<T?> choices);
    public static TextPrompt<T?> AllowEmpty<T>(this TextPrompt<T?> obj);
    public static TextPrompt<T?> ChoicesStyle<T>(this TextPrompt<T?> obj, Style? style);
    public static TextPrompt<T?> ClearOnFinish<T>(this TextPrompt<T?> obj, bool clear = true);
    public static TextPrompt<T?> DefaultValue<T>(this TextPrompt<T?> obj, T? value);
    public static TextPrompt<T?> DefaultValueStyle<T>(this TextPrompt<T?> obj, Style? style);
    public static TextPrompt<T?> EditableDefaultValue<T>(this TextPrompt<T?> obj, bool state);
    public static TextPrompt<T?> HideChoices<T>(this TextPrompt<T?> obj);
    public static TextPrompt<T?> HideDefaultValue<T>(this TextPrompt<T?> obj);
    public static TextPrompt<T?> InvalidChoiceMessage<T>(this TextPrompt<T?> obj, string message);
    public static TextPrompt<T?> PromptStyle<T>(this TextPrompt<T?> obj, Style style);
    public static TextPrompt<T?> Secret<T>(this TextPrompt<T?> obj);
    public static TextPrompt<T?> Secret<T>(this TextPrompt<T?> obj, char? mask);
    public static TextPrompt<T?> ShowChoices<T>(this TextPrompt<T?> obj);
    public static TextPrompt<T?> ShowChoices<T>(this TextPrompt<T?> obj, bool show);
    public static TextPrompt<T?> ShowDefaultValue<T>(this TextPrompt<T?> obj);
    public static TextPrompt<T?> ShowDefaultValue<T>(this TextPrompt<T?> obj, bool show);
    public static TextPrompt<T?> Validate<T>(this TextPrompt<T?> obj, Func<T?, ValidationResult> validator);
    public static TextPrompt<T?> Validate<T>(this TextPrompt<T?> obj, Func<T?, bool> validator, string? message = null);
    public static TextPrompt<T?> ValidationErrorMessage<T>(this TextPrompt<T?> obj, string message);
    public static TextPrompt<T?> WithConverter<T>(this TextPrompt<T?> obj, Func<T?, string>? displaySelector);
}
```

## `Spectre.Console.Rx.TransferSpeedColumn`

A column showing transfer speed.

```csharp
public sealed class TransferSpeedColumn : ProgressColumn
{
    public CultureInfo? Culture { get; set; }
    public FileSizeBase Base { get; set; }
    public TransferSpeedColumn();
    public bool ShowBits { get; set; }
    public override IRenderable Render(RenderOptions options, ProgressTask task, TimeSpan deltaTime);
}
```

## `Spectre.Console.Rx.Tree`

Representation of non-circular tree data. Each node added to the tree may only be present in it a single time, in order to facilitate cycle detection.

```csharp
public sealed class Tree : IHasTreeNodes, Renderable
{
    protected override IEnumerable<Segment> Render(RenderOptions options, int maxWidth);
    public List<TreeNode> Nodes { get; }
    public Style? Style { get; set; }
    public Tree(IRenderable renderable);
    public Tree(string label);
    public TreeGuide Guide { get; set; }
    public bool Expanded { get; set; }
}
```

## `Spectre.Console.Rx.TreeExtensions`

Contains extension methods for Tree.

```csharp
public static class TreeExtensions
{
    public static Tree Guide(this Tree tree, TreeGuide guide);
    public static Tree Style(this Tree tree, Style? style);
}
```

## `Spectre.Console.Rx.TreeGuide`

Represents tree guide lines.

```csharp
public abstract class TreeGuide
{
    protected TreeGuide();
    public abstract string GetPart(TreeGuidePart part);
    public static TreeGuide Ascii { get; }
    public static TreeGuide BoldLine { get; }
    public static TreeGuide DoubleLine { get; }
    public static TreeGuide Line { get; }
    public virtual TreeGuide? SafeTreeGuide { get; }
}
```

## `Spectre.Console.Rx.TreeGuideExtensions`

Contains extension methods for TreeGuide.

```csharp
public static class TreeGuideExtensions
{
    public static TreeGuide GetSafeTreeGuide(this TreeGuide guide, bool safe);
}
```

## `Spectre.Console.Rx.TreeNode`

Represents a tree node.

```csharp
public sealed class TreeNode : IHasTreeNodes
{
    public List<TreeNode> Nodes { get; }
    public TreeNode(IRenderable renderable);
    public bool Expanded { get; set; }
}
```

## `Spectre.Console.Rx.TreeNodeExtensions`

Contains extension methods for TreeNode.

```csharp
public static class TreeNodeExtensions
{
    public static TreeNode Collapse(this TreeNode node);
    public static TreeNode Expand(this TreeNode node);
    public static TreeNode Expand(this TreeNode node, bool expand);
}
```

## `Spectre.Console.Rx.ValidationResult`

Represents a validation result.

```csharp
public sealed class ValidationResult
{
    public bool Successful { get; }
    public static ValidationResult Error(string? message = null);
    public static ValidationResult Success();
    public string? Message { get; }
}
```

## `Spectre.Console.Rx.VerticalAlignment`

Represents vertical alignment.

```csharp
public enum VerticalAlignment
{
    Bottom = 2,
    Middle = 1,
    Top = 0,
}
```

## `Spectre.Console.Rx.VerticalOverflow`

Represents vertical overflow.

```csharp
public enum VerticalOverflow
{
    Crop = 0,
    Ellipsis = 1,
    Visible = 2,
}
```

## `Spectre.Console.Rx.VerticalOverflowCropping`

Represent vertical overflow cropping.

```csharp
public enum VerticalOverflowCropping
{
    Bottom = 1,
    Top = 0,
}
```

## `Spectre.Console.Rx.VisibilityExtensions`

Contains extension methods for IHasVisibility.

```csharp
public static class VisibilityExtensions
{
    public static T Invisible<T>(this T obj) where T : class, IHasVisibility;
    public static T Visible<T>(this T obj) where T : class, IHasVisibility;
}
```
