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

## Included analyzer

The `JRK.Library.Monads` NuGet package automatically enables `JRK0001` in C# projects that reference it. The rule reports a build error when `System.Object` is used as a type argument to `Option<T>` or `Result<TOk, TError>`, including when the type argument is inferred. No separate analyzer package is required.

## Build from source

With the .NET 11 SDK installed, run from the repository root:

```sh
dotnet build src/all.slnx
```
