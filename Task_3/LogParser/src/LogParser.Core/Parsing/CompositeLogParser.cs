using System.Diagnostics.CodeAnalysis;
using CSharpDeveloperTest.Task_3.LogParser.Models;

namespace CSharpDeveloperTest.Task_3.LogParser.Parsing;

public class CompositeLogParser : ILogParser
{
    private readonly IEnumerable<ILogParser> _parsers;

    public CompositeLogParser(ILogParser[] parsers) => _parsers = parsers;

    public bool TryParse(string rawLine, [NotNullWhen(true)] out LogRecord? record)
    {
        foreach (var parser in _parsers)
        {
            if (parser.TryParse(rawLine, out record)) return true;
        }
        record = null;
        return false;
    }
}
