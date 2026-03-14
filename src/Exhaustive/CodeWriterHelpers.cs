using System.Collections.Immutable;
using System.Text.RegularExpressions;

using Microsoft.CodeAnalysis;

namespace Exhaustive;

internal static class CodeWriterHelpers
{
    private static readonly SymbolDisplayFormat Format = new(SymbolDisplayGlobalNamespaceStyle.Included);

    public static string GetStateFieldName(string name) =>
        "_" +
        name.Substring(0, 1).ToLowerInvariant() +
        name.Substring(1);

    public static string GetStateProperty(string name) =>
        $"{StateAccessor}.{name}";

    public static string GetEnumName(string typeName)
    {
        return typeName + "Kind";
    }

    private static string GetInterfaceSymbolName(string symbol) => $"{StateInterfaceType}.{symbol}";

    private static readonly Regex NullableRegex = new(@"Nullable<[^>]+>", RegexOptions.Compiled);

    extension(CodeWriter writer)
    {
        public CodeWriter WriteEnum(string typeName, ImmutableArray<PropertyContext> properties)
        {
            using (writer.BeginBlock($"public enum {GetEnumName(typeName)}"))
            {
                writer.AppendLine("Undefined,");

                foreach ((_, _, _, string name) in properties)
                {
                    writer.AppendLine($"{name},");
                }
            }

            return writer;
        }

        public CodeWriter WriteStateInterface(ImmutableArray<PropertyContext> properties)
        {
            using (writer.BeginBlock($"file interface {StateInterfaceType}"))
            {
                foreach ((string typeName, _, _, string name) in properties)
                {
                    writer.AppendLine($"{typeName} {name} {{ get; }}");
                }
            }

            return writer;
        }

        public CodeWriter WriteStateStruct(ImmutableArray<PropertyContext> properties)
        {
            using (writer.BeginBlock($"private readonly struct {StateStructType} : {StateInterfaceType}"))
            {
                writer.WriteStateFields(properties);
                writer.AppendLine();
                writer.WriteStateInterfaceImplementation(properties);
            }

            return writer;
        }

        public CodeWriter WriteKindProperty(string typeName)
        {
            return writer.AppendLine($"public {GetEnumName(typeName)} {KindProperty} => {KindField};");
        }

        public CodeWriter WritePropertyDeclaration(string typeName, PropertyContext property)
        {
            (string type, _, Accessibility accessibility, string name) = property;

            var modifier = accessibility switch
            {
                Accessibility.Public => "public",
                Accessibility.Internal => "internal",
                _ => string.Empty
            };

            using (writer.BeginBlock($"{modifier} partial {type} {name}"))
            {
                writer.AppendLine($"get => {KindField} == {GetEnumName(typeName)}.{name}")
                    .Indent()
                    .AppendLine($"? {GetStateProperty(name)}")
                    .AppendLine(": throw new InvalidOperationException();")
                    .Unindent();
            }

            writer.AppendLine();

            return writer;
        }

        public CodeWriter WriteStateFields(ImmutableArray<PropertyContext> properties)
        {
            bool hasReferenceTypes = false;

            foreach ((string typeName, TypeNullability nullability, _, string name) in properties)
            {
                if (nullability.HasFlag(TypeNullability.ReferenceType))
                {
                    hasReferenceTypes = true;
                    continue;
                }

                writer.AppendLine($"private readonly {typeName} {GetStateFieldName(name)};");
            }

            if (hasReferenceTypes)
            {
                writer.AppendLine("private readonly object? _ref;");
            }

            return writer;
        }

        public CodeWriter WriteStateInterfaceImplementation(ImmutableArray<PropertyContext> properties)
        {
            foreach ((string typeName, TypeNullability nullability, _, string name) in properties)
            {
                var fieldReference = nullability.HasFlag(TypeNullability.ReferenceType)
                    ? $"({typeName})_ref" + (!nullability.HasFlag(TypeNullability.Nullable) ? "!" : string.Empty)
                    : GetStateFieldName(name);

                writer.AppendLine($"{typeName} {GetInterfaceSymbolName(name)} => {fieldReference};");
            }

            return writer;
        }

        public CodeWriter WriteUnionFields(string typeName)
        {
            writer.AppendLine($"private readonly {GetEnumName(typeName)} {KindField};");
            writer.AppendLine($"private readonly {StateStructType} {StateField};");
            return writer;
        }

        public CodeWriter WriteGeneratedAttribute()
        {
            return writer.AppendLine($@"[global::System.CodeDom.Compiler.GeneratedCodeAttribute(""{GeneratorName}"", ""{GeneratorVersion}"")]");
        }

        public CodeWriter WriteEditorBrowsableAttribute()
        {
            const string attributeText =
                "[global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]";
            return writer.AppendLine(attributeText);
        }
    }
}