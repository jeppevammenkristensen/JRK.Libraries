# JRK.Library.Monads.Analyzers

**JRK0001 (error):** Use a more specific type than `System.Object` for
`Option<T>` or either argument of `Result<T, TError>`. For example,
`Option<object?>` and `Result<string, object>` fail the build, while
`Option<string>` and `Result<string, Exception>` are allowed. The rule
also checks generic calls such as `Option.Some(value)` when the call
returns `Option<object>`.

The monads project and the sample project both load this analyzer.
To enable it in another project, reference the analyzer project with
`OutputItemType="Analyzer"` and `ReferenceOutputAssembly="false"`, as
shown in the [sample project](../JRK.Library.Monads.Analyzers.Sample/JRK.Library.Monads.Analyzers.Sample.csproj).