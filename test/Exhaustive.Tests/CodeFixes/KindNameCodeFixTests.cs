using Microsoft.CodeAnalysis.Testing;

namespace Exhaustive.Tests.CodeFixes;

public class KindNameCodeFixTests
{
    private const string ResultUnion = "[Union] public partial struct Result { public partial int Code { get; } }";

    [Test]
    // Generic unions are named after their type parameters.
    [Arguments("Result<TValue>", "", "", "(KindName = \"ResultOfTValueKind\")")]
    [Arguments("Result<TValue, TError>", "", "", "(KindName = \"ResultOfTValueAndTErrorKind\")")]
    [Arguments("Result<T1, T2, T3>", "", "", "(KindName = \"ResultOfT1AndT2AndT3Kind\")")]
    [Arguments("Result<TValue>", "", "()", "(KindName = \"ResultOfTValueKind\")")]
    // Names that are taken by a type or by another union get a number.
    [Arguments("Result<TValue>", "class ResultOfTValueKind;", "", "(KindName = \"ResultOfTValueKind2\")")]
    [Arguments("Result<TValue>", "class ResultOfTValueKind; class ResultOfTValueKind2;", "", "(KindName = \"ResultOfTValueKind3\")")]
    [Arguments("Result<TValue>", "[Union] public partial struct ResultOfTValue { public partial int Code { get; } }", "", "(KindName = \"ResultOfTValueKind2\")")]
    // Other arguments are kept.
    [Arguments("Result<TValue>", "", "(ImplicitConversions = false)", "(ImplicitConversions = false, KindName = \"ResultOfTValueKind\")")]
    // A custom name that clashes is replaced, with the default name if it's free.
    [Arguments("Other", "", "(KindName = \"ResultKind\")", "(KindName = \"OtherKind\")")]
    [Arguments("Other", "class OtherKind;", "(KindName = \"ResultKind\")", "(KindName = \"OtherUnionKind\")")]
    public async Task CodeFixSetsKindName(
        string union, string otherTypes, string arguments, string fixedArguments, CancellationToken cancellationToken)
    {
        await VerifyAsync(
            Source($"{{|{DiagnosticIds.KindEnumNameClashId}:Union{arguments}|}}"),
            Source($"Union{fixedArguments}"),
            cancellationToken);

        return;

        string Source(string attribute) =>
            $$"""
              using Exhaustive;

              namespace Playground;

              {{ResultUnion}}
              {{otherTypes}}

              [{{attribute}}]
              public readonly partial struct {{union}}
              {
                  public partial int Value { get; }
              }
              """;
    }

    [Test]
    public async Task CodeFixSetsKindNameWhenTypeAlreadyExists(CancellationToken cancellationToken)
    {
        await VerifyAsync(
            Source($"{{|{DiagnosticIds.KindEnumNameClashId}:Union|}}"),
            Source("Union(KindName = \"ResultUnionKind\")"),
            cancellationToken);

        return;

        static string Source(string attribute) =>
            $$"""
              using Exhaustive;

              namespace Playground;

              public enum ResultKind { A }

              [{{attribute}}]
              public partial struct Result { public partial int Code { get; } }
              """;
    }

    [Test]
    public async Task FixAllGivesEachUnionItsOwnName(CancellationToken cancellationToken)
    {
        const string id = DiagnosticIds.KindEnumNameClashId;

        await VerifyAsync(
            Source($"{{|{id}:Union|}}", $"{{|{id}:Union|}}"),
            Source("Union(KindName = \"ResultOfTKind\")", "Union(KindName = \"ResultOfTAndTErrorKind\")"),
            cancellationToken);

        return;

        static string Source(string first, string second) =>
            $$"""
              using Exhaustive;

              namespace Playground;

              {{ResultUnion}}
              [{{first}}] public partial struct Result<T> { public partial T Value { get; } }
              [{{second}}] public partial struct Result<T, TError> { public partial T Value { get; } }
              """;
    }

    private static async Task VerifyAsync(string source, string fixedSource, CancellationToken cancellationToken)
    {
        var test = new CodeFixTest
        {
            // The generator doesn't run here, so the partial properties have no implementations.
            CompilerDiagnostics = CompilerDiagnostics.None,
        };
        test.TestState.Sources.Add(("Unions.cs", source));
        test.FixedState.Sources.Add(("Unions.cs", fixedSource));

        // Fixing one union at a time takes a step for each error, and fixing all takes one.
        test.NumberOfIncrementalIterations = source.Split($"{{|{DiagnosticIds.KindEnumNameClashId}:").Length - 1;
        test.NumberOfFixAllIterations = 1;

        await test.RunAsync(cancellationToken);
    }
}