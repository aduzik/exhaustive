using System.Collections.Immutable;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace Exhaustive.Tests;

public static class CompilationHelpers
{
    public static CSharpCompilation CreateCompilation(IEnumerable<SyntaxTree>? syntaxTrees = null)
    {
        var compilation = CSharpCompilation.Create("InMemoryTestAssembly",
            syntaxTrees);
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
        
        if (
            untypedCompilation is not CSharpCompilation typedCompilation ||
            updatedDriver is not CSharpGeneratorDriver updatedCSharpDriver)
        {
            throw new InvalidOperationException();
        }

        outputCompilation = typedCompilation;
        return updatedCSharpDriver;
    }
}