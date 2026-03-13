using Exhaustive.CodeFixes;

using Microsoft.CodeAnalysis.CSharp.Testing;
using Microsoft.CodeAnalysis.Testing;

namespace Exhaustive.Tests.CodeFixes;

using CodeFixTest = CSharpCodeFixTest<UnionAnalyzer, UnionCodeFixer, DefaultVerifier>;

public class CodeFixTests
{
    [Test]
    public async Task CodeFixAddsPartialKeywordToNonPartialStruct(CancellationToken cancellationToken)
    {
        await new CodeFixTest()
        {
            ReferenceAssemblies = ReferenceAssemblies.Net.Net80,
            TestState =
            {
                Sources =
                {
                    CompilationHelpers.EmbeddedAttributeSource,
                    CompilationHelpers.UnionAttributeSource,
                    ("NonPartialStruct.cs", $$"""
                                              using Exhaustive;

                                              namespace InMemoryTestAssembly;

                                              [{|{{DiagnosticIds.UnionStructMustBePartialId}}:Union|}]
                                              public struct NonPartialStruct { }
                                              """)
                },
            },
            FixedState =
            {
                Sources =
                {
                    CompilationHelpers.EmbeddedAttributeSource,
                    CompilationHelpers.UnionAttributeSource,
                    ("NonPartialStruct.cs", """
                                            using Exhaustive;

                                            namespace InMemoryTestAssembly;

                                            [Union]
                                            public partial struct NonPartialStruct { }
                                            """)
                }
            }
        }.RunAsync(cancellationToken);
    }
}