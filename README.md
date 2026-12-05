# JRK.Library

[![JRK.Library.Monads](https://img.shields.io/nuget/v/JRK.Library.Monads.svg?style=flat-square&label=JRK.Library.Monads)](https://www.nuget.org/packages/JRK.Library.Monads/)

`JRK.Library.Monads` provides two types for making absence and failure explicit in .NET:

- `Option<T>` holds a value or represents its absence.
- `Result<TOk, TError>` holds either a success value or a typed error.

Both types provide `Map`, `Bind`, and `Match`, with async extensions for composing task-based operations. The library targets .NET 11.

## Install

```sh
dotnet add package JRK.Library.Monads
```

## Examples

```csharp
using JRK.Library.Monads;

Option<string> name = Option.Some("Ada");
int length = name.Map(value => value.Length).Match(value => value, () => 0);

Result<int, string> ParseNumber(string text)
{
    if (int.TryParse(text, out var number))
        return number;

    return "Not a valid integer.";
}

string message = ParseNumber("42").Match(
    number => $"Parsed {number}",
    error => error);
```

## Parsing and conversion

Use `Parse<TResult>()` to parse a string into an `Option<TResult>`. It supports types that implement `IParsable<TResult>`, returns `None` when parsing fails, and accepts an optional format provider.

Use `ParseToResult<TResult>()` when you need to know why parsing failed. It supports the same types and optional format provider, but returns a `Result<TResult, Exception>` containing either the parsed value or the parsing exception. Call `ToOption()` on a result when you only need the success value: it returns `Some` for success and `None` for an error, discarding the error.

`ConvertTo` and `ConvertToAsync` wrap a converted value in a `Result<TResult, Exception>` or pass through a result returned by the mapper. Both capture mapper exceptions as errors. Use `ConvertToOption` when the mapper already returns an option and exceptions should propagate.

```csharp
using JRK.Library.Monads;

Option<int> parsed = "42".Parse<int>();
Option<int> missing = "not a number".Parse<int>();

Result<int, Exception> parseFailure = "not a number".ParseToResult<int>(); // Error: FormatException
Option<int> ignoredError = parseFailure.ToOption(); // None

Result<int, Exception> converted = "42".ConvertTo(text => int.Parse(text));
Result<int, Exception> failed = "not a number".ConvertTo(text => int.Parse(text));

Option<int> length = "Ada".ConvertToOption(text => Option.Some(text.Length));
```

## String extensions (Playground)

These helpers are defined in [`src/Playground/StringExtensions.cs`](src/Playground/StringExtensions.cs), not in the `JRK.Library.Monads` NuGet package. The examples below use them from the `Playground` project.

- `NullOrWhitespaceOption()` returns `None` for `null`, empty, or whitespace-only strings.
- `StringOrEmptyOption()` returns `None` for `null` or empty strings, but keeps whitespace-only strings.
- `SubstringOption(startIndex, length)` returns `None` for a `null` string or an invalid range. Omit `length` to take the rest of the string.

```csharp
using JRK.Library.Monads;
using Playground;

string? missing = null;
Option<string> absent = missing.NullOrWhitespaceOption(); // None
Option<string> blank = "   ".NullOrWhitespaceOption(); // None
Option<string> whitespace = "   ".StringOrEmptyOption(); // Some("   ")
Option<string> empty = "".StringOrEmptyOption(); // None

Option<string> prefix = "1234abcde".SubstringOption(0, 4); // Some("1234")
Option<string> suffix = "1234abcde".SubstringOption(4); // Some("abcde")
Option<string> outOfRange = "1234abcde".SubstringOption(20); // None

// Bind stops the chain as soon as any step returns None.
Option<int> number = "1234abcde"
    .NullOrWhitespaceOption()
    .Bind(text => text.SubstringOption(0, 4))
    .Bind(text => text.Parse<int>()); // Some(1234)
```

## Included analyzer

The `JRK.Library.Monads` NuGet package automatically enables `JRK0001` in C# projects that reference it. The rule reports a build error when `System.Object` is used as a type argument to `Option<T>` or `Result<TOk, TError>`, including when the type argument is inferred. No separate analyzer package is required.

## Build from source

With the .NET 11 SDK installed, run from the repository root:

```sh
dotnet build src/all.slnx
```
