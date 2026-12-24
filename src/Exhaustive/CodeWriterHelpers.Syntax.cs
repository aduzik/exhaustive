namespace Exhaustive;

internal delegate void WriteParametersDelegate(ParameterWriter writer);

internal static partial class CodeWriterHelpers
{
    extension(CodeWriter writer)
    {
        public void WriteMethod(string modifiers, string methodName,
            WriteParametersDelegate? writeParameters,
            Action<CodeWriter> writeBody)
        {
            writer.Append($"{modifiers} {methodName}");

            using (writer.BeginDelimitedList())
            {
                writeParameters?.Invoke(new ParameterWriter(writer));
            }

            using (writer.BeginBlock())
            {
                writeBody.Invoke(writer);
            }
        }

        /// <summary>
        /// Writes an <c>if</c> statement that returns early.
        /// </summary>
        public void WriteReturnIf(string condition, string returnStatement = "return;")
        {
            using (writer.AppendLine($"if ({condition})").BeginBlock())
            {
                writer.AppendLine(returnStatement);
            }
        }
    }
}

internal readonly ref struct ParameterWriter(CodeWriter writer)
{
    public void WriteParameter(string type, string parameterName) =>
        writer.Append($"{type} {parameterName}");
}