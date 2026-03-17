namespace Exhaustive;

internal interface IGroupedLinesContext : IDisposable
{
    IGroupedLinesContext WriteGrouped(Action<CodeWriter> writeAction);
}

internal partial class CodeWriter
{
    public IGroupedLinesContext BeginGroupedLines() =>
        PushContext(new GroupedLinesContext(this));

    private class GroupedLinesContext : CodeWriterContext, IGroupedLinesContext
    {
        private bool _inGroup;
        private bool _firstGroup = true;
        private readonly List<PendingContent> _groupedLines = [];

        public GroupedLinesContext(CodeWriter writer) : base(writer) { }

        public IGroupedLinesContext WriteGrouped(Action<CodeWriter> writeAction)
        {
            if (_inGroup)
            {
                throw new InvalidOperationException();
            }

            _inGroup = true;
            writeAction(Writer);
            _inGroup = false;

            if (_groupedLines.Count == 0)
            {
                return this;
            }

            if (!_firstGroup)
            {
                Writer.AppendLine(lineBreakCount: 2);
            }

            foreach (var pending in _groupedLines)
            {
                Writer.Append(pending);
            }
            _groupedLines.Clear();

            _firstGroup = false;

            return this;
        }

        public override void Append(PendingContent content)
        {
            if (!_inGroup)
            {
                Writer.Append(content);
                return;
            }

            _groupedLines.Add(content);
        }
    }
}