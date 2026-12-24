namespace Exhaustive.Tests.Generator;

public class ConversionTests
{
    private const string UseConversions =
        """
        Union<T> fromOk = value.Ok;
        Union<T> fromError = value.Error;
        """;

    [Test]
    [Arguments("[Union]")]
    [Arguments("[Union(ImplicitConversions = true)]")]
    public async Task CasesHaveConversionsByDefault(string attribute)
    {
        await Assert.That(CompilationHelpers.GetProblems(CreateSource(attribute, "int", "string", UseConversions))).IsEmpty();
        await Assert.That(CompilationHelpers.GetProblems(CreateSource(attribute, "int", "string", "int ok = value;"))).IsEmpty();
    }

    [Test]
    [Arguments("int", "int?")]
    [Arguments("int", "long")]
    [Arguments("T", "string")]
    [Arguments("List<int>", "List<string>")]
    public async Task SimilarTypesHaveSeparateConversions(string okType, string errorType)
    {
        await Assert.That(CompilationHelpers.GetProblems(CreateSource("[Union]", okType, errorType, UseConversions))).IsEmpty();
    }

    [Test]
    public async Task ConversionsCanBeTurnedOff()
    {
        const string attribute = "[Union(ImplicitConversions = false)]";

        await Assert.That(CompilationHelpers.GetProblems(CreateSource(attribute, "int", "string"))).IsEmpty();

        foreach (var usage in (string[])["Union<T> union = 1;", "int ok = value;"])
        {
            var problems = CompilationHelpers.GetProblems(CreateSource(attribute, "int", "string", usage)).ToList();
            await Assert.That(problems.Count).IsEqualTo(1);
            await Assert.That(problems[0]).Contains("CS0029");
        }
    }

    [Test]
    // The analyzer reports these unions, but a build only shows its error if the generated code compiles.
    [Arguments("string", "string")]
    [Arguments("T", "T?")]
    [Arguments("(int X, int Y)", "(int Width, int Height)")]
    [Arguments("int", "IDisposable")]
    [Arguments("int", "IEnumerable<T>")]
    [Arguments("int", "object?")]
    [Arguments("int", "ValueType")]
    public async Task GeneratedCodeCompilesWhenConversionsAreNotPossible(string okType, string errorType)
    {
        await Assert.That(CompilationHelpers.GetProblems(CreateSource("[Union]", okType, errorType))).IsEmpty();
        await Assert.That(CompilationHelpers.GetProblems(CreateSource("[Union(ImplicitConversions = false)]", okType, errorType))).IsEmpty();
    }

    private static string CreateSource(string attribute, string okType, string errorType, string usage = "") =>
        $$"""
          #nullable enable
          using System;
          using System.Collections.Generic;
          using Exhaustive;

          namespace Playground;

          {{attribute}}
          public readonly partial struct Union<T>
          {
              public partial {{okType}} Ok { get; }
              public partial {{errorType}} Error { get; }
          }

          public static class Usage
          {
              public static void Use<T>(Union<T> value)
              {
                  {{usage}}
              }
          }
          """;
}