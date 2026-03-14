using System.Collections.Immutable;
using System.Text.RegularExpressions;

using Microsoft.CodeAnalysis;

namespace Exhaustive;

internal static class CodeWriterHelpers
{
    private static readonly SymbolDisplayFormat Format = new(SymbolDisplayGlobalNamespaceStyle.Included);

    public static string GetFieldName(string name) =>
        "_" +
        name.Substring(0, 1).ToLowerInvariant() +
        name.Substring(1);

    public static string GetEnumName(string typeName)
    {
        return typeName + "Kind";
    }

    private static string GetInterfaceSymbolName(string symbol) => $"{StateInterfaceType}.{symbol}";

    private static readonly Regex NullableRegex = new(@"Nullable<[^>]+>", RegexOptions.Compiled);

    public static string GetNullableTypeName(string typeName)
    {
        return typeName.EndsWith("?") || NullableRegex.IsMatch(typeName) ?
            typeName :
            typeName + "?";
    }

    extension(CodeWriter writer)
    {
        public void WriteEnum(string typeName, ImmutableArray<PropertyContext> properties)
        {
            using (writer.BeginBlock($"public enum {GetEnumName(typeName)}"))
            {
                writer.AppendLine("Undefined,");

                foreach ((_, _, string name) in properties)
                {
                    writer.AppendLine($"{name},");
                }
            }

            writer.AppendLine();
        }

        public void WriteStateInterface(ImmutableArray<PropertyContext> properties)
        {
            using (writer.BeginBlock($"file interface {StateInterfaceType}"))
            {
                foreach ((string typeName, _, string name) in properties)
                {
                    writer.AppendLine($"{GetNullableTypeName(typeName)} {name} {{ get; }}");
                }
            }
        }

        public void WriteStateStruct(ImmutableArray<PropertyContext> properties)
        {
            using (writer.BeginBlock($"private readonly struct {StateStructType} : {StateInterfaceType}"))
            {
                writer.WriteStateFields(properties);
                writer.AppendLine();
                writer.WriteStateInterfaceImplementation(properties);
            }
        }

        public void WriteKindProperty(string typeName)
        {
            writer.AppendLine($"public {GetEnumName(typeName)} {KindProperty} => {KindField};");
        }

        public void WritePropertyDeclaration(PropertyContext property)
        {
            var (type, accessibility, name) = property;

            var modifier = accessibility switch
            {
                Accessibility.Public => "public",
                Accessibility.Internal => "internal",
                _ => string.Empty
            };

            using (writer.BeginBlock($"{modifier} partial {type} {name}"))
            {
                writer.AppendLine("get => throw new global::System.NotImplementedException();");
            }

            writer.AppendLine();
        }

        public void WriteStateFields(ImmutableArray<PropertyContext> properties)
        {
            foreach (var (typeName, _, name) in properties)
            {
                writer.AppendLine($"private readonly {GetNullableTypeName(typeName)} {GetFieldName(name)};");
            }
        }

        public void WriteStateInterfaceImplementation(ImmutableArray<PropertyContext> properties)
        {
            foreach ((string typeName, _, string name) in properties)
            {
                writer.AppendLine($"{GetNullableTypeName(typeName)} {GetInterfaceSymbolName(name)} => {GetFieldName(name)};");
            }
        }

        public void WriteUnionFields(string typeName)
        {
            writer.AppendLine($"private readonly {GetEnumName(typeName)} {KindField};");
            writer.AppendLine($"private readonly {StateStructType} {StateField};");
            writer.AppendLine();
        }

        public void WriteGeneratedAttribute()
        {
            writer.AppendLine($@"[global::System.CodeDom.Compiler.GeneratedCodeAttribute(""{GeneratorName}"", ""{GeneratorVersion}"")]");
        }

        public void WriteEditorBrowsableAttribute()
        {
            const string attributeText =
                "[global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]";
            writer.AppendLine(attributeText);
        }
    }
}