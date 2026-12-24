using System.Collections.Concurrent;
using System.Text;

// ReSharper disable ConvertToPrimaryConstructor

namespace Exhaustive;

internal partial class CodeWriter
{
    private static readonly ConcurrentDictionary<int, string> IndentCache = [];

    private readonly StringBuilder _sb = new();
    private int _indent;
    private int _trailingLineBreaks;
    private readonly Stack<CodeWriterContext> _contextStack = [];
    private bool _contextActive;

    private record struct PendingContent(string Content, bool PreventEmptyLines, int TrailingLineBreaks);

    public string GetText() => _sb.ToString();

    private CodeWriterContext? CurrentContext => _contextStack.Count > 0
        ? _contextStack.Peek()
        : null;

    public CodeWriter Append(string content, bool preventEmptyLines = false)
    {
        AppendCore(content, preventEmptyLines);
        return this;
    }

    public CodeWriter AppendLine(string content = "", int lineBreakCount = 1, bool preventEmptyLines = false)
    {
        AppendCore(content, preventEmptyLines, lineBreakCount);
        return this;
    }

    private void AppendCore(string content, bool preventEmptyLines, int trailingLineBreakCount = 0)
    {
        var pending = new PendingContent(content, preventEmptyLines, trailingLineBreakCount);

        var currentContext = CurrentContext;
        var enteringContext = !_contextActive && currentContext is not null;

        if (enteringContext)
        {
            RunInContext(() =>
            {
                currentContext!.Append(pending);
            });
        }
        else
        {
            Append(pending);
        }
    }

    private void Append(PendingContent pending)
    {
        var leadingLineBreaks = _trailingLineBreaks;

        (string content, bool preventEmptyLines, int trailingLineBreaks) = pending;

        if (content.Length > 0)
        {
            AppendLineBreaks(leadingLineBreaks, preventEmptyLines);
            leadingLineBreaks = 0;

            _sb.Append(content);
        }

        leadingLineBreaks += trailingLineBreaks;

        _trailingLineBreaks = leadingLineBreaks;
    }

    private void AppendLineBreaks(int count, bool preventEmptyLines)
    {
        var lineBreaks = Math.Min(
            count, preventEmptyLines
                ? 1
                : 2);

        for (var i = 0; i < lineBreaks; i++)
        {
            _sb.AppendLine();
        }

        if (lineBreaks > 0)
        {
            _sb.Append(GetIndent(_indent));
        }

        _trailingLineBreaks = 0;
    }

    public CodeWriter Indent()
    {
        _indent++;
        return this;
    }

    public CodeWriter Unindent()
    {
        _indent--;
        return this;
    }

    private void RunInContext(Action contextAction)
    {
        var contextWasActive = _contextActive;
        _contextActive = true;

        contextAction();

        _contextActive = contextWasActive;
    }

    private TContext PushContext<TContext>(TContext context)
        where TContext : CodeWriterContext
    {
        _contextStack.Push(context);

        RunInContext(() =>
        {
            context.BeginContext();
        });

        return context;
    }

    internal CodeWriter PopContext()
    {
        var context = _contextStack.Pop();

        RunInContext(() =>
        {
            context.EndContext();
        });

        return this;
    }

    private static string GetIndent(int level) => IndentCache.GetOrAdd(
        level,
        static (indent) => indent > 0
            ? string.Join("", Enumerable.Range(0, indent).Select(_ => "    "))
            : string.Empty);


    private abstract class CodeWriterContext : IDisposable
    {
        protected CodeWriter Writer { get; }

        protected CodeWriterContext(CodeWriter writer)
        {
            Writer = writer;
        }

        public void Dispose()
        {
            Writer.PopContext();
        }

        public virtual void BeginContext() { }
        public virtual void EndContext() { }

        public virtual void Append(PendingContent content)
        {
            Writer.Append(content);
        }
    }
}

internal class GroupedLinesWriter(CodeWriter writer) : IDisposable
{
    private bool _isEmpty = true;

    public GroupedLinesWriter WriteLineGroup(Action<CodeWriter> writeAction)
    {
        if (!_isEmpty)
        {
            writer.AppendLine();
        }

        writeAction(writer);

        _isEmpty = false;

        return this;
    }

    public void Dispose()
    {
    }
}