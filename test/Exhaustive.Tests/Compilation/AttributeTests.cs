using System.Collections.Immutable;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace Exhaustive.Tests.Compilation;

using static CompilationHelpers;

public class AttributeTests
{
    [Test]
    public async Task EmbeddedAttributePresentInCompilation()
    {
        GenerateEmptyCompilation(
            out var compilation,
            out var diagnostics);

        await Assert.That(diagnostics).IsEmpty();

        var embeddedAttribute = compilation.Assembly.GetTypeByMetadataName("Microsoft.CodeAnalysis.EmbeddedAttribute");
        await Assert.That(embeddedAttribute).IsNotNull();
    }

    [Test]
    public async Task UnionAttributePresentInCompilation()
    {
        GenerateEmptyCompilation(
            out var compilation,
            out var diagnostics);

        await Assert.That(diagnostics).IsEmpty();

        var unionAttribute = compilation.Assembly.GetTypeByMetadataName("Exhaustive.UnionAttribute");
        await Assert.That(unionAttribute).IsNotNull();
        var attributes = unionAttribute.GetAttributes();
        await Assert.That(attributes).Contains(attr => attr.AttributeClass?.Name == "AttributeUsageAttribute");
    }

    private static void GenerateEmptyCompilation(out CSharpCompilation compilation, out ImmutableArray<Diagnostic> diagnostics) =>
        GenerateCompilation(
            [],
            out compilation,
            out diagnostics);

}