using System.Text;
// ReSharper disable ConvertToPrimaryConstructor

namespace Exhaustive;

internal class CodeWriter
{
    private readonly StringBuilder _sb = new();
    private int _indent;
    private int _lineBreaks;
    private readonly Stack<CodeWriterContext> _contextStack = [];
    private PendingContent _pendingContent;
    private bool _contextActive;

    private record struct PendingContent(string Content, bool PreventEmptyLines, int LineBreakCount);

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
        var previousPendingContent = _pendingContent;
        _pendingContent = new PendingContent(content, preventEmptyLines, lineBreakCount);

        var currentContext = CurrentContext;
        if (!_contextActive && currentContext is not null)
        {
            RunInContext(() =>
            {
                currentContext.OnAppend(content);
            });
        }
        else
        {
            AppendPendingContent();
        }

        _pendingContent = previousPendingContent;
    }

    internal void AppendPendingContent()
    {
        (string content, bool preventEmptyLines, int lineBreakCount) = _pendingContent;

        if (content.Length > 0)
        {
            AppendLineBreaks(preventEmptyLines);
            _sb.Append(content);
        }

        _lineBreaks += lineBreakCount;
    }

    private void AppendLineBreaks(bool preventEmptyLines)
    {
        var lineBreaks = !preventEmptyLines
                ? _lineBreaks
                : Math.Min(_lineBreaks, 1);

        for (var i = 0; i < lineBreaks; i++)
        {
            _sb.AppendLine();
        }

        if (lineBreaks > 0)
        {
            AppendIndent();
        }

        _lineBreaks = 0;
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

    public IDisposable BeginBlock(string openToken = "{", string closeToken = "}")
    {
        return PushContext(new BlockContext(this, openToken, closeToken));
    }

    public IDisposable BeginDelimitedList(string delimiter = ",", string openToken = "(",
        string closeToken = ")")
    {
        return PushContext(new DelimitedContext(this, openToken, closeToken, delimiter));
    }

    private void RunInContext(Action contextAction)
    {
        var contextWasActive = _contextActive;
        _contextActive = true;

        contextAction();

        _contextActive = contextWasActive;
    }

    internal TContext PushContext<TContext>(TContext context)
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
}

internal abstract class CodeWriterContext : IDisposable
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

internal class BlockContext : CodeWriterContext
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

internal class DelimitedContext : CodeWriterContext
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

    public override void OnAppend(string content)
    {
        if (!_isEmpty)
        {
            Writer.AppendLine(_delimiter);
        }

        base.OnAppend(content);

        _isEmpty = false;
    }

    public override void EndContext()
    {
        Writer
            .Unindent()
            .AppendLine(_closeToken);
    }
}