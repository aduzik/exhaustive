using Microsoft.CodeAnalysis;

namespace Exhaustive.Tests.Generator;

public class GeneratorTests
{
    [Test]
    public async Task GeneratorSucceedsForGenericType()
    {
        CompilationHelpers.GenerateCompilation(
            sources: [("Result.cs", TestSyntax.ResultType)],
            out var compilation,
            out var diagnostics);

        await Assert.That(diagnostics).IsEmpty();
    }

    [Test]
    [Arguments("TValue", "")]
    [Arguments("TValue", "where TValue : notnull")]
    [Arguments("TValue", "where TValue : System.IDisposable")]
    [Arguments("TValue", "where TValue : class")]
    [Arguments("TValue", "where TValue : struct")]
    [Arguments("TValue?", "")]
    [Arguments("TValue?", "where TValue : notnull")]
    [Arguments("TValue?", "where TValue : System.IDisposable")]
    [Arguments("TValue?", "where TValue : class")]
    [Arguments("TValue?", "where TValue : struct")]
    [Arguments("TValue?", "where TValue : unmanaged")]
    [Arguments("string?", "")]
    [Arguments("System.Collections.Generic.List<string?>", "")]
    [Arguments("int?", "")]
    public async Task GeneratedGenericTypeCompilesWithoutWarnings(string propertyType, string constraint)
    {
        var source =
            $$"""
              #nullable enable
              using Exhaustive;

              namespace Playground;

              [Union]
              public readonly partial struct Option<TValue> {{constraint}}
              {
                  public partial int Code { get; }
                  public partial {{propertyType}} Value { get; }
              }
              """;

        CompilationHelpers.GenerateCompilation(
            sources: [("Option.cs", source)],
            out var compilation,
            out _);

        var problems = compilation.GetDiagnostics()
            .Where(d => d.Severity >= DiagnosticSeverity.Warning)
            .Select(d => d.ToString());

        await Assert.That(problems).IsEmpty();
    }

    [Test]
    [Arguments("T", "T")]
    [Arguments("TState", "TState")]
    [Arguments("TResult", "TResult")]
    [Arguments("T, TResult, TState, TState1", "T")]
    public async Task TypeParameterNamesDoNotClashWithGeneratedNames(string typeParameters, string propertyType)
    {
        var source =
            $$"""
              #nullable enable
              using Exhaustive;

              namespace Playground;

              [Union]
              public readonly partial struct Option<{{typeParameters}}>
              {
                  public partial int Code { get; }
                  public partial {{propertyType}} Value { get; }
              }
              """;

        CompilationHelpers.GenerateCompilation(
            sources: [("Option.cs", source)],
            out var compilation,
            out _);

        var problems = compilation.GetDiagnostics()
            .Where(d => d.Severity >= DiagnosticSeverity.Warning)
            .Select(d => d.ToString());

        await Assert.That(problems).IsEmpty();
    }
}