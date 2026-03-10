using System.Collections.Immutable;

using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Exhaustive.Tests.Compilation;

public class AttributeTests
{
    [Test]
    public async Task EmbeddedAttributePresentInCompilation()
    {
        CSharpGeneratorDriver driver = CSharpGeneratorDriver.Create(new UnionSourceGenerator());
        driver.RunGeneratorsAndUpdateCompilation(
            CreateCompilation(),
            out var compilation,
            out var diagnostics);

        await Assert.That(diagnostics).IsEmpty();

        var embeddedAttribute = compilation.Assembly.GetTypeByMetadataName("Microsoft.CodeAnalysis.EmbeddedAttribute");
        await Assert.That(embeddedAttribute).IsNotNull();
    }

    private static CSharpCompilation CreateCompilation()
    {
        var compilation = CSharpCompilation.Create("InMemoryTestAssembly",
            syntaxTrees: null);
        return compilation;
    }
}