using Microsoft.CodeAnalysis;

namespace Exhaustive;

internal static class CodeWriterHelpers
{
    private static readonly SymbolDisplayFormat Format = new(SymbolDisplayGlobalNamespaceStyle.Included);

    public static void WritePropertyDeclaration(this CodeWriter writer, PropertyContext property)
    {
        var (type, name) = property;
        writer.AppendLine($"{type} {name} => throw new global::System.NotImplementedException();");
    }
}