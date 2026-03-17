namespace Exhaustive;

internal partial class CodeWriter
{
    public IDisposable BeginDelimitedList(string delimiter = ",", string openToken = "(",
        string closeToken = ")") =>
        PushContext(new DelimitedContext(this, openToken, closeToken, delimiter));

    private class DelimitedContext : CodeWriterContext
    {
        private bool _isEmpty = true;
        private readonly string _openToken;
        private readonly string _closeToken;
        private readonly string _delimiter;

        public DelimitedContext(CodeWriter writer, string openToken, string closeToken, string delimiter)
            : base(writer)
        {
            _openToken = openToken;
            _closeToken = closeToken;
            _delimiter = delimiter;
        }

        public override void BeginContext()
        {
            Writer
                .AppendLine(_openToken)
                .Indent();
        }

        public override void Append(PendingContent content)
        {
            if (!_isEmpty)
            {
                Writer.AppendLine(_delimiter);
            }

            Writer.Append(content);

            _isEmpty = false;
        }

        public override void EndContext()
        {
            Writer
                .Unindent()
                .AppendLine(_closeToken);
        }
    }
}