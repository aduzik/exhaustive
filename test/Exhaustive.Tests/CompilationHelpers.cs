using System.Collections.Immutable;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Testing;
using Microsoft.CodeAnalysis.Text;

namespace Exhaustive.Tests;

using GeneratedSourceArgument = (Type sourceGeneratorType, string filename, SourceText content);

public static class CompilationHelpers
{
    public static GeneratedSourceArgument EmbeddedAttributeSource;
    public static GeneratedSourceArgument UnionAttributeSource;
    public static ImmutableArray<MetadataReference> BaseReferences = [];

    [Before(TestSession)]
    public static async Task InitializeReferences(CancellationToken cancellationToken)
    {
        var emptyCompilation = CSharpCompilation.Create(
            "EmptyCompilation",
            options: new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));

        var driver = CSharpGeneratorDriver.Create(new UnionSourceGenerator());
        var result = driver
            .RunGenerators(emptyCompilation, cancellationToken)
            .GetRunResult();

        EmbeddedAttributeSource = await GetSourceArgumentAsync(
            result.GeneratedTrees,
            "Microsoft.CodeAnalysis.EmbeddedAttribute.cs",
            cancellationToken);
        UnionAttributeSource = await GetSourceArgumentAsync(
            result.GeneratedTrees,
            "Exhaustive.UnionAttribute.cs",
            cancellationToken);

        BaseReferences = await ReferenceAssemblies.Net.Net100
            .ResolveAsync(LanguageNames.CSharp, cancellationToken);

        return;

        static async Task<GeneratedSourceArgument> GetSourceArgumentAsync(ImmutableArray<SyntaxTree> generatedTree, string fileName, CancellationToken cancellationToken)
        {
            var targetTree = generatedTree
                .Single(t => Path.GetFileName(t.FilePath).Equals(fileName, StringComparison.Ordinal));
            var sourceText = await targetTree.GetTextAsync(cancellationToken);
            return (typeof(UnionSourceGenerator), fileName, sourceText);
        }
    }

    public static CSharpCompilation CreateCompilation(IEnumerable<SyntaxTree>? syntaxTrees = null)
    {
        var compilation = CSharpCompilation.Create(
            "InMemoryTestAssembly",
            syntaxTrees,
            BaseReferences,
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
        return compilation;
    }


    public static CSharpGeneratorDriver GenerateCompilation(CSharpCompilation compilation, out CSharpCompilation outputCompilation,
        out ImmutableArray<Diagnostic> diagnostics)
    {
        CSharpGeneratorDriver driver = CSharpGeneratorDriver.Create(new UnionSourceGenerator());
        var updatedDriver = driver.RunGeneratorsAndUpdateCompilation(
            compilation,
            out var untypedCompilation,
            out diagnostics);

        outputCompilation = (CSharpCompilation)untypedCompilation;
        return (CSharpGeneratorDriver)updatedDriver;
    }

    public static CSharpGeneratorDriver GenerateCompilation(IEnumerable<(string fileName, string source)> sources,
        out CSharpCompilation outputCompilation, out ImmutableArray<Diagnostic> diagnostics)
    {
        List<SyntaxTree> sourceTrees = [];
        foreach (var (fileName, source) in sources)
        {
            var syntaxTree = CSharpSyntaxTree.ParseText(source).WithFilePath(fileName);
            sourceTrees.Add(syntaxTree);
        }

        return GenerateCompilation(
            CreateCompilation(sourceTrees),
            out outputCompilation,
            out diagnostics);
    }
}