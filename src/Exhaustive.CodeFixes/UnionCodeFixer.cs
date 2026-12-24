using System.Collections.Immutable;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Exhaustive.CodeFixes;

[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(UnionCodeFixer))]
public class UnionCodeFixer : CodeFixProvider
{
    public override async Task RegisterCodeFixesAsync(CodeFixContext context)
    {
        var root = await context.Document.GetSyntaxRootAsync(context.CancellationToken);

        foreach (var diagnostic in context.Diagnostics)
        {
            var attribute = root!.FindToken(diagnostic.Location.SourceSpan.Start).Parent!
                .AncestorsAndSelf()
                .OfType<AttributeSyntax>()
                .First();

            switch (diagnostic.Id)
            {
                case DiagnosticIds.UnionStructMustBePartialId:
                    RegisterMakePartialFix(context, diagnostic, attribute);
                    break;
                case DiagnosticIds.KindEnumNameClashId:
                    RegisterSetKindNameFix(context, diagnostic, attribute);
                    break;
                case DiagnosticIds.ImplicitConversionsNotPossibleId:
                    RegisterTurnOffConversionsFix(context, diagnostic, attribute);
                    break;
            }
        }
    }

    private static void RegisterSetKindNameFix(CodeFixContext context, Diagnostic diagnostic, AttributeSyntax attribute)
    {
        if (!diagnostic.Properties.TryGetValue(DiagnosticProperties.SuggestedKindName, out var kindName) ||
            kindName is null)
        {
            return;
        }

        context.RegisterCodeFix(
            CodeAction.Create(
                $"Set KindName to '{kindName}'",
                ct => SetArgument(
                    context.Document,
                    attribute,
                    "KindName",
                    SyntaxFactory.LiteralExpression(
                        SyntaxKind.StringLiteralExpression,
                        SyntaxFactory.Literal(kindName)),
                    ct),
                equivalenceKey: "Set KindName"),
            diagnostic);
    }

    private static void RegisterTurnOffConversionsFix(
        CodeFixContext context, Diagnostic diagnostic, AttributeSyntax attribute)
    {
        context.RegisterCodeFix(
            CodeAction.Create(
                "Set ImplicitConversions to false",
                ct => SetArgument(
                    context.Document,
                    attribute,
                    "ImplicitConversions",
                    SyntaxFactory.LiteralExpression(SyntaxKind.FalseLiteralExpression),
                    ct),
                equivalenceKey: "Set ImplicitConversions to false"),
            diagnostic);
    }

    /// <summary>
    /// Sets a named argument on the attribute, keeping any others.
    /// </summary>
    private static async Task<Document> SetArgument(
        Document document,
        AttributeSyntax attribute,
        string name,
        ExpressionSyntax value,
        CancellationToken cancellationToken)
    {
        var existingValue = attribute.ArgumentList?.Arguments
            .FirstOrDefault(a => a.NameEquals?.Name.Identifier.ValueText == name)
            ?.Expression;

        var updatedAttribute = existingValue is null
            ? attribute.AddArgumentListArguments(
                SyntaxFactory.AttributeArgument(value)
                    .WithNameEquals(SyntaxFactory.NameEquals(name)))
            : attribute.ReplaceNode(existingValue, value.WithTriviaFrom(existingValue));

        var root = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);
        return document.WithSyntaxRoot(root!.ReplaceNode(attribute, updatedAttribute));
    }

    private static void RegisterMakePartialFix(CodeFixContext context, Diagnostic diagnostic, AttributeSyntax attribute)
    {
        var structDeclaration = attribute.Ancestors().OfType<StructDeclarationSyntax>().First();

        context.RegisterCodeFix(
            CodeAction.Create(
                "Make struct partial",
                ct => MakeUnionStructPartial(context.Document, structDeclaration, ct),
                equivalenceKey: "Make struct partial"),
            diagnostic);
    }

    private static async Task<Document> MakeUnionStructPartial(Document document, StructDeclarationSyntax structDeclarationSyntax, CancellationToken cancellationToken)
    {
        var keywordToken = structDeclarationSyntax.Keyword;
        var leadingTrivia = structDeclarationSyntax.Keyword.LeadingTrivia;
        var trimmedDeclaration = structDeclarationSyntax.ReplaceToken(
            keywordToken,
            keywordToken.WithLeadingTrivia(SyntaxTriviaList.Empty));

        var partialKeyword = SyntaxFactory.Token(
            leadingTrivia,
            SyntaxKind.PartialKeyword,
            SyntaxTriviaList.Create(SyntaxFactory.ElasticMarker));

        var updatedModifiers = trimmedDeclaration.Modifiers.Add(partialKeyword);
        var syntaxWithPartial = trimmedDeclaration.WithModifiers(updatedModifiers);

        var oldRoot = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);
        var newRoot = oldRoot!.ReplaceNode(structDeclarationSyntax, syntaxWithPartial);

        return document.WithSyntaxRoot(newRoot);
    }

    public override FixAllProvider? GetFixAllProvider() => WellKnownFixAllProviders.BatchFixer;

    public override ImmutableArray<string> FixableDiagnosticIds =>
    [
        DiagnosticIds.UnionStructMustBePartialId,
        DiagnosticIds.KindEnumNameClashId,
        DiagnosticIds.ImplicitConversionsNotPossibleId,
    ];
}