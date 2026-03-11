using Microsoft.CodeAnalysis;

namespace Exhaustive;

internal static class CodeWriterHelpers
{
    private static readonly SymbolDisplayFormat Format = new(SymbolDisplayGlobalNamespaceStyle.Included);

    public static void WritePropertyDeclaration(this CodeWriter writer, PropertyContext property)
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
}