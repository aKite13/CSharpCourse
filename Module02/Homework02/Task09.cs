using System.Text;

namespace Module02.Homework02;

public static class Task09
{
    public static void Run()
    {
        // Для корректного отображения кириллицы
        Console.OutputEncoding = Encoding.UTF8;

        Console.Write("Введи один символ: ");
        string input = Console.ReadLine()!;

        // Guard clause — пустой ввод (просто Enter)
        if (input == "")
        {
            Console.WriteLine("Ошибка: пустой ввод.");
            return;
        }

        // Берём только первый символ
        char c = input[0];

        // Классификация
        if (char.IsDigit(c))
        {
            // Превращаем символ-цифру в число и проверяем чётность
            string parity = ((c - '0') % 2 == 0) ? "чётная" : "нечётная";
            Console.WriteLine($"'{c}' — цифра, {parity}");
        }
        else if (char.IsLetter(c))
        {
            string caseType = char.IsUpper(c) ? "ЗАГЛАВНАЯ" : "строчная";
            Console.WriteLine($"'{c}' — буква, {caseType}");
        }
        else if (char.IsWhiteSpace(c))
        {
            Console.WriteLine($"'{c}' — пробел");
        }
        else
        {
            Console.WriteLine($"'{c}' — спецсимвол");
        }

        // Пауза, чтобы окно не закрылось сразу
        Console.ReadKey(intercept: true);
    }
}