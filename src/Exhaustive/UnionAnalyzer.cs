using System.Collections.Immutable;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Exhaustive;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class UnionAnalyzer : DiagnosticAnalyzer
{
    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();

        context.RegisterSymbolAction(AnalyzeSymbol, SymbolKind.NamedType);
    }

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => Diagnostics.SupportedDiagnostics;

    private static void AnalyzeSymbol(SymbolAnalysisContext context)
    {
        var typeSymbol = (INamedTypeSymbol)context.Symbol;

        var attributes = typeSymbol.GetAttributes();
        var unionAttribute = attributes.FirstOrDefault(attribute =>
            attribute.AttributeClass?.Name == "UnionAttribute");
        if (unionAttribute is not { ApplicationSyntaxReference: var syntaxReference } ||
            syntaxReference is null)
        {
            return;
        }

        var attributeSyntax = syntaxReference.GetSyntax(context.CancellationToken);
        if (typeSymbol.TypeKind != TypeKind.Struct)
        {
            return;
        }

        var anyTypeSyntax = (TypeDeclarationSyntax)typeSymbol.DeclaringSyntaxReferences.First().GetSyntax(context.CancellationToken);
        if (!anyTypeSyntax.Modifiers.Any(SyntaxKind.PartialKeyword))
        {
            context.ReportDiagnostic(Diagnostic.Create(
                Diagnostics.UnionStructMustBePartial,
                attributeSyntax.GetLocation(),
                DiagnosticSeverity.Error,
                typeSymbol.Name));
        }
    }
}