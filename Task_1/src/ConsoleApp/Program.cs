using CSharpDeveloperTest.Task_1.StringCompressor;

namespace CSharpDeveloperTest.Task_1.ConsoleApp;

public class Program
{
    private static readonly IStringCompressor _compressor = new StringLengthCompressor();

    public static void Main()
    {
        while (true)
        {
            Console.WriteLine("Введите строку для сжатия (или 'exit' для выхода):");
            string? input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input) || input.Equals("exit", StringComparison.OrdinalIgnoreCase))
                break;

            try
            {
                string compressed = _compressor.Compress(input);
                string decompressed = _compressor.Decompress(compressed);

                Console.WriteLine($"Сжатая строка: {compressed}");
                Console.WriteLine($"Распакованная: {decompressed}");
                Console.WriteLine($"Совпадает с оригиналом: {input == decompressed}\n");
            }
            catch (Exception ex)
            {
                Console.WriteLine($" * Ошибка: {ex.Message}\n");
            }
        }
    }
}
