namespace Exhaustive.Tests.CodeFixes;

public class CodeFixTests
{
    [Test]
    public async Task CodeFixAddsPartialKeywordToNonPartialStruct(CancellationToken cancellationToken)
    {
        await new CodeFixTest
        {
            TestState =
            {
                Sources =
                {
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