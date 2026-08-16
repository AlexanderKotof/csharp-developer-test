using System.Text.RegularExpressions;

namespace CSharpDeveloperTest.Task_3.LogParser.Normalization;

public static class LogNormalizer
{
    private static readonly Regex WhitespaceRegex = new Regex(@"\s+", RegexOptions.Compiled);

    /// <summary>
    /// Нормализуем уровень лога
    /// </summary>
    /// <param name="level"></param>
    /// <returns></returns>
    /// <exception cref="ArgumentException"></exception>
    public static string NormalizeLogLevel(string level)
    {
        if (string.IsNullOrWhiteSpace(level))
            throw new ArgumentException("Log level cannot be empty.", nameof(level));

        return level.ToUpperInvariant() switch
        {
            "INFO" or "INFORMATION" => "INFO",
            "WARN" or "WARNING" => "WARN",
            "ERROR" => "ERROR",
            "DEBUG" => "DEBUG",
            _ => throw new ArgumentException($"Unknown log level: '{level}'")
        };
    }

    /// <summary>
    /// Заменяем любые пробельные символы (включая неразрывные \u00A0 и табуляции) на обычные пробелы
    /// </summary>
    /// <param name="line"></param>
    /// <returns></returns>
    public static string NormalizeSpaces(string line)
    {
        return WhitespaceRegex.Replace(line, " ");
    }
}
