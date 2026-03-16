using System.Text;

namespace Exhaustive;

internal class CodeWriter
{
    private readonly StringBuilder _sb = new();
    private int _indent;
    private int _lineBreaks;

    public string GetText() => _sb.ToString();

    public CodeWriter Append(string content, bool preventEmptyLines = false)
    {
        if (content.Length == 0)
        {
            return this;
        }

        AppendLineBreaks(preventEmptyLines);
        _sb.Append(content);

        return this;
    }

    public CodeWriter AppendLine(string content = "", int count = 1, bool preventEmptyLines = false)
    {
        if (content.Length == 0)
        {
            _lineBreaks += count;
            return this;
        }

        AppendLineBreaks(preventEmptyLines);
        _sb.Append(content);

        _lineBreaks = count;

        return this;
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

    private CodeWriter AppendIndent()
    {
        if (_indent > 0)
        {
            _sb.Append(GetIndent());
        }

        return this;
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

    public IDisposable BeginBlock(string heading = "", string openToken = "{", string closeToken = "}", bool continuePreviousLine = false)
    {
        return BeginBlock([heading], openToken, closeToken, continuePreviousLine);
    }

    public IDisposable BeginBlock(IEnumerable<string> heading, string openToken = "{", string closeToken = "}", bool continuePreviousLine = false)
    {
        var firstLine = true;
        foreach (var line in heading)
        {
            if (firstLine && continuePreviousLine)
            {
                Append(line);
            }
            else
            {
                AppendLine(line);
            }

            firstLine = false;
        }

        AppendLine(openToken);
        Indent();

        return new IndentedBlock(this, closeToken);
    }

    private string GetIndent() => string.Join("", Enumerable.Range(0, _indent).Select(_ => "    "));

    private class IndentedBlock(CodeWriter writer, string closeToken) : IDisposable
    {
        public void Dispose()
        {
            writer.Unindent();
            writer.AppendLine(closeToken, preventEmptyLines: true);
        }
    }
}