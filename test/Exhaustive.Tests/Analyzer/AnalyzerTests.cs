using Microsoft.CodeAnalysis.CSharp.Testing;
using Microsoft.CodeAnalysis.Testing;

namespace Exhaustive.Tests.Analyzer;

using AnalyzerTest = CSharpAnalyzerTest<UnionAnalyzer, DefaultVerifier>;

public class AnalyzerTests
{
    [Test]
    public async Task AnalyzerReportsErrorForNonPartialStruct(CancellationToken cancellationToken)
    {
        await new AnalyzerTest
        {
            TestState =
            {
                ReferenceAssemblies = ReferenceAssemblies.Net.Net80,
                Sources =
                {
                    (
                        "ClassType.cs",
                        $$"""
                        using Exhaustive;

                        namespace TestProject;

                        [{|{{DiagnosticIds.UnionStructMustBePartialId}}:Union|}]
                        public struct ClassType { }
                        """
                    ),
                    CompilationHelpers.EmbeddedAttributeSource,
                    CompilationHelpers.UnionAttributeSource,
                },
            }
        }
        .RunAsync(cancellationToken);
    }
}