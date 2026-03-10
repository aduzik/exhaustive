using System.Text;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

namespace Exhaustive;

public class UnionSourceGenerator : IIncrementalGenerator
{
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var unionSyntaxProvider = context.SyntaxProvider.ForAttributeWithMetadataName(
            "Exhaustive.UnionAttribute", 
            (node, token) =>
            {
                return node is StructDeclarationSyntax
                {
                    Modifiers: { Count: > 0 } modifiers
                } && modifiers.Any(modifier => modifier.IsKind(SyntaxKind.PartialKeyword));
            },
            ((syntaxContext, token) =>
            {
                return new UnionTypeRecord(syntaxContext.TargetSymbol.Name);
            }));
        
        context.RegisterSourceOutput(
            unionSyntaxProvider,
            static (productionContext, record) =>
            {
                productionContext.AddSource(
                    $"{record.StructName}.g.cs",
                    SourceText.From($"""
                        // Generated file
                        """,
                    Encoding.UTF8));
            });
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

internal record UnionTypeRecord(string StructName);