namespace Exhaustive.Tests.Analyzer;

public class ImplicitConversionTests
{
    [Test]
    [Arguments("string", "string", "int", "'A' and 'B' have the same type, 'string'")]
    [Arguments("string", "string?", "int", "'A' and 'B' have the same type, 'string'")]
    [Arguments("string", "string", "string", "'A' and 'B' and 'C' have the same type, 'string'")]
    [Arguments("T", "int", "T", "'A' and 'C' have the same type, 'T'")]
    [Arguments("(int X, int Y)", "(int, int)", "int", "'A' and 'B' have the same type, '(int X, int Y)'")]
    [Arguments("int", "IDisposable", "string", "C# doesn't allow them for the type of 'B', 'IDisposable'")]
    [Arguments("int", "string", "object", "C# doesn't allow them for the type of 'C', 'object'")]
    public async Task ReportsErrorWhenConversionsAreNotPossible(
        string a, string b, string c, string reason, CancellationToken cancellationToken)
    {
        var diagnostics = await CompilationHelpers.AnalyzeAsync(CreateSource("[Union]", a, b, c), cancellationToken);

        await Assert.That(diagnostics.Select(d => d.GetMessage())).IsEquivalentTo(
        [
            $"The union 'Union<T>' can't have implicit conversions because {reason}. Set ImplicitConversions = false on the [Union] attribute.",
        ]);

        var fixedSource = CreateSource("[Union(ImplicitConversions = false)]", a, b, c);
        await Assert.That(await CompilationHelpers.AnalyzeAsync(fixedSource, cancellationToken)).IsEmpty();
    }

    [Test]
    [Arguments("int", "int?", "long")]
    [Arguments("T", "string", "List<T>")]
    public async Task DoesNotReportErrorWhenConversionsArePossible(
        string a, string b, string c, CancellationToken cancellationToken)
    {
        var diagnostics = await CompilationHelpers.AnalyzeAsync(CreateSource("[Union]", a, b, c), cancellationToken);
        await Assert.That(diagnostics).IsEmpty();
    }

    private static string CreateSource(string attribute, string a, string b, string c) =>
        $$"""
          #nullable enable
          using System;
          using System.Collections.Generic;
          using Exhaustive;

          namespace Playground;

          {{attribute}}
          public readonly partial struct Union<T>
          {
              public partial {{a}} A { get; }
              public partial {{b}} B { get; }
              public partial {{c}} C { get; }
          }
          """;
}