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

        /// <summary>
        /// The <c>KindName</c> set on the attribute, which may not be a valid identifier.
        /// </summary>
        public string? CustomKindName =>
            type.UnionAttribute?.NamedArguments.FirstOrDefault(a => a.Key == "KindName").Value.Value as string;

        public bool HasInvalidKindName =>
            type.CustomKindName is { } name &&
            (!SyntaxFacts.IsValidIdentifier(name) || SyntaxFacts.GetKeywordKind(name) != SyntaxKind.None);

        public string KindEnumName =>
            type.CustomKindName is { } name && !type.HasInvalidKindName ? name : type.Name + "Kind";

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

                // A union using its default name keeps it, then the one with the fewest type parameters.
                var enumName = type.KindEnumName;
                var owner = @namespace.GetTypeMembers()
                    .Where(t => t.TypeKind == TypeKind.Struct && t.IsGeneratedUnion && t.KindEnumName == enumName)
                    .OrderBy(t => t.CustomKindName is not null)
                    .ThenBy(t => t.Arity)
                    .ThenBy(t => t.Name, StringComparer.Ordinal)
                    .FirstOrDefault();

                return owner is null || SymbolEqualityComparer.Default.Equals(owner, type)
                    ? null
                    : $"the union '{owner.ToDisplayString(SymbolDisplayFormat.MinimallyQualifiedFormat)}' already generates it";
            }
        }

        /// <summary>
        /// An unused name for this union's enum, such as <c>ResultOfTValueKind</c> for <c>Result&lt;TValue&gt;</c>.
        /// </summary>
        public string GetSuggestedKindName()
        {
            var @namespace = type.ContainingNamespace;
            var unionEnumNames = new HashSet<string>(@namespace.GetTypeMembers()
                .Where(t => t.TypeKind == TypeKind.Struct && t.IsGeneratedUnion)
                .Select(t => t.KindEnumName));

            var defaultName = type.Name + "Kind";
            if (type.CustomKindName is not null && IsUnused(defaultName))
            {
                return defaultName;
            }

            var baseName = type.IsGenericType
                ? $"{type.Name}Of{string.Join("And", type.TypeParameters.Select(p => p.Name))}Kind"
                : type.Name + "UnionKind";

            var name = baseName;
            for (var suffix = 2; !IsUnused(name); suffix++)
            {
                name = baseName + suffix;
            }

            return name;

            bool IsUnused(string candidate) =>
                !unionEnumNames.Contains(candidate) &&
                @namespace.GetTypeMembers(candidate, arity: 0).IsEmpty;
        }
    }
}