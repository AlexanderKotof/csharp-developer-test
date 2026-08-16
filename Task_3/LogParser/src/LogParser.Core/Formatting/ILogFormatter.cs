using CSharpDeveloperTest.Task_3.LogParser.Models;

namespace CSharpDeveloperTest.Task_3.LogParser.Formatting;

public interface ILogFormatter
{
    string Format(LogRecord record);
}
