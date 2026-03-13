namespace Exhaustive.Tests.Analyzer;

public class AnalyzerTests
{
    [Test]
    public async Task AnalyzerReportsErrorForNonPartialStruct(CancellationToken cancellationToken)
    {
        await new UnionAnalyzerTest
        {
            TestState =
            {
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
                },
            }
        }
        .RunAsync(cancellationToken);
    }
}