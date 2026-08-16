using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using CSharpDeveloperTest.Task_3.LogParser.Models;
using CSharpDeveloperTest.Task_3.LogParser.Normalization;

namespace CSharpDeveloperTest.Task_3.LogParser.Parsing;

public class Format1Parser : ILogParser
{
    public bool TryParse(string rawLine, [NotNullWhen(true)] out LogRecord? record)
    {
        record = null;

        string line = rawLine.Trim().Trim('\uFEFF');
        if (string.IsNullOrWhiteSpace(line))
            return false;

        string normalizedLine = LogNormalizer.NormalizeSpaces(line);

        // Разбиваем строку максимум на 4 части: Дата, Время, Уровень, Сообщение.
        var parts = normalizedLine.Split(' ', 4, StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length < 4)
            return false;

        if (!DateTime.TryParseExact(parts[0], "dd.MM.yyyy", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out DateTime date))
            return false;

        string normalizedLevel;
        try
        {
            normalizedLevel = LogNormalizer.NormalizeLogLevel(parts[2]);
        }
        catch
        {
            return false;
        }

        record = new LogRecord
        {
            Date = date,
            Time = parts[1],
            LogLevel = normalizedLevel,
            CallerMethod = "DEFAULT", // В Формате 1 метода нет
            Message = parts[3],
        };
        return true;
    }
}
