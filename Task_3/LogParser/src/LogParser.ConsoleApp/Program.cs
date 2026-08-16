using CSharpDeveloperTest.Task_3.LogParser.Formatting;
using CSharpDeveloperTest.Task_3.LogParser.Parsing;
using CSharpDeveloperTest.Task_3.LogParser.Processing;

namespace CSharpDeveloperTest.Task_3.LogParser.ConsoleApp;

public class Program
{
    public static async Task Main(string[] args)
    {
        var parsers = new ILogParser[] { new Format1Parser(), new Format2Parser() };
        var compositeParser = new CompositeLogParser(parsers);
        var formatter = new TabDelimitedLogFormatter("dd-MM-yyyy");
        var processor = new LogFileProcessor(compositeParser, formatter);

        Console.WriteLine("Для старта анализа введите путь к входному файлу (по умолчанию: logs.txt):");

        // Читаем ввод и обрабатываем пустую строку (нажатый Enter)
        string? rawInput = Console.ReadLine();
        string inputPath = string.IsNullOrWhiteSpace(rawInput) ? "logs.txt" : rawInput.Trim();

        // Убираем кавычки, если пользователь скопировал путь из проводника Windows ("C:\path\to\file.txt")
        inputPath = inputPath.Trim('"');

        // Получаем абсолютный путь
        string fullInputPath = Path.GetFullPath(inputPath);
        string outputFolderPath = Path.GetDirectoryName(fullInputPath) ?? Directory.GetCurrentDirectory();

        string outputPath = Path.Combine(outputFolderPath, "output.txt");
        string problemsPath = Path.Combine(outputFolderPath, "problems.txt");

        // Проверяем входной файл перед началом работы
        if (!File.Exists(fullInputPath))
        {
            Console.WriteLine($"Ошибка: Не найден файл по пути '{fullInputPath}'.");
            return;
        }

        // Проверяем/создаем выходные файлы (Fail Fast)
        if (!EnsureOutputFilesReady(outputPath, problemsPath))
        {
            return;
        }

        Console.WriteLine("Начинаю обработку...");

        try
        {
            await processor.ProcessFileAsync(fullInputPath, outputPath, problemsPath);
            Console.WriteLine($"Обработка успешно завершена!\nOutput: '{outputPath}'\nProblems: '{problemsPath}'");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Критическая ошибка во время обработки: {ex.Message}");
        }
    }

    /// <summary>
    /// Проверяет существование выходных файлов и права на запись.
    /// Возвращает true, если все готово к работе, false - если есть проблемы с правами.
    /// </summary>
    private static bool EnsureOutputFilesReady(params string[] filePaths)
    {
        foreach (var filePath in filePaths)
        {
            try
            {
                if (!File.Exists(filePath))
                {
                    // Создаем пустой файл, если его нет
                    using (File.Create(filePath))
                    {
                    }

                    Console.WriteLine($"Создан выходной файл: {filePath}");
                }
                else
                {
                    // Fail Fast: Файл существует. Проверяем, есть ли у нас права на запись.
                    // Если файл Read-Only или заблокирован - узнаем об этом сразу.
                    using (File.Open(filePath, FileMode.Open, FileAccess.Write, FileShare.ReadWrite))
                    {
                    }

                    Console.WriteLine($"Файл существует и доступен для записи: {filePath}");
                }
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine(
                    $"Ошибка доступа: Нет прав на создание или изменение файла '{filePath}'. Проверьте атрибуты (Read-Only).");
                return false;
            }
            catch (IOException ex)
            {
                Console.WriteLine(
                    $"Ошибка I/O: Файл '{filePath}' заблокирован другим процессом или недоступен. ({ex.Message})");
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
                return false;
            }
        }

        return true;
    }
}
