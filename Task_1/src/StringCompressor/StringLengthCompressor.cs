using System.Text;

namespace CSharpDeveloperTest.Task_1.StringCompressor;

public class StringLengthCompressor : IStringCompressor
{
    public string Compress(string input)
    {
        ArgumentNullException.ThrowIfNullOrEmpty(input);

        ValidateInput(input);

        var sb = new StringBuilder(input.Length);
        int count = 1;
        sb.Append(input[0]);

        for (int i = 1; i < input.Length; i++)
        {
            if (input[i] == input[i - 1])
            {
                count++;
            }
            else
            {
                if (count > 1) sb.Append(count);
                sb.Append(input[i]);
                count = 1;
            }
        }

        if (count > 1) sb.Append(count);

        return sb.ToString();
    }

    public string Decompress(string input)
    {
        ArgumentNullException.ThrowIfNullOrEmpty(input);

        var sb = new StringBuilder();

        for (int i = 0; i < input.Length; i++)
        {
            char currentChar = input[i];

            // В сжатой строке на месте буквы должна быть строчная латинская буква
            if (currentChar < 'a' || currentChar > 'z')
            {
                throw new ArgumentException($"Некорректный символ '{currentChar}' в сжатой строке.");
            }

            int count = 0;
            int j = i + 1;

            // Парсим число
            while (j < input.Length && char.IsDigit(input[j]))
            {
                int digit = input[j] - '0';
                
                // Защита от переполнения int (Overflow)
                if (count > (int.MaxValue - digit) / 10)
                {
                    throw new ArgumentException("Слишком большое число повторений.");
                }

                count = count * 10 + digit;
                j++;
            }

            // Если числа не было, значит символ встречается 1 раз
            if (count == 0) count = 1;

            sb.Append(currentChar, count);
            
            // Перемещаем индекс на последний символ числа
            // (в конце итерации i++ сдвинет его на следующую букву)
            i = j - 1; 
        }

        return sb.ToString();
    }

    private void ValidateInput(string input)
    {
        if (input.Any(c => c < 'a' || c > 'z'))
        {
            throw new ArgumentException("Строка должна содержать только маленькие буквы латинского алфавита.");
        }
    }
}
