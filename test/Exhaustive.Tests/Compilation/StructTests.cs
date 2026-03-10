using Microsoft.CodeAnalysis.CSharp;

namespace Exhaustive.Tests.Compilation;

using static CompilationHelpers;

public class StructTests
{
    [Test]
    public async Task GeneratorCreatesGeneratedOutput()
    {
        var structDefinition = CSharpSyntaxTree.ParseText("""
            using Exhaustive;
            
            namespace InMemoryTestAssembly; 
            
            [Union]
            public partial struct TestStruct
            {
            }
            """);
        
        var driver = GenerateCompilation(
            CreateCompilation([structDefinition]),
            out var compilation,
            out var diagnostics
        );

        await Assert.That(diagnostics).IsEmpty();

        var runResult = driver.GetRunResult();
        await Assert.That(runResult.GeneratedTrees).Contains(tree => Path.GetFileName(tree.FilePath) == "TestStruct.g.cs");
    }
}