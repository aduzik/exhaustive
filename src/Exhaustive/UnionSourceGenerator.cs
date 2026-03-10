using System.Text;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;

namespace Exhaustive;

public class UnionSourceGenerator : IIncrementalGenerator
{
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        context.RegisterPostInitializationOutput(static postInitContext =>
        {
            postInitContext.AddEmbeddedAttributeDefinition();
            AddUnionAttributes(postInitContext);
        });
    }

    private static void AddUnionAttributes(IncrementalGeneratorPostInitializationContext postInitContext)
    {
        postInitContext.AddSource(
            "UnionAttribute.g.cs",
            SourceText.From("""
                            using System;
                            using Microsoft.CodeAnalysis;
                            
                            namespace Exhaustive;
                            
                            [System.AttributeUsage(System.AttributeTargets.Struct, AllowMultiple = false)]
                            public class UnionAttribute : Attribute { }
                            """,
                encoding: Encoding.UTF8));
    }
}