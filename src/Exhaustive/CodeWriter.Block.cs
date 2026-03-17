namespace Exhaustive;

internal partial class CodeWriter
{
    public IDisposable BeginBlock(string openToken = "{", string closeToken = "}") =>
        PushContext(new BlockContext(this, openToken, closeToken));

    private class BlockContext : CodeWriterContext
    {
        private string OpenToken { get; }
        private readonly string _closeToken;

        public BlockContext(CodeWriter writer, string openToken, string closeToken) : base(writer)
        {
            OpenToken = openToken;
            _closeToken = closeToken;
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
        }
    }
}