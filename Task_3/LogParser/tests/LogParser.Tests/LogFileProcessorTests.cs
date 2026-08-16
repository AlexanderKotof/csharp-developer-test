using CSharpDeveloperTest.Task_3.LogParser.Formatting;
using CSharpDeveloperTest.Task_3.LogParser.Parsing;
using CSharpDeveloperTest.Task_3.LogParser.Processing;

namespace CSharpDeveloperTest.Task_3.LogParser.Tests;

public class LogFileProcessorTests
{
    [Fact]
    public async Task ProcessFileAsync_MixedLogs_SeparatesValidAndInvalid()
    {
        // Arrange
        var inputPath = Path.GetTempFileName();
        var outputPath = Path.GetTempFileName();
        var problemsPath = Path.GetTempFileName();

        var lines = new[]
        {
            "10.03.2025 15:14:49.523 INFO Test",
            "GARBAGE DATA",
            "2025-03-10 15:14:51.5882| ERROR|11|Method| Error msg"
        };
        await File.WriteAllLinesAsync(inputPath, lines);

        var parsers = new ILogParser[] { new Format1Parser(), new Format2Parser() };
        var processor = new LogFileProcessor(
            new CompositeLogParser(parsers),
            new TabDelimitedLogFormatter("dd-MM-yyyy"));

        // Act
        await processor.ProcessFileAsync(inputPath, outputPath, problemsPath);

        // Assert
        var outputLines = await File.ReadAllLinesAsync(outputPath);
        var problemLines = await File.ReadAllLinesAsync(problemsPath);

        Assert.Equal(2, outputLines.Length);
        Assert.Single(problemLines);
        Assert.Equal("GARBAGE DATA", problemLines[0]);

        // Cleanup
        File.Delete(inputPath); File.Delete(outputPath); File.Delete(problemsPath);
    }
}
