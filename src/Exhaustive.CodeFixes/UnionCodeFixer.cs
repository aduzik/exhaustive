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
        var diagnostic = context.Diagnostics.First();
        var diagnosticSpan = diagnostic.Location.SourceSpan;

        var structDeclaration = root!.FindToken(diagnosticSpan.Start).Parent!
            .AncestorsAndSelf()
            .OfType<StructDeclarationSyntax>()
            .First();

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
        DiagnosticIds.UnionStructMustBePartialId
    ];
}