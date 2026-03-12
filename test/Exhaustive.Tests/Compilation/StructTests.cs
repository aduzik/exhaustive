using Microsoft.CodeAnalysis;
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
        var generatedStruct = runResult.GeneratedTrees
            .FirstOrDefault(t => Path.GetFileName(t.FilePath) == "InMemoryTestAssembly.TestStruct.g.cs");
        await Assert.That(generatedStruct).IsNotNull();
    }

    [Test]
    public Task VerifyEmptyStructDeclaration()
    {
        const string structDeclaration =
            """
             using Exhaustive;
             
             namespace InMemoryTestAssembly;

             [Union]
             public partial struct TestStruct 
             {
             }                             
             """;

        return VerifyDeclaration(structDeclaration);
    }

    [Test]
    public Task VerifyPropertiesDeclaration()
    {
        const string structDeclaration =
            """
            using Exhaustive;

            namespace InMemoryTestAssembly;

            [Union]
            public partial struct StringOrInt 
            {
                public partial string StringValue { get; }
                public partial int IntValue { get; }
            }                             
            """;

        return VerifyDeclaration(structDeclaration);
    }

    private static Task VerifyDeclaration(string declaration)
    {
        var driver = GenerateCompilation(
            CreateCompilation([CSharpSyntaxTree.ParseText(declaration)]),
            out _,
            out _
        );

        var result = driver.GetRunResult().Results.Single();
        return Verify(result)
            .UseDirectory("Snapshots");
    }
}