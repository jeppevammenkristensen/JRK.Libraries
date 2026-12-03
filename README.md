# JRK.Library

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

## Optional analyzer

Install `JRK.Library.Monads.Analyzers` in each project where you want to enable `JRK0001`. The rule reports a build error when `System.Object` is used as a type argument to `Option<T>` or `Result<TOk, TError>`, including when the type argument is inferred.

```sh
dotnet add package JRK.Library.Monads.Analyzers
```

Installing the Monads package alone does not enable the analyzer.

## Build from source

With the .NET 11 SDK installed, run from the repository root:

```sh
dotnet build src/all.slnx
```
