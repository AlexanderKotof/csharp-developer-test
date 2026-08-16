using System.Diagnostics.CodeAnalysis;
using CSharpDeveloperTest.Task_3.LogParser.Models;

namespace CSharpDeveloperTest.Task_3.LogParser.Parsing;

public interface ILogParser
{
    bool TryParse(string rawLine, [NotNullWhen(true)] out LogRecord? record);
}
