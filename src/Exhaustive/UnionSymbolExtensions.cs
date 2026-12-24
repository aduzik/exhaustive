using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Exhaustive;

/// <summary>
/// What counts as a union, shared by the generator and the analyzer so that they agree.
/// </summary>
internal static class UnionSymbolExtensions
{
    extension(IPropertySymbol property)
    {
        public bool IsUnionCase =>
            property.IsPartialDefinition &&
            property is
            {
                IsReadOnly: true,
                DeclaredAccessibility: Accessibility.Public or Accessibility.Internal
            };
    }

    extension(INamedTypeSymbol type)
    {
        public AttributeData? UnionAttribute =>
            type.GetAttributes().FirstOrDefault(a =>
                a.AttributeClass?.ToDisplayString() == "Exhaustive.UnionAttribute");

        /// <summary>
        /// Whether the generator writes code, and so a kind enum, for this type.
        /// </summary>
        public bool IsGeneratedUnion =>
            type.UnionAttribute?.ApplicationSyntaxReference?.GetSyntax() is { Parent.Parent: StructDeclarationSyntax declaration } &&
            declaration.Modifiers.Any(SyntaxKind.PartialKeyword) &&
            type.GetMembers().OfType<IPropertySymbol>().Any(p => p.IsUnionCase);

        public string KindEnumName => type.Name + "Kind";

        /// <summary>
        /// Why this union can't use <c>KindEnumName</c>, or null if it can.
        /// </summary>
        public string? KindEnumClashReason
        {
            get
            {
                var @namespace = type.ContainingNamespace;

                // When analyzing, the compilation includes the generator's own enums. Only types declared elsewhere clash.
                var typeExists = @namespace.GetTypeMembers(type.KindEnumName, arity: 0)
                    .SelectMany(t => t.DeclaringSyntaxReferences)
                    .Any(r => !r.SyntaxTree.FilePath.Contains(GeneratorName));
                if (typeExists)
                {
                    return "a type with that name already exists";
                }

                // The union with the fewest type parameters keeps the name.
                var owner = @namespace.GetTypeMembers(type.Name)
                    .Where(t => t.IsGeneratedUnion)
                    .OrderBy(t => t.Arity)
                    .FirstOrDefault();

                return owner is null || SymbolEqualityComparer.Default.Equals(owner, type)
                    ? null
                    : $"the union '{owner.ToDisplayString(SymbolDisplayFormat.MinimallyQualifiedFormat)}' already generates it";
            }
        }
    }
}