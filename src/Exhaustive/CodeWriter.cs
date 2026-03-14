using System.Text;

namespace Exhaustive;

internal class CodeWriter
{
    private readonly StringBuilder _sb = new();
    private int _indent;
    private bool _startOfLine = true;

    public string GetText() => _sb.ToString();

    public void Append(string content)
    {
        if (_startOfLine)
        {
            _sb.Append(GetIndent());
        }

        _sb.Append(content);
        _startOfLine = _startOfLine && content.Length > 0;
    }

    public void AppendLine(string content = "")
    {
        if (_startOfLine)
        {
            _sb.Append(GetIndent());
        }

        _sb.AppendLine(content);
        _startOfLine = true;
    }

    public void Indent() => _indent++;
    public void Unindent() => _indent--;

    public IDisposable BeginBlock(string heading, string openToken = "{", string closeToken = "}")
    {
        return BeginBlock([heading], openToken, closeToken);
    }

    public IDisposable BeginBlock(IEnumerable<string> heading, string openToken = "{", string closeToken = "}")
    {
        if (!_startOfLine)
        {
            _sb.AppendLine();
        }

        foreach (var line in heading)
        {
            AppendLine(line);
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
            if (!writer._startOfLine)
            {
                writer.AppendLine();
            }

            writer.Unindent();

            writer.AppendLine(closeToken);
        }
    }
}