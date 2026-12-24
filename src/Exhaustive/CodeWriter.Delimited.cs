namespace Exhaustive;

internal partial class CodeWriter
{
    public IDisposable BeginDelimitedList(string delimiter = ",", string openToken = "(",
        string closeToken = ")", bool appendStatementTerminator = false) =>
        PushContext(new DelimitedContext(this, openToken, closeToken, delimiter, appendStatementTerminator));

    private class DelimitedContext(CodeWriter writer, string openToken, string closeToken, string delimiter, bool appendStatementTerminator)
        : CodeWriterContext(writer)
    {
        private bool _isEmpty = true;

        public override void BeginContext()
        {
            Writer
                .Append(openToken)
                .Indent();
        }

        public override void Append(PendingContent content)
        {
            if (!_isEmpty)
            {
                Writer.AppendLine(delimiter);
            }
            else
            {
                Writer.AppendLine();
            }

            Writer.Append(content);

            _isEmpty = false;
        }

        public override void EndContext()
        {
            Writer
                .Unindent()
                .Append(closeToken);

            if (appendStatementTerminator)
            {
                Writer.Append(";");
            }

            Writer.AppendLine();
        }
    }
}