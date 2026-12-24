namespace Exhaustive;

internal static partial class CodeWriterHelpers
{
    extension(CodeWriter writer)
    {
        public void WriteStateInterface(UnionTypeContext context)
        {
            using (writer
                       .AppendLine($"file interface {context.StateInterfaceType}{context.StructConstraints}")
                       .BeginBlock())
            {
                foreach (var property in context.Properties)
                {
                    writer.AppendLine($"{property.TypeName} {property.Name} {{ get; }}");
                }
            }
        }

        public void WriteStateStruct(UnionTypeContext context)
        {
            using (writer
                       .AppendLine(EditorBrowsableAttributeText)
                       .AppendLine(
                           $"private readonly struct {StateStructType} : {context.StateInterfaceType}, global::System.IEquatable<{StateStructType}>")
                       .BeginBlock())
            {
                foreach (var slot in context.StorageSlots)
                {
                    writer.AppendLine($"private readonly {slot.Type} {slot.FieldName};");
                }

                writer.AppendLine();

                writer.WriteStateConstructor(context);
                writer.WriteStateProperties(context);
                writer.WriteStateEquality(context);
            }
        }

        private void WriteStateConstructor(UnionTypeContext context)
        {
            writer.WriteMethod(
                "public",
                StateStructType,
                parameters =>
                {
                    foreach (var slot in context.StorageSlots)
                    {
                        parameters.WriteParameter(slot.Type, slot.ParameterName);
                    }
                },
                writer =>
                {
                    foreach (var slot in context.StorageSlots)
                    {
                        writer.AppendLine($"this.{slot.FieldName} = {slot.ParameterName};");
                    }
                });
        }

        private void WriteStateProperties(UnionTypeContext context)
        {
            foreach (var property in context.Properties)
            {
                var value = property.IsReferenceType
                    ? $"({property.TypeName}){property.FieldName}"
                    : property.FieldName;

                // The field allows null for when the union is another kind, but the property's type doesn't.
                var mayHoldNull = property.IsReferenceType
                    ? !property.Nullability.HasFlag(TypeNullability.Nullable)
                    : property.Nullability.HasFlag(TypeNullability.MaybeNullDefault);

                writer.AppendLine(
                    $"{property.TypeName} {context.StateInterfaceType}.{property.Name} => {value}{(mayHoldNull ? "!" : string.Empty)};");
            }

            writer.AppendLine();
        }
    }
}