namespace Exhaustive;

internal partial class CodeWriter
{
    public IDisposable BeginBlock(string openToken = "{", string closeToken = "}", bool trailingBlankLine = false) =>
        PushContext(new BlockContext(this, openToken, closeToken, trailingBlankLine));

    private class BlockContext : CodeWriterContext
    {
        private string OpenToken { get; }
        private readonly string _closeToken;
        private readonly bool _trailingBlankLine;

        public BlockContext(CodeWriter writer, string openToken, string closeToken, bool trailingBlankLine) : base(writer)
        {
            OpenToken = openToken;
            _closeToken = closeToken;
            _trailingBlankLine = trailingBlankLine;
        }

        public override void BeginContext()
        {
            Writer
                .AppendLine(OpenToken)
                .Indent();
        }

        public override void EndContext()
        {
            Writer
                .Unindent()
                .AppendLine(_closeToken, preventEmptyLines: true);

            if (_trailingBlankLine)
            {
                Writer.AppendLine();
            }
        }
    }
}