namespace CSharpDeveloperTest.Task_3.LogParser.Processing;

public interface ILogProcessor
{
    Task ProcessFileAsync(string inputPath, string outputPath, string problemsPath, CancellationToken ct = default);
}
