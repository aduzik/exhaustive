using Exhaustive.CodeFixes;

using Microsoft.CodeAnalysis.CSharp.Testing;
using Microsoft.CodeAnalysis.Testing;

using static Exhaustive.Tests.CompilationHelpers;

namespace Exhaustive.Tests.CodeFixes;

public class CodeFixTest : CSharpCodeFixTest<UnionAnalyzer, UnionCodeFixer, DefaultVerifier>
{
    public CodeFixTest()
    {
        ReferenceAssemblies = ReferenceAssemblies.Net.Net80;

        TestState.Sources.Add(EmbeddedAttributeSource);
        TestState.Sources.Add(UnionAttributeSource);

        FixedState.Sources.Add(EmbeddedAttributeSource);
        FixedState.Sources.Add(UnionAttributeSource);
    }
}