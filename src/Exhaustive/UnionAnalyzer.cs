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

        context.RegisterSyntaxNodeAction(AnalyzeSyntax, SyntaxKind.Attribute);
        context.RegisterSymbolAction(AnalyzeKindEnumName, SymbolKind.NamedType);
    }

    private static void AnalyzeKindEnumName(SymbolAnalysisContext context)
    {
        var union = (INamedTypeSymbol)context.Symbol;
        if (union.ContainingType is not null || !union.IsGeneratedUnion)
        {
            return;
        }

        if (union.HasInvalidKindName)
        {
            context.ReportDiagnostic(Diagnostic.Create(
                Diagnostics.KindNameMustBeIdentifier,
                GetAttributeLocation(),
                union.CustomKindName,
                union.ToDisplayString(SymbolDisplayFormat.MinimallyQualifiedFormat)));
            return;
        }

        var reason = union.KindEnumClashReason;
        if (reason is null)
        {
            return;
        }

        context.ReportDiagnostic(Diagnostic.Create(
            Diagnostics.KindEnumNameClash,
            GetAttributeLocation(),
            ImmutableDictionary<string, string?>.Empty
                .Add(DiagnosticProperties.SuggestedKindName, union.GetSuggestedKindName()),
            union.ToDisplayString(SymbolDisplayFormat.MinimallyQualifiedFormat),
            union.KindEnumName,
            reason));

        return;

        Location GetAttributeLocation() =>
            union.UnionAttribute!.ApplicationSyntaxReference!.GetSyntax(context.CancellationToken).GetLocation();
    }

    private static void AnalyzeSyntax(SyntaxNodeAnalysisContext context)
    {
        var syntax = (AttributeSyntax)context.Node;
        if (syntax.Name.ToString() != "Union")
        {
            return;
        }

        var attributeSymbol = context.SemanticModel.GetSymbolInfo(syntax, context.CancellationToken);
        if (attributeSymbol.Symbol?.ContainingType?.ToDisplayString() != "Exhaustive.UnionAttribute")
        {
            return;
        }


        var structDeclaration = syntax.AncestorsAndSelf().OfType<StructDeclarationSyntax>().FirstOrDefault();
        if (structDeclaration is null ||
            structDeclaration.Modifiers.Any(SyntaxKind.PartialKeyword))
        {
            return;
        }

        var structName = structDeclaration.Identifier.ValueText;
        context.ReportDiagnostic(Diagnostic.Create(
            Diagnostics.UnionStructMustBePartial,
            syntax.GetLocation(),
            structName));
    }

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => Diagnostics.SupportedDiagnostics;
}