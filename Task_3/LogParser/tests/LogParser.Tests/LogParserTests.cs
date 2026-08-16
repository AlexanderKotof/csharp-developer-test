using CSharpDeveloperTest.Task_3.LogParser.Parsing;

namespace CSharpDeveloperTest.Task_3.LogParser.Tests;

public class LogParserTests
{
    private readonly ILogParser _compositeParser = new CompositeLogParser(
        new ILogParser[] { new Format1Parser(), new Format2Parser() }
        );

    [Fact]
    public void TryParse_Format1_ValidLine_ReturnsTrue()
    {
        string line = "10.03.2025 15:14:49.523 INFORMATION Версия программы: '3.4.0.48729'";
        bool result = _compositeParser.TryParse(line, out var record);

        Assert.True(result);
        Assert.NotNull(record);
        Assert.Equal("10-03-2025", record!.Date.ToString("dd-MM-yyyy"));
        Assert.Equal("15:14:49.523", record.Time);
        Assert.Equal("INFO", record.LogLevel);
        Assert.Equal("DEFAULT", record.CallerMethod);
        Assert.Equal("Версия программы: '3.4.0.48729'", record.Message);
    }

    [Fact]
    public void TryParse_Format2_PipesInMessage_HandlesCorrectly()
    {
        string line = "2025-03-10 15:14:51.5882| WARN|11|MobileComputer.GetDeviceId| Ошибка | Код: 500";
        bool result = _compositeParser.TryParse(line, out var record);

        Assert.True(result);
        Assert.NotNull(record);
        Assert.Equal("WARN", record!.LogLevel);
        Assert.Equal("MobileComputer.GetDeviceId", record.CallerMethod);
        Assert.Equal("Ошибка | Код: 500", record.Message); // Символ | сохранился
    }

    [Fact]
    public void TryParse_Format2_ValidLine_ReturnsTrue()
    {
        string line = "2025-03-10 15:14:51.5882| INFO|11|MobileComputer.GetDeviceId| Код устройства: '@MINDEO-M40-D-410244015546'";
        bool result = _compositeParser.TryParse(line, out var record);

        Assert.True(result);
        Assert.NotNull(record);
        Assert.Equal("INFO", record!.LogLevel);
        Assert.Equal("MobileComputer.GetDeviceId", record.CallerMethod);
        Assert.Equal("Код устройства: '@MINDEO-M40-D-410244015546'", record.Message);
    }

    [Fact]
    public void TryParse_Format2_EmptyMethod_FallbackToDefault()
    {
        string line = "2025-03-10 15:14:51.5882| INFO|11|| Сообщение";
        bool result = _compositeParser.TryParse(line, out var record);

        Assert.True(result);
        Assert.Equal("DEFAULT", record!.CallerMethod);
    }

    [Fact]
    public void TryParse_InvalidLine_ReturnsFalse()
    {
        string line = "This is not a valid log line";
        bool result = _compositeParser.TryParse(line, out var record);

        Assert.False(result);
        Assert.Null(record);
    }

    [Fact]
    public void TryParse_InvalidCharacters_ReturnsTrue()
    {
        string line =
            "\uFEFF2025-03-10 15:14:51.5882| INFO|11|MobileComputer.GetDeviceId| Код устройства: '@MINDEO-M40-D-410244015546'\uFEFF";
        bool result = _compositeParser.TryParse(line, out var record);

        Assert.True(result);
        Assert.NotNull(record);
    }

    [Fact]
    public void TryParse_MixedSpaces_ReturnsTrue()
    {
        string line =
            "   2025-03-10   15:14:51.5882 | INFO|11| MobileComputer.GetDeviceId|  Код устройства:   сообщение";
        bool result = _compositeParser.TryParse(line, out var record);

        Assert.True(result);
        Assert.NotNull(record);
    }
}
