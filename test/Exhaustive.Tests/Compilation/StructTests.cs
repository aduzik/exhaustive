using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace Exhaustive.Tests.Compilation;

using static CompilationHelpers;
using static Constants;

public class StructTests
{
    private const string TestStructCode =
        """
        using Exhaustive;

        namespace InMemoryTestAssembly;

        [Union]
        public partial struct TestStruct
        {
            public partial string StringValue { get; }
            public partial int IntValue { get; }
        }
        """;

    private const string TestStructTypeName = "InMemoryTestAssembly.TestStruct";
    private const string TestStructKindEnumName = "InMemoryTestAssembly.TestStructKind";

    [Test]
    public async Task GeneratorDoesNotEmitOutputForEmptyStruct()
    {
        const string structDefinition = """
                                        using Exhaustive;

                                        namespace InMemoryTestAssembly; 

                                        [Union]
                                        public partial struct TestStruct
                                        {
                                        }
                                        """;

        var driver = GenerateCompilation([
                ("TestStruct.cs", structDefinition)
            ],
            out _, out var diagnostics);

        await Assert.That(diagnostics).IsEmpty();

        var runResult = driver.GetRunResult();
        await Assert.That(runResult.GeneratedTrees)
            .DoesNotContain(t => Path.GetFileName(t.FilePath) == "InMemoryTestAssembly.TestStruct.g.cs");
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
        return VerifyDeclaration(TestStructCode);
    }

    [Test]
    public Task GeneratorCreatesValidPartialForGenericType()
    {
        return VerifyDeclaration(TestSyntax.ResultType);
    }

    [Test]
    public async Task EnumCasesMatchStructDeclaration()
    {
        GenerateCompilation(
            [("TestStruct.cs", TestStructCode)],
            out var outputCompilation,
            out _);

        var testStructSymbol = outputCompilation.Assembly.GetTypeByMetadataName(TestStructTypeName);
        await Assert.That(testStructSymbol).IsNotNull();

        var kindEnum = outputCompilation.Assembly.GetTypeByMetadataName(TestStructKindEnumName);
        await Assert.That(kindEnum).IsNotNull();

        await Assert.That(kindEnum.MemberNames).Contains("StringValue");
        await Assert.That(kindEnum.MemberNames).Contains("IntValue");
    }

    [Test]
    public async Task GeneratedStructContainsFields()
    {
        GenerateCompilation(
            [("TestStruct.cs", TestStructCode)],
            out var outputCompilation,
            out _);

        var testStructSymbol = outputCompilation.Assembly.GetTypeByMetadataName(TestStructTypeName)
            ?? throw new InvalidOperationException();

        var fields = testStructSymbol.GetMembers()
            .Where(m => m.Kind == SymbolKind.Field)
            .ToList();

        await Assert.That(fields).Contains(f => f.Name == KindField);
        await Assert.That(fields).Contains(f => f.Name == StateField);
    }

    private static Task VerifyDeclaration(string declaration)
    {
        var driver = GenerateCompilation(
            CreateCompilation([CSharpSyntaxTree.ParseText(declaration)]),
            out _,
            out _
        );

        var result = driver.GetRunResult();
        return Verify(result)
            .IgnoreGeneratedResult(generated =>
            {
                Console.WriteLine($"HintName: '{generated.HintName}'");
                return generated.HintName is "Exhaustive.UnionAttribute.cs"
                    or "Microsoft.CodeAnalysis.EmbeddedAttribute.cs";
            })
            .UseDirectory("Snapshots");
    }
}