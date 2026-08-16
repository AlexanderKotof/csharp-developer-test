using System.Text;
using CSharpDeveloperTest.Task_3.LogParser.Formatting;
using CSharpDeveloperTest.Task_3.LogParser.Parsing;

namespace CSharpDeveloperTest.Task_3.LogParser.Processing;

public class LogFileProcessor : ILogProcessor
{
    private readonly ILogParser _parser;
    private readonly ILogFormatter _formatter;

    public LogFileProcessor(ILogParser parser, ILogFormatter formatter)
    {
        _parser = parser;
        _formatter = formatter;
    }

    public async Task ProcessFileAsync(string inputPath, string outputPath, string problemsPath, CancellationToken ct = default)
    {
        await using var writer = new StreamWriter(outputPath);
        await using var problemWriter = new StreamWriter(problemsPath);

        using var reader = new StreamReader(inputPath, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));

        while (await reader.ReadLineAsync(ct) is { } line)
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                // Пустые строки тоже считаем невалидными
                await problemWriter.WriteLineAsync(line);
                continue;
            }

            if (_parser.TryParse(line, out var record))
            {
                var formattedLog = _formatter.Format(record);
                await writer.WriteLineAsync(formattedLog);
            }
            else
            {
                // Исходный формат для невалидных строк
                await problemWriter.WriteLineAsync(line);
            }
        }
    }
}
