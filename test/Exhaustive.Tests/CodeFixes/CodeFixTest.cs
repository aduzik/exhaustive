using Exhaustive.CodeFixes;

using Microsoft.CodeAnalysis.CSharp.Testing;
using Microsoft.CodeAnalysis.Testing;

namespace Exhaustive.Tests.CodeFixes;

public class CodeFixTest : CSharpCodeFixTest<UnionAnalyzer, UnionCodeFixer, DefaultVerifier>
{
    public CodeFixTest()
    {
        ReferenceAssemblies = ReferenceAssemblies.Net.Net80;

        TestState.Sources.Add(CompilationHelpers.EmbeddedAttributeSource);
        TestState.Sources.Add(CompilationHelpers.UnionAttributeSource);

        FixedState.Sources.Add(CompilationHelpers.EmbeddedAttributeSource);
        FixedState.Sources.Add(CompilationHelpers.UnionAttributeSource);
    }
}