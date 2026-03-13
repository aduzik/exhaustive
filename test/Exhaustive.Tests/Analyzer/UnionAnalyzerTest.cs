using Microsoft.CodeAnalysis.CSharp.Testing;
using Microsoft.CodeAnalysis.Testing;

namespace Exhaustive.Tests.Analyzer;

using static CompilationHelpers;

public class UnionAnalyzerTest : CSharpAnalyzerTest<UnionAnalyzer, DefaultVerifier>
{
    public UnionAnalyzerTest()
    {
        TestState.ReferenceAssemblies = ReferenceAssemblies.Net.Net80;

        TestState.Sources.Add(EmbeddedAttributeSource);
        TestState.Sources.Add(UnionAttributeSource);
    }
}