using System.Collections.Immutable;

namespace Exhaustive;

internal static class ContextTypeExtensions
{
    extension(UnionTypeContext context)
    {
        public string UnionType => context.GetTypeName(context.TypeName);
        public string StateInterfaceType => context.GetTypeName(Constants.StateInterfaceType);

        /// <summary>
        /// The fully qualified enum, because the union may have a member with the same name.
        /// </summary>
        public string EnumType => context.Namespace.Length > 0
            ? $"global::{context.Namespace}.{context.EnumName}"
            : $"global::{context.EnumName}";

        public string StateAccessor => $"(({context.StateInterfaceType}){StateField})";
        public string GetStateProperty(PropertyContext property) => context.StateAccessor + "." + property.Name;

        /// <summary>
        /// The struct constraints for the state interface. Without them, <c>T?</c> would mean a
        /// nullable annotation there but <see cref="Nullable{T}"/> in the union.
        /// </summary>
        public string StructConstraints
        {
            get
            {
                ImmutableList<GenericContext> generics = context.Generics;
                return string.Concat(generics
                    .Where(g => g.HasStructConstraint)
                    .Select(g => $" where {g.GenericType} : struct"));
            }
        }

        /// <summary>
        /// The type parameter for match results, named to avoid hiding the union's own.
        /// </summary>
        public string ResultGeneric => context.HasGeneric("T") ? context.GetUnusedGeneric("TResult") : "T";

        /// <summary>
        /// The type parameter for caller-supplied state, named to avoid hiding the union's own.
        /// </summary>
        public string StateGeneric => context.GetUnusedGeneric("TState");

        private bool HasGeneric(string name)
        {
            ImmutableList<GenericContext> generics = context.Generics;
            return generics.Any(g => g.GenericType == name);
        }

        private string GetUnusedGeneric(string baseName)
        {
            var name = baseName;
            for (var suffix = 1; context.HasGeneric(name); suffix++)
            {
                name = baseName + suffix;
            }

            return name;
        }

        private string GetTypeName(string baseTypeName)
        {
            return baseTypeName + context.GenericTypeArgumentList;
        }

        private string GenericTypeArgumentList
        {
            get
            {
                ImmutableList<GenericContext> generics = context.Generics;
                return generics.IsEmpty
                    ? string.Empty
                    : "<" + string.Join(", ", generics.Select(g => g.GenericType)) + ">";
            }
        }
    }

    extension(PropertyContext property)
    {
        /// <summary>
        /// The type used to store the property's value, which is unset when the union is another kind.
        /// </summary>
        public string StorageType => property.Nullability.HasFlag(TypeNullability.MaybeNullDefault)
            ? property.TypeName + "?"
            : property.TypeName;
    }
}