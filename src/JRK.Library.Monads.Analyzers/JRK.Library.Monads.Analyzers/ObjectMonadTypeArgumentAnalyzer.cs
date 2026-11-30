using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;

namespace JRK.Library.Monads.Analyzers;

/// <summary>
/// Rejects System.Object as a direct type argument of Result or Option.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class ObjectMonadTypeArgumentAnalyzer : DiagnosticAnalyzer
{
    private static readonly DiagnosticDescriptor Rule = new(
        "JRK0001",
        "Use a more specific monad type argument",
        "'{0}' cannot use System.Object as a type argument; use a more specific type",
        "Usage",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    /// <inheritdoc />
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } = ImmutableArray.Create(Rule);

    /// <summary>
    /// Registers checks for explicit monad types and monad types produced by generic calls.
    /// </summary>
    /// <param name="context">The context used to configure analyzer callbacks.</param>
    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        context.RegisterCompilationStartAction(start =>
        {
            var result = start.Compilation.GetTypeByMetadataName("JRK.Library.Monads.Result`2");
            var option = start.Compilation.GetTypeByMetadataName("JRK.Library.Monads.Option`1");
            
            // If neither Result or Option is not found (hense installed) no need for further 
            // processing
            if (result is null && option is null)
                return;

            start.RegisterSyntaxNodeAction(syntax =>
            {
                // If the current syntax node not a GenericName or does not start with Option or Result
                // return
                var name = (GenericNameSyntax) syntax.Node;
                if (name.Identifier.ValueText is not ("Option" or "Result"))
                    return;

                // Use the semantic model to get the symbol info. If it's not one of the Monad types
                // we exit
                var symbol = syntax.SemanticModel.GetSymbolInfo(name, syntax.CancellationToken).Symbol;
                if (symbol is not INamedTypeSymbol type || !IsMonad(type))
                    return;

                // Loop through the type arguments
                for (var i = 0; i < type.TypeArguments.Length; i++)
                {
                    if (type.TypeArguments[i].SpecialType == SpecialType.System_Object)
                        syntax.ReportDiagnostic(Diagnostic.Create(Rule,
                            name.TypeArgumentList.Arguments[i].GetLocation(), type.Name));
                }
            }, SyntaxKind.GenericName);

            start.RegisterOperationAction(operation =>
            {
                var invocation = (IInvocationOperation) operation.Operation;
                if (invocation.IsImplicit || !invocation.TargetMethod.IsGenericMethod ||
                    invocation.Type is not INamedTypeSymbol type || !IsMonad(type))
                    return;

                foreach (var argument in type.TypeArguments)
                {
                    if (argument.SpecialType != SpecialType.System_Object)
                        continue;

                    operation.ReportDiagnostic(Diagnostic.Create(Rule, invocation.Syntax.GetLocation(), type.Name));
                    break;
                }
            }, OperationKind.Invocation);
            return;

            bool IsMonad(INamedTypeSymbol type) =>
                SymbolEqualityComparer.Default.Equals(type.OriginalDefinition, result) ||
                SymbolEqualityComparer.Default.Equals(type.OriginalDefinition, option);
        });
    }
}