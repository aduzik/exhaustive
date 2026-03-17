using System.Collections.Immutable;
using System.Text;
// ReSharper disable ConvertToPrimaryConstructor

namespace Exhaustive;

internal partial class CodeWriter
{
    private readonly StringBuilder _sb = new();
    private int _indent;
    private int _trailingLineBreaks;
    private readonly Stack<CodeWriterContext> _contextStack = [];
    private ImmutableArray<PendingContent> _pendingContent = ImmutableArray<PendingContent>.Empty;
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

    private void AppendCore(string content, bool preventEmptyLines, int lineBreakCount = 0)
    {
        var pendingContext = new PendingContent(content, preventEmptyLines, lineBreakCount);

        var currentContext = CurrentContext;
        var enteringContext = !_contextActive && currentContext is not null;

        if (enteringContext)
        {
            _pendingContent = _pendingContent.Add(pendingContext);

            RunInContext(() =>
            {
                currentContext!.OnAppend(content);
            });
        }
        else
        {
            var savedPending = _pendingContent;
            _pendingContent = [pendingContext];
            AppendPendingContent();
            _pendingContent = savedPending;
        }
    }

    internal void AppendPendingContent()
    {
        var leadingLineBreaks = _trailingLineBreaks;

        foreach (var pending in _pendingContent)
        {
            (string content, bool preventEmptyLines, int trailingLineBreaks) = pending;

            if (content.Length > 0)
            {
                AppendLineBreaks(leadingLineBreaks, preventEmptyLines);
                leadingLineBreaks = 0;

                _sb.Append(content);
            }

            leadingLineBreaks += trailingLineBreaks;
        }

        _pendingContent = ImmutableArray<PendingContent>.Empty;
        _trailingLineBreaks = leadingLineBreaks;
    }

    private void AppendLineBreaks(int count, bool preventEmptyLines)
    {
        var lineBreaks = !preventEmptyLines
                ? count
                : Math.Min(count, 1);

        for (var i = 0; i < lineBreaks; i++)
        {
            _sb.AppendLine();
        }

        if (lineBreaks > 0)
        {
            AppendIndent();
        }

        _trailingLineBreaks = 0;
    }

    private void AppendIndent()
    {
        if (_indent > 0)
        {
            _sb.Append(GetIndent());
        }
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

    private string GetIndent() => string.Join("", Enumerable.Range(0, _indent).Select(_ => "    "));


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
        public virtual void OnAppend(string content)
        {
            Writer.AppendPendingContent();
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