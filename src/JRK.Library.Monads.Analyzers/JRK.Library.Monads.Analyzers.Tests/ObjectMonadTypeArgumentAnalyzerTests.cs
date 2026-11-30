using System.Threading.Tasks;
using Xunit;
using Verifier = Microsoft.CodeAnalysis.CSharp.Testing.XUnit.AnalyzerVerifier<
    JRK.Library.Monads.Analyzers.ObjectMonadTypeArgumentAnalyzer>;

namespace JRK.Library.Monads.Analyzers.Tests;

/// <summary>
/// Verifies that only object type arguments on the library's monads are rejected.
/// </summary>
public sealed class ObjectMonadTypeArgumentAnalyzerTests
{
    private const string MonadDeclarations = """
                                             namespace JRK.Library.Monads
                                             {
                                                 public struct Result<T, TError> { }
                                                 public struct Option<T> { }
                                                 public static class Option
                                                 {
                                                     public static Option<T> Some<T>(T value) => default;
                                                 }
                                             }
                                             """;

    /// <summary>
    /// Checks that the analyzer reports an error at each explicit object type argument.
    /// </summary>
    [Fact]
    public Task ReportsExplicitObjectTypeArguments() => Verifier.VerifyAnalyzerAsync("""
            #nullable enable
            using System;
            using Any = System.Object;
            using JRK.Library.Monads;

            public class Example
            {
                public Option<{|#0:object|}> First { get; }
                public Option<{|#1:Object?|}> Second { get; }
                public Result<{|#2:global::System.Object?|}, {|#3:Any|}> Third { get; }
            }
            """ + "\n" + MonadDeclarations,
        Verifier.Diagnostic("JRK0001").WithLocation(0).WithArguments("Option"),
        Verifier.Diagnostic("JRK0001").WithLocation(1).WithArguments("Option"),
        Verifier.Diagnostic("JRK0001").WithLocation(2).WithArguments("Result"),
        Verifier.Diagnostic("JRK0001").WithLocation(3).WithArguments("Result"));

    /// <summary>
    /// Checks factory and extension calls whose type arguments are inferred or supplied to the method.
    /// </summary>
    [Fact]
    public Task ReportsGenericCallsReturningObjectMonads() => Verifier.VerifyAnalyzerAsync("""
            using JRK.Library.Monads;

            public static class Example
            {
                public static Result<T, string> ToResult<T>(this T value) => default;

                public static void Run(object value)
                {
                    _ = {|#0:Option.Some(value)|};
                    _ = {|#1:value.ToResult()|};
                    _ = {|#2:Option.Some<object>("value")|};
                    _ = Option.Some("value");
                }
            }
            """ + "\n" + MonadDeclarations,
        Verifier.Diagnostic("JRK0001").WithLocation(0).WithArguments("Option"),
        Verifier.Diagnostic("JRK0001").WithLocation(1).WithArguments("Result"),
        Verifier.Diagnostic("JRK0001").WithLocation(2).WithArguments("Option"));

    /// <summary>
    /// Checks that unrelated generic types and more specific monad type arguments remain valid.
    /// </summary>
    [Fact]
    public Task AllowsSpecificTypesAndUnrelatedMonads() => Verifier.VerifyAnalyzerAsync("""
        using System.Collections.Generic;
        using JRK.Library.Monads;

        public class Example<T>
        {
            public Option<T> First { get; }
            public Result<string, int> Second { get; }
            public Option<List<object>> Third { get; }
            public Other.Option<object> Fourth { get; }
            public Other.Result<object, object> Fifth { get; }
        }

        namespace Other
        {
            public struct Option<T> { }
            public struct Result<T, TError> { }
        }
        """ + "\n" + MonadDeclarations);
}