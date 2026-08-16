namespace CSharpDeveloperTest.Task_3.LogParser.Models;

public class LogRecord
{
    public required DateTime Date { get; init; }
    public required string Time { get; init; }
    public required string LogLevel { get; init; }
    public required string CallerMethod { get; init; }
    public required string Message { get; init; }
}
