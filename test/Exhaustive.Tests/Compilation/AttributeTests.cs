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
        GenerateCompilation(
            CreateCompilation(),
            out var compilation,
            out var diagnostics);

        await Assert.That(diagnostics).IsEmpty();

        var embeddedAttribute = compilation.Assembly.GetTypeByMetadataName("Microsoft.CodeAnalysis.EmbeddedAttribute");
        await Assert.That(embeddedAttribute).IsNotNull();
    }

    [Test]
    public async Task UnionAttributePresentInCompilation()
    {
        GenerateCompilation(
            CreateCompilation(),
            out var compilation,
            out var diagnostics);

        await Assert.That(diagnostics).IsEmpty();

        var unionAttribute = compilation.Assembly.GetTypeByMetadataName("Exhaustive.UnionAttribute");
        await Assert.That(unionAttribute).IsNotNull();
        var attributes = unionAttribute.GetAttributes();
        await Assert.That(attributes).Contains(attr => attr.AttributeClass?.Name == "AttributeUsage");
    }
}