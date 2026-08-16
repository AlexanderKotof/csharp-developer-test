using System.Globalization;
using CSharpDeveloperTest.Task_3.LogParser.Models;

namespace CSharpDeveloperTest.Task_3.LogParser.Formatting;

public class TabDelimitedLogFormatter : ILogFormatter
{
    private readonly string _dateFormat;

    public TabDelimitedLogFormatter(string dateFormat = "dd-MM-yyyy")
    {
        _dateFormat = dateFormat;
    }

    public string Format(LogRecord record)
    {
        string dateStr = record.Date.ToString(_dateFormat, CultureInfo.InvariantCulture);
        return $"{dateStr}\t{record.Time}\t{record.LogLevel}\t{record.CallerMethod}\t{record.Message}";
    }
}
