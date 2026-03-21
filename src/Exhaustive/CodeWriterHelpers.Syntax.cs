namespace Exhaustive;

internal delegate void WriteParametersDelegate<in TState>(ParameterWriter writer, TState state);

internal static partial class CodeWriterHelpers
{
    extension(CodeWriter writer)
    {
        public void WriteMethod<TState>(TState state, string? modifiers, string methodName,
            WriteParametersDelegate<TState>? writeParameters,
            Action<CodeWriter, TState> writeBody)
        {
            if (!string.IsNullOrEmpty(modifiers))
            {
                writer.Append(modifiers + " ");
            }

            writer.Append(methodName);

            using (writer.BeginDelimitedList())
            {
                if (writeParameters is not null)
                {
                    writeParameters.Invoke(new ParameterWriter(writer), state);
                }
            }

            using (writer.BeginBlock())
            {
                writeBody.Invoke(writer, state);
            }
        }
    }
}

internal readonly ref struct ParameterWriter(CodeWriter writer)
{
    public void WriteParameter(string type, string parameterName, string? @default = null)
    {
        var syntax = $"{type} {parameterName}";
        if (!string.IsNullOrEmpty(@default))
        {
            syntax += $" = {@default}";
        }

        writer.Append(syntax);
    }
}