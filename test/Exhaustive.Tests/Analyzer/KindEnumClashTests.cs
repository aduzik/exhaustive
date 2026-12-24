using System.Collections.Immutable;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Exhaustive.Tests.Analyzer;

public class KindEnumClashTests
{
    private const string ResultUnion =
        """
        [Union]
        public readonly partial struct Result
        {
            public partial int Code { get; }
        }
        """;

    private const string GenericResultUnion =
        """
        [Union]
        public readonly partial struct Result<TValue>
        {
            public partial TValue Value { get; }
        }
        """;

    [Test]
    public async Task ReportsErrorOnlyOnGenericUnionWhenNamesClash(CancellationToken cancellationToken)
    {
        // The generic union comes first to show that source order doesn't matter.
        var diagnostics = await AnalyzeAsync(GenericResultUnion + "\n" + ResultUnion, cancellationToken);

        await Assert.That(diagnostics.Select(d => d.GetMessage())).IsEquivalentTo(
        [
            "The union 'Result<TValue>' can't generate the enum 'ResultKind' because the union 'Result' already generates it. Set KindName on the [Union] attribute to choose another name.",
        ]);
        await Assert.That(diagnostics[0].Location.GetLineSpan().StartLinePosition.Line).IsEqualTo(3);
    }

    [Test]
    public async Task ReportsErrorOnEachUnionAfterTheFirst(CancellationToken cancellationToken)
    {
        var diagnostics = await AnalyzeAsync(
            $$"""
              {{ResultUnion}}
              {{GenericResultUnion}}
              [Union]
              public readonly partial struct Result<TValue, TError>
              {
                  public partial TValue Value { get; }
                  public partial TError Error { get; }
              }
              """,
            cancellationToken);

        await Assert.That(diagnostics.Length).IsEqualTo(2);
    }

    [Test]
    [Arguments("public enum ResultKind { A }")]
    [Arguments("public class ResultKind;")]
    public async Task ReportsErrorWhenTypeAlreadyExists(string existingType, CancellationToken cancellationToken)
    {
        var diagnostics = await AnalyzeAsync(ResultUnion + "\n" + existingType, cancellationToken);

        await Assert.That(diagnostics.Select(d => d.GetMessage())).IsEquivalentTo(
        [
            "The union 'Result' can't generate the enum 'ResultKind' because a type with that name already exists. Set KindName on the [Union] attribute to choose another name.",
        ]);
    }

    [Test]
    public async Task ReportsErrorWhenKindNameMatchesAnotherUnion(CancellationToken cancellationToken)
    {
        // "A" sorts first, but the union using its default name keeps it.
        var diagnostics = await AnalyzeAsync(
            $$"""
              {{ResultUnion}}
              [Union(KindName = "ResultKind")]
              public readonly partial struct A
              {
                  public partial int Code { get; }
              }
              """,
            cancellationToken);

        await Assert.That(diagnostics.Select(d => d.GetMessage())).IsEquivalentTo(
        [
            "The union 'A' can't generate the enum 'ResultKind' because the union 'Result' already generates it. Set KindName on the [Union] attribute to choose another name.",
        ]);
    }

    [Test]
    [Arguments("")]
    [Arguments("my kind")]
    [Arguments("1Kind")]
    [Arguments("class")]
    [Arguments("My.Kind")]
    public async Task ReportsErrorWhenKindNameIsNotAnIdentifier(string kindName, CancellationToken cancellationToken)
    {
        var diagnostics = await AnalyzeAsync(ResultUnion.Replace("[Union]", $"[Union(KindName = \"{kindName}\")]"), cancellationToken);

        await Assert.That(diagnostics.Select(d => d.GetMessage())).IsEquivalentTo(
        [
            $"The KindName '{kindName}' for the union 'Result' isn't a valid C# identifier",
        ]);
    }

    [Test]
    [Arguments(ResultUnion)]
    [Arguments(GenericResultUnion)]
    // A type with a different arity can share the enum's name.
    [Arguments(ResultUnion + "\npublic class ResultKind<T>;")]
    // Types in another namespace don't clash.
    [Arguments(ResultUnion + "\nnamespace Other { public enum ResultKind { A } }")]
    // Not a union, so it has no enum.
    [Arguments(ResultUnion + "\npublic struct Result<T>;")]
    [Arguments(ResultUnion + "\n[Union(KindName = \"OtherKind\")] public partial struct Result<T> { public partial T Value { get; } }")]
    // Null means the default name.
    [Arguments("[Union(KindName = null)] public partial struct Result { public partial int Code { get; } }")]
    // Unions without cases don't generate anything.
    [Arguments(ResultUnion + "\n[Union] public partial struct Result<T>;")]
    public async Task DoesNotReportErrorWhenNamesDoNotClash(string source, CancellationToken cancellationToken)
    {
        await Assert.That(await AnalyzeAsync(source, cancellationToken)).IsEmpty();
    }

    [Test]
    [Arguments(ResultUnion + "\n" + GenericResultUnion)]
    [Arguments(ResultUnion + "\npublic enum ResultKind { A }")]
    // Two unions of the same arity that both need a fallback name.
    [Arguments(ResultUnion +
               "\n[Union(KindName = \"ResultKind\")] public partial struct A { public partial int Code { get; } }" +
               "\n[Union(KindName = \"ResultKind\")] public partial struct B { public partial int Code { get; } }")]
    [Arguments("[Union(KindName = \"my kind\")] public partial struct Result { public partial int Code { get; } }")]
    public async Task GeneratedCodeCompilesWhenNamesClash(string types, CancellationToken cancellationToken)
    {
        // Compiler errors such as CS0101 would stop a build before it shows the analyzer's error.
        CompilationHelpers.GenerateCompilation(
            sources: [("Unions.cs", $"using Exhaustive;\nnamespace Playground\n{{\n{types}\n}}")],
            out var compilation,
            out var generatorDiagnostics);

        var errors = generatorDiagnostics
            .Concat(compilation.GetDiagnostics(cancellationToken))
            .Where(d => d.Severity >= DiagnosticSeverity.Warning)
            .Select(d => d.ToString());

        await Assert.That(errors).IsEmpty();
    }

    /// <summary>
    /// Runs the analyzer on the generator's output, as in a real build, so that generated enums are present.
    /// </summary>
    private static async Task<ImmutableArray<Diagnostic>> AnalyzeAsync(string types, CancellationToken cancellationToken)
    {
        CompilationHelpers.GenerateCompilation(
            sources: [("Unions.cs", $"using Exhaustive;\nnamespace Playground\n{{\n{types}\n}}")],
            out var compilation,
            out _);

        var diagnostics = await compilation
            .WithAnalyzers([new UnionAnalyzer()])
            .GetAnalyzerDiagnosticsAsync(cancellationToken);

        return diagnostics;
    }
}