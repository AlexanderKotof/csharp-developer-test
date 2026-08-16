using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using CSharpDeveloperTest.Task_3.LogParser.Models;
using CSharpDeveloperTest.Task_3.LogParser.Normalization;

namespace CSharpDeveloperTest.Task_3.LogParser.Parsing;

public class Format2Parser : ILogParser
{
    public bool TryParse(string rawLine, [NotNullWhen(true)] out LogRecord? record)
    {
        record = null;

        string line = rawLine.Trim().Trim('\uFEFF');
        if (string.IsNullOrWhiteSpace(line))
            return false;

        string normalizedLine = LogNormalizer.NormalizeSpaces(line);

        var parts = normalizedLine.Split('|');
        if (parts.Length < 5)
            return false;

        var dateTimeParts = parts[0].Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (dateTimeParts.Length != 2)
            return false;

        if (!DateTime.TryParseExact(dateTimeParts[0], "yyyy-MM-dd", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out DateTime date))
            return false;

        string normalizedLevel;
        try
        {
            normalizedLevel = LogNormalizer.NormalizeLogLevel(parts[1].Trim());
        }
        catch
        {
            return false;
        }

        string callerMethod = string.IsNullOrWhiteSpace(parts[3]) ? "DEFAULT" : parts[3].Trim();

        // Сообщение может содержать символ '|', поэтому склеиваем оставшиеся части обратно
        string message = string.Join("|", parts.Skip(4)).Trim();

        record = new LogRecord
        {
            Date = date,
            Time = dateTimeParts[1],
            LogLevel = normalizedLevel,
            CallerMethod = callerMethod,
            Message = message,
        };
        return true;
    }
}
