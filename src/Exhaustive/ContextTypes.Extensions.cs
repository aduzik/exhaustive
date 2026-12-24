using System.Text.RegularExpressions;

namespace Exhaustive;

/// <summary>
/// A place where the union keeps a value. Value types and type parameters each have their own, and
/// reference types share one.
/// </summary>
internal readonly record struct StorageSlot(string Type, string ParameterName, string FieldName);

internal static class ContextTypeExtensions
{
    private static readonly Regex VariableRegex =
        new("^(?<prefix>[A-Z]+[a-z0-9]*)([A-Z_][a-z0-9_])*", RegexOptions.Compiled);

    private static readonly StorageSlot ReferenceSlot = new("object?", "objRef", StateRefField);

    private static string GetParameterName(string name)
    {
        var match = VariableRegex.Match(name);
        if (!match.Success)
        {
            return name;
        }

        var prefix = match.Groups["prefix"];
        return prefix.Value.ToLowerInvariant() + name.Substring(prefix.Length);
    }

    extension(UnionTypeContext context)
    {
        public string HintFileName
        {
            get
            {
                // Escaped keywords such as "@event" aren't valid in hint names.
                var prefix = context.Namespace.Length > 0
                    ? context.Namespace.Replace("@", string.Empty) + "."
                    : string.Empty;

                // Match metadata names, e.g. "Result`1", so types differing only in arity get separate files.
                var arity = context.Generics.Count > 0 ? $"`{context.Generics.Count}" : string.Empty;

                return $"{prefix}{context.TypeName}{arity}.g.cs";
            }
        }

        public string UnionType => context.TypeName + context.GenericTypeArgumentList;
        public string StateInterfaceType => Constants.StateInterfaceType + context.GenericTypeArgumentList;

        /// <summary>
        /// The fully qualified enum, because the union may have a member with the same name.
        /// </summary>
        public string EnumType => context.Namespace.Length > 0
            ? $"global::{context.Namespace}.{context.EnumName}"
            : $"global::{context.EnumName}";

        public string GetEnumCase(PropertyContext property) => $"{context.EnumType}.{property.Name}";

        /// <summary>
        /// Casts a state field to the interface that exposes its values.
        /// </summary>
        public string GetStateAccessor(string stateField) => $"(({context.StateInterfaceType}){stateField})";

        /// <summary>
        /// The properties that have their own storage, rather than sharing the reference slot.
        /// </summary>
        public IEnumerable<PropertyContext> ValueProperties => context.Properties.Where(p => !p.IsReferenceType);

        public bool HasReferenceTypes => context.Properties.Any(p => p.IsReferenceType);

        public IEnumerable<StorageSlot> StorageSlots
        {
            get
            {
                var valueSlots = context.ValueProperties
                    .Select(p => new StorageSlot(p.StorageType, p.ParameterName, p.FieldName));

                return context.HasReferenceTypes ? valueSlots.Append(ReferenceSlot) : valueSlots;
            }
        }

        /// <summary>
        /// The struct constraints for the state interface. Without them, <c>T?</c> would mean a
        /// nullable annotation there but <see cref="Nullable{T}"/> in the union.
        /// </summary>
        public string StructConstraints => string.Concat(context.Generics
            .Where(g => g.HasStructConstraint)
            .Select(g => $" where {g.GenericType} : struct"));

        /// <summary>
        /// The type parameter for match results, named to avoid hiding the union's own.
        /// </summary>
        public string ResultGeneric => context.HasGeneric("T") ? context.GetUnusedGeneric("TResult") : "T";

        /// <summary>
        /// The type parameter for caller-supplied state, named to avoid hiding the union's own.
        /// </summary>
        public string StateGeneric => context.GetUnusedGeneric("TState");

        private bool HasGeneric(string name) => context.Generics.Any(g => g.GenericType == name);

        private string GetUnusedGeneric(string baseName)
        {
            var name = baseName;
            for (var suffix = 1; context.HasGeneric(name); suffix++)
            {
                name = baseName + suffix;
            }

            return name;
        }

        private string GenericTypeArgumentList => context.Generics.Count > 0
            ? $"<{string.Join(", ", context.Generics.Select(g => g.GenericType))}>"
            : string.Empty;
    }

    extension(PropertyContext property)
    {
        public bool IsReferenceType => property.Nullability.HasFlag(TypeNullability.ReferenceType);

        public string ParameterName => GetParameterName(property.Name);

        /// <summary>
        /// The state field that holds the property's value.
        /// </summary>
        public string FieldName => property.IsReferenceType
            ? ReferenceSlot.FieldName
            : "_" + property.ParameterName;

        /// <summary>
        /// The type used to store the property's value, which is unset when the union is another kind.
        /// </summary>
        public string StorageType => property.Nullability.HasFlag(TypeNullability.MaybeNullDefault)
            ? property.TypeName + "?"
            : property.TypeName;
    }
}