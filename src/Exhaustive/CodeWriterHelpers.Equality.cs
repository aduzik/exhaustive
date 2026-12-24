namespace Exhaustive;

internal static partial class CodeWriterHelpers
{
    extension(CodeWriter writer)
    {
        public void WriteUnionEquality(UnionTypeContext context)
        {
            var unionType = context.UnionType;

            using (writer.AppendLine("public override int GetHashCode()").BeginBlock())
            {
                using (writer
                           .Append("return global::System.HashCode.Combine")
                           .BeginDelimitedList(appendStatementTerminator: true))
                {
                    writer.Append(KindField);
                    writer.Append(StateField);
                }
            }

            using (writer.AppendLine($"public bool Equals({unionType} other)").BeginBlock())
            {
                using (writer
                           .AppendLine("return ")
                           .BeginDelimitedList(delimiter: " &&", appendStatementTerminator: true))
                {
                    writer.Append($"{KindField} == other.{KindField}");
                    writer.Append($"{StateField}.Equals(other.{StateField})");
                }
            }

            writer.WriteEqualsOverride(unionType, "otherUnion");

            using (writer.AppendLine($"public static bool operator ==({unionType} left, {unionType} right)").BeginBlock())
            {
                writer.AppendLine("return left.Equals(right);");
            }

            using (writer.AppendLine($"public static bool operator !=({unionType} left, {unionType} right)").BeginBlock())
            {
                writer.AppendLine("return !left.Equals(right);");
            }
        }

        private void WriteStateEquality(UnionTypeContext context)
        {
            const string hashCode = "hashCode";

            using (writer.AppendLine("public override int GetHashCode()").BeginBlock())
            {
                writer.AppendLine($"global::System.HashCode {hashCode} = new global::System.HashCode();");

                foreach (var slot in context.StorageSlots)
                {
                    writer.AppendLine($"{hashCode}.Add({slot.FieldName});");
                }

                writer.AppendLine($"return {hashCode}.ToHashCode();");
            }

            using (writer.AppendLine($"public bool Equals({StateStructType} other)").BeginBlock())
            {
                using (writer.Append("return ").BeginDelimitedList(delimiter: " &&", closeToken: ");"))
                {
                    foreach (var property in context.ValueProperties)
                    {
                        // Generic fields may hold null when their type argument is a reference type.
                        writer.Append(
                            $"global::System.Collections.Generic.EqualityComparer<{property.TypeName}>.Default.Equals({property.FieldName}, other.{property.FieldName})");
                    }

                    if (context.HasReferenceTypes)
                    {
                        writer.Append($"Equals({StateRefField}, other.{StateRefField})");
                    }
                }
            }

            writer.WriteEqualsOverride(StateStructType, "otherState");
        }

        private void WriteEqualsOverride(string type, string otherVariable)
        {
            using (writer.AppendLine("public override bool Equals(object? other)").BeginBlock())
            {
                writer.WriteReturnIf($"other is not {type} {otherVariable}", "return false;");
                writer.AppendLine($"return Equals({otherVariable});");
            }
        }
    }
}