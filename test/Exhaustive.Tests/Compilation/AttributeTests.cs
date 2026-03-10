using System.Collections.Immutable;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace Exhaustive.Tests.Compilation;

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

    private static CSharpCompilation CreateCompilation()
    {
        var compilation = CSharpCompilation.Create("InMemoryTestAssembly",
            syntaxTrees: null);
        return compilation;
    }

    private static void GenerateCompilation(CSharpCompilation compilation, out CSharpCompilation outputCompilation,
        out ImmutableArray<Diagnostic> diagnostics)
    {
        CSharpGeneratorDriver driver = CSharpGeneratorDriver.Create(new UnionSourceGenerator());
        driver.RunGeneratorsAndUpdateCompilation(
            CreateCompilation(),
            out var untypedCompilation,
            out diagnostics);

        if (untypedCompilation is not CSharpCompilation typedCompilation)
        {
            throw new InvalidOperationException();
        }

        outputCompilation = typedCompilation;
    }
}