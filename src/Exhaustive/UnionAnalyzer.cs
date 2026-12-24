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
        context.RegisterSymbolAction(AnalyzeUnion, SymbolKind.NamedType);
    }

    private static void AnalyzeUnion(SymbolAnalysisContext context)
    {
        var union = (INamedTypeSymbol)context.Symbol;
        if (union.ContainingType is not null || !union.IsGeneratedUnion)
        {
            return;
        }

        var location = union.UnionAttribute!.ApplicationSyntaxReference!
            .GetSyntax(context.CancellationToken)
            .GetLocation();
        var unionName = union.ToDisplayString(SymbolDisplayFormat.MinimallyQualifiedFormat);

        if (union.HasInvalidKindName)
        {
            context.ReportDiagnostic(Diagnostic.Create(
                Diagnostics.KindNameMustBeIdentifier,
                location,
                union.CustomKindName,
                unionName));
        }
        else if (union.KindEnumClashReason is { } clashReason)
        {
            context.ReportDiagnostic(Diagnostic.Create(
                Diagnostics.KindEnumNameClash,
                location,
                ImmutableDictionary<string, string?>.Empty
                    .Add(DiagnosticProperties.SuggestedKindName, union.GetSuggestedKindName()),
                unionName,
                union.KindEnumName,
                clashReason));
        }

        if (union.WantsImplicitConversions && union.ImplicitConversionProblem is { } conversionProblem)
        {
            context.ReportDiagnostic(Diagnostic.Create(
                Diagnostics.ImplicitConversionsNotPossible,
                location,
                unionName,
                conversionProblem));
        }
    }

    private static void AnalyzeSyntax(SyntaxNodeAnalysisContext context)
    {
        var syntax = (AttributeSyntax)context.Node;
        if (syntax.Name.ToString() != "Union")
        {
            return;
        }

        var attributeSymbol = context.SemanticModel.GetSymbolInfo(syntax, context.CancellationToken);
        if (attributeSymbol.Symbol?.ContainingType?.ToDisplayString() != UnionAttributeName)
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