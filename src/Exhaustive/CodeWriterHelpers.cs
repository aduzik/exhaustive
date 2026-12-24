using Microsoft.CodeAnalysis;

namespace Exhaustive;

internal static partial class CodeWriterHelpers
{
    extension(CodeWriter writer)
    {
        public void WriteEnum(UnionTypeContext context)
        {
            using (writer.AppendLine($"public enum {context.EnumName}").BeginBlock())
            {
                writer.AppendLine($"{UndefinedKind},");

                foreach (var property in context.Properties)
                {
                    writer.AppendLine($"{property.Name},");
                }
            }
        }

        public void WriteUnionFields(UnionTypeContext context)
        {
            using var groupedLines = writer.BeginGroupedLines();

            groupedLines
                .WriteGrouped(writer => writer
                    .AppendLine(EditorBrowsableAttributeText)
                    .AppendLine($"private readonly {context.EnumType} {KindField};"))
                .WriteGrouped(writer => writer
                    .AppendLine(EditorBrowsableAttributeText)
                    .AppendLine($"private readonly {StateStructType} {StateField};"));
        }

        public void WriteKindProperty(UnionTypeContext context)
        {
            writer.AppendLine($"public {context.EnumType} {KindProperty} => {KindField};").AppendLine();
        }

        public void WritePropertyDeclarations(UnionTypeContext context)
        {
            foreach (var property in context.Properties)
            {
                var modifier = property.Accessibility switch
                {
                    Accessibility.Public => "public",
                    Accessibility.Internal => "internal",
                    _ => string.Empty
                };

                using (writer
                           .AppendLine($"{modifier} partial {property.TypeName} {property.Name}")
                           .BeginBlock())
                {
                    writer.AppendLine($"get => {KindField} == {context.GetEnumCase(property)}")
                        .WriteIndented(indented => indented
                            .AppendLine($"? {context.GetStateAccessor(StateField)}.{property.Name}")
                            .AppendLine(": throw new global::System.InvalidOperationException();"));
                }
            }
        }

        public void WriteConstructor(UnionTypeContext context)
        {
            const string kindParam = "kind";

            writer.WriteMethod(
                "private",
                context.TypeName,
                parameters =>
                {
                    parameters.WriteParameter(context.EnumType, kindParam);

                    foreach (var slot in context.StorageSlots)
                    {
                        parameters.WriteParameter(slot.Type, $"{slot.ParameterName} = default");
                    }
                },
                writer =>
                {
                    writer.AppendLine($"this.{KindField} = {kindParam};");

                    using (writer
                               .Append($"this.{StateField} = new {StateStructType}")
                               .BeginDelimitedList(appendStatementTerminator: true))
                    {
                        foreach (var slot in context.StorageSlots)
                        {
                            writer.Append(slot.ParameterName);
                        }
                    }
                });
        }

        public void WriteFactoryMethods(UnionTypeContext context)
        {
            foreach (var property in context.Properties)
            {
                using (writer
                           .AppendLine($"public static {context.UnionType} From{property.Name}({property.TypeName} {property.ParameterName})")
                           .BeginBlock())
                {
                    writer.WriteReturnNewUnionStatement(context, property);
                }
            }
        }

        public void WriteIsKindMethod(UnionTypeContext context)
        {
            const string kindParam = "kind";

            writer.WriteMethod(
                "public bool",
                "IsKind",
                parameters => parameters.WriteParameter(context.EnumType, kindParam),
                writer => writer.AppendLine($"return this.{KindField} == {kindParam};"));
        }

        public void WriteConversionOperators(UnionTypeContext context)
        {
            if (!context.HasImplicitConversions)
            {
                return;
            }

            foreach (var property in context.Properties)
            {
                using (writer
                           .AppendLine($"public static implicit operator {context.UnionType}({property.TypeName} {property.ParameterName})")
                           .BeginBlock())
                {
                    writer.WriteReturnNewUnionStatement(context, property);
                }

                using (writer
                           .AppendLine($"public static implicit operator {property.TypeName}({context.UnionType} union)")
                           .BeginBlock())
                {
                    writer.AppendLine($"return union.{KindField} == {context.GetEnumCase(property)}")
                        .WriteIndented(indented => indented
                            .AppendLine($"? ({property.TypeName})({context.GetStateAccessor($"union.{StateField}")}).{property.Name}")
                            .AppendLine(": throw new global::System.InvalidCastException();"));
                }
            }
        }

        private void WriteReturnNewUnionStatement(UnionTypeContext context, PropertyContext property)
        {
            using (writer
                       .Append($"return new {context.UnionType}")
                       .BeginDelimitedList(appendStatementTerminator: true))
            {
                writer.Append(context.GetEnumCase(property));

                foreach (var slot in context.StorageSlots)
                {
                    writer.Append(slot.FieldName == property.FieldName ? property.ParameterName : "default");
                }
            }
        }
    }
}