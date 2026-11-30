using System.Text;

namespace Highbyte.DotNet6502.Monitor;

/// <summary>Routes command-line help and errors to the embedded monitor, one line at a time.</summary>
public sealed class MonitorConsole(MonitorBase monitor) : TextWriter
{
    private readonly StringBuilder _line = new();

    public override Encoding Encoding => Encoding.Unicode;

    public override void Write(char value)
    {
        if (value == '\n')
        {
            var line = _line.ToString().TrimEnd('\r');
            monitor.WriteOutput(line.Replace("DotNet6502Monitor ", "").TrimEnd());
            _line.Clear();
        }
        else
            _line.Append(value);
    }
}
