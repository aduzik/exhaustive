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

    [Test]
    [Arguments("")]
    [Arguments("namespace App;")]
    [Arguments("namespace My.App;")]
    [Arguments("namespace My.Deeply.Nested.App;")]
    [Arguments("namespace My.@event.App;")]
    public async Task GeneratedTypeCompilesInNamespace(string namespaceDeclaration)
    {
        var source =
            $$"""
              #nullable enable
              using Exhaustive;

              {{namespaceDeclaration}}

              [Union]
              public readonly partial struct Shape
              {
                  public partial int Code { get; }
                  public partial Circle Circle { get; }
              }

              public record Circle;
              """;

        CompilationHelpers.GenerateCompilation(
            sources: [("Shape.cs", source)],
            out var compilation,
            out var generatorDiagnostics);

        var problems = generatorDiagnostics
            .Concat(compilation.GetDiagnostics())
            .Where(d => d.Severity >= DiagnosticSeverity.Warning)
            .Select(d => d.ToString());

        await Assert.That(problems).IsEmpty();
    }

    [Test]
    public async Task UnionsWithSameNameInDifferentNamespacesCanCoexist()
    {
        const string source =
            """
            #nullable enable
            using Exhaustive;

            namespace A.App
            {
                [Union]
                public readonly partial struct Shape
                {
                    public partial int Code { get; }
                }
            }

            namespace B.App
            {
                [Union]
                public readonly partial struct Shape
                {
                    public partial int Code { get; }
                }
            }
            """;

        CompilationHelpers.GenerateCompilation(
            sources: [("Shape.cs", source)],
            out var compilation,
            out var generatorDiagnostics);

        var problems = generatorDiagnostics
            .Concat(compilation.GetDiagnostics())
            .Where(d => d.Severity >= DiagnosticSeverity.Warning)
            .Select(d => d.ToString());

        await Assert.That(problems).IsEmpty();
    }

    [Test]
    public async Task UnionsWithSameNameAndDifferentArityGenerateSeparateFiles()
    {
        const string source =
            """
            #nullable enable
            using Exhaustive;

            namespace Playground;

            [Union]
            public readonly partial struct Result
            {
                public partial int Code { get; }
            }

            [Union]
            public readonly partial struct Result<TValue>
            {
                public partial TValue Value { get; }
            }
            """;

        CompilationHelpers.GenerateCompilation(
            sources: [("Result.cs", source)],
            out var compilation,
            out var diagnostics);

        await Assert.That(diagnostics).IsEmpty();

        var fileNames = compilation.SyntaxTrees.Select(t => Path.GetFileName(t.FilePath)).ToList();
        await Assert.That(fileNames).Contains("Playground.Result.g.cs");
        await Assert.That(fileNames).Contains("Playground.Result`1.g.cs");
    }

    [Test]
    public async Task UnionsWithSameNameCanCoexistWhenKindNameIsSet()
    {
        const string source =
            """
            #nullable enable
            using Exhaustive;

            namespace Playground;

            [Union]
            public readonly partial struct Result
            {
                public partial int Code { get; }
            }

            [Union(KindName = "ResultOfTValueKind")]
            public readonly partial struct Result<TValue>
            {
                public partial TValue Value { get; }
            }

            public static class Usage
            {
                public static bool IsCode(Result result) => result.Kind == ResultKind.Code;
                public static bool IsValue(Result<string> result) => result.Kind == ResultOfTValueKind.Value;
            }
            """;

        CompilationHelpers.GenerateCompilation(
            sources: [("Result.cs", source)],
            out var compilation,
            out var generatorDiagnostics);

        var problems = generatorDiagnostics
            .Concat(compilation.GetDiagnostics())
            .Where(d => d.Severity >= DiagnosticSeverity.Warning)
            .Select(d => d.ToString());

        await Assert.That(problems).IsEmpty();
    }

    [Test]
    // A case with the same name as the enum.
    [Arguments("[Union(KindName = \"Value\")]", "Value")]
    [Arguments("[Union]", "ShapeKind")]
    // A generated nested type with the same name as the enum.
    [Arguments("[Union(KindName = \"SwitchExpression\")]", "Value")]
    // The enum shares its name with the generated Kind property.
    [Arguments("[Union(KindName = \"Kind\")]", "Value")]
    public async Task KindEnumCanShareNameWithUnionMember(string attribute, string caseName)
    {
        var source =
            $$"""
              #nullable enable
              using Exhaustive;

              namespace My.App;

              {{attribute}}
              public readonly partial struct Shape
              {
                  public partial int {{caseName}} { get; }
                  public partial string Text { get; }
              }
              """;

        CompilationHelpers.GenerateCompilation(
            sources: [("Shape.cs", source)],
            out var compilation,
            out var generatorDiagnostics);

        var problems = generatorDiagnostics
            .Concat(compilation.GetDiagnostics())
            .Where(d => d.Severity >= DiagnosticSeverity.Warning)
            .Select(d => d.ToString());

        await Assert.That(problems).IsEmpty();
    }
}