using Microsoft.CodeAnalysis.Testing;

namespace Exhaustive.Tests.CodeFixes;

public class ImplicitConversionsCodeFixTests
{
    [Test]
    [Arguments("", "(ImplicitConversions = false)")]
    [Arguments("()", "(ImplicitConversions = false)")]
    [Arguments("(ImplicitConversions = true)", "(ImplicitConversions = false)")]
    [Arguments("(KindName = \"Custom\")", "(KindName = \"Custom\", ImplicitConversions = false)")]
    public async Task CodeFixTurnsOffConversions(
        string arguments, string fixedArguments, CancellationToken cancellationToken)
    {
        var test = new CodeFixTest
        {
            // The generator doesn't run here, so the partial properties have no implementations.
            CompilerDiagnostics = CompilerDiagnostics.None,
        };
        test.TestState.Sources.Add(("Union.cs",
            CreateSource($"{{|{DiagnosticIds.ImplicitConversionsNotPossibleId}:Union{arguments}|}}")));
        test.FixedState.Sources.Add(("Union.cs", CreateSource($"Union{fixedArguments}")));

        await test.RunAsync(cancellationToken);
    }

    private static string CreateSource(string attribute) =>
        $$"""
          using Exhaustive;

          namespace Playground;

          [{{attribute}}]
          public readonly partial struct Validation
          {
              public partial string Ok { get; }
              public partial string Error { get; }
          }
          """;
}