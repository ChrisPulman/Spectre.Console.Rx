# JSON API reference

NuGet package `Rx.Spectre.Console.Json`

These declaration excerpts list public types with their public and protected members. Inherited members appear on the declaring type. The reference uses the .NET 11 package assets.

[Return to the user guide](../../README.md)

## `Spectre.Console.Rx.CharExtensions`

Contains extension methods for Char.

```csharp
public static class CharExtensions
```

## `Spectre.Console.Rx.Json.IJsonParser`

Represents a JSON parser.

```csharp
public interface IJsonParser
{
    public JsonSyntax Parse(string json);
}
```

## `Spectre.Console.Rx.Json.JsonText`

A renderable piece of JSON text.

```csharp
public sealed class JsonText : JustInTimeRenderable
{
    protected override IRenderable Build();
    public IJsonParser? Parser { get; set; }
    public JsonText(string json);
    public Style? BooleanStyle { get; set; }
    public Style? BracesStyle { get; set; }
    public Style? BracketsStyle { get; set; }
    public Style? ColonStyle { get; set; }
    public Style? CommaStyle { get; set; }
    public Style? MemberStyle { get; set; }
    public Style? NullStyle { get; set; }
    public Style? NumberStyle { get; set; }
    public Style? StringStyle { get; set; }
    public string Indentation { get; set; }
}
```

## `Spectre.Console.Rx.Json.JsonTextExtensions`

Contains extension methods for JsonText.

```csharp
public static class JsonTextExtensions
{
    public static JsonText BooleanColor(this JsonText text, Color color);
    public static JsonText BooleanStyle(this JsonText text, Style? style);
    public static JsonText BracesColor(this JsonText text, Color color);
    public static JsonText BracesStyle(this JsonText text, Style? style);
    public static JsonText BracketColor(this JsonText text, Color color);
    public static JsonText BracketStyle(this JsonText text, Style? style);
    public static JsonText ColonColor(this JsonText text, Color color);
    public static JsonText ColonStyle(this JsonText text, Style? style);
    public static JsonText CommaColor(this JsonText text, Color color);
    public static JsonText CommaStyle(this JsonText text, Style? style);
    public static JsonText Indentation(this JsonText text, string indentation = "   ");
    public static JsonText MemberColor(this JsonText text, Color color);
    public static JsonText MemberStyle(this JsonText text, Style? style);
    public static JsonText NullColor(this JsonText text, Color color);
    public static JsonText NullStyle(this JsonText text, Style? style);
    public static JsonText NumberColor(this JsonText text, Color color);
    public static JsonText NumberStyle(this JsonText text, Style? style);
    public static JsonText StringColor(this JsonText text, Color color);
    public static JsonText StringStyle(this JsonText text, Style? style);
}
```

## `Spectre.Console.Rx.Json.Syntax.JsonArray`

Represents an array in the JSON abstract syntax tree.

```csharp
public sealed class JsonArray : JsonSyntax
{
    public JsonArray();
    public List<JsonSyntax> Items { get; }
}
```

## `Spectre.Console.Rx.Json.Syntax.JsonBoolean`

Represents a boolean literal in the JSON abstract syntax tree.

```csharp
public sealed class JsonBoolean : JsonSyntax
{
    public JsonBoolean(string lexeme);
    public string Lexeme { get; }
}
```

## `Spectre.Console.Rx.Json.Syntax.JsonMember`

Represents a member in the JSON abstract syntax tree.

```csharp
public sealed class JsonMember : JsonSyntax
{
    public JsonMember(string name, JsonSyntax value);
    public JsonSyntax Value { get; }
    public string Name { get; }
}
```

## `Spectre.Console.Rx.Json.Syntax.JsonNull`

Represents a null literal in the JSON abstract syntax tree.

```csharp
public sealed class JsonNull : JsonSyntax
{
    public JsonNull(string lexeme);
    public string Lexeme { get; }
}
```

## `Spectre.Console.Rx.Json.Syntax.JsonObject`

Represents an object in the JSON abstract syntax tree.

```csharp
public sealed class JsonObject : JsonSyntax
{
    public JsonObject();
    public List<JsonMember> Members { get; }
}
```

## `Spectre.Console.Rx.Json.Syntax.JsonString`

Represents a string literal in the JSON abstract syntax tree.

```csharp
public sealed class JsonString : JsonSyntax
{
    public JsonString(string lexeme);
    public string Lexeme { get; }
}
```

## `Spectre.Console.Rx.Json.Syntax.JsonSyntax`

Represents a syntax node in the JSON abstract syntax tree.

```csharp
public abstract class JsonSyntax
{
    protected JsonSyntax();
}
```
