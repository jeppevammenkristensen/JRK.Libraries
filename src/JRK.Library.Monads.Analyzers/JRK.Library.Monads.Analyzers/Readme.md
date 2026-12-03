# JRK.Library.Monads.Analyzers

**JRK0001 (error):** Use a more specific type than `System.Object` for
`Option<T>` or either argument of `Result<T, TError>`. For example,
`Option<object?>` and `Result<string, object>` fail the build, while
`Option<string>` and `Result<string, Exception>` are allowed. The rule
also checks generic calls such as `Option.Some(value)` when the call
returns `Option<object>`.

Install the analyzer separately in each project where you want the rule enabled:

```sh
dotnet add package JRK.Library.Monads.Analyzers
```

Installing `JRK.Library.Monads` alone does not enable the analyzer.

The monads project and the sample project load the analyzer via a project
reference when building from source.