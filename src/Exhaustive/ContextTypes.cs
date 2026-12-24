using Microsoft.CodeAnalysis;

namespace Exhaustive;

internal record UnionTypeContext(
    string Namespace,
    string TypeName,
    ListWrapper<GenericContext> Generics,
    ListWrapper<PropertyContext> Properties,
    string EnumName,
    bool HasImplicitConversions);

[Flags]
internal enum TypeNullability
{
    None = 0,
    ReferenceType = 1 << 0,

    /// <summary>
    /// A type parameter not known to be a reference or value type, so its default may be null.
    /// </summary>
    MaybeNullDefault = 1 << 1,
    Nullable = 1 << 2,
}

internal record PropertyContext(
    string TypeName,
    TypeNullability Nullability,
    Accessibility Accessibility,
    string Name);

internal record GenericContext(
    string GenericType,
    bool HasStructConstraint);