namespace Exhaustive;

internal partial class CodeWriter
{
    public CodeWriter WriteIndented(Action<CodeWriter> writeAction)
    {
        var context = new IndentedLinesContext(this);
        PushContext(context);
        writeAction.Invoke(this);
        PopContext();

        return this;
    }

    private class IndentedLinesContext : CodeWriterContext
    {
        public IndentedLinesContext(CodeWriter writer)
            : base(writer) { }

        public override void BeginContext()
        {
            Writer.Indent();
        }

        public override void EndContext()
        {
            Writer.Unindent();
        }
    }
}