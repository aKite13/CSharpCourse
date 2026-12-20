using System.Text;

namespace Module02.Homework02;

public static class Task13
{
    public static void Run()
    {
        Console.Write("Введи строку: ");
        string input = Console.ReadLine()!.Trim();

        if (string.IsNullOrEmpty(input))
        {
            Console.WriteLine("Ошибка: пустая строка.");
            return;
        }

        Console.Write("Операция (Reverse, IsPalindrome, CountVowels, Shout): ");
        string opInput = Console.ReadLine()!.Trim();

        if (!Enum.TryParse<StringOperation>(opInput, ignoreCase: true, out StringOperation op)
            || !Enum.IsDefined(op))
        {
            Console.WriteLine("Ошибка: неизвестная операция.");
            return;
        }

        string resultText = op switch
        {
            StringOperation.Reverse => Reverse(input),
            StringOperation.IsPalindrome => IsPalindrome(input) ? "Да, палиндром" : "Нет, не палиндром",
            StringOperation.CountVowels => $"Гласных: {CountVowels(input)}",
            StringOperation.Shout => Shout(input),
            _ => "Неизвестная операция"
        };

        Console.WriteLine();
        Console.WriteLine($"=== {op} ===");
        Console.WriteLine(resultText);

        Console.ReadKey(intercept: true);
    }

    private static string Reverse(string s)
    {
        StringBuilder sb = new StringBuilder();
        for (int i = s.Length - 1; i >= 0; i--)
            sb.Append(s[i]);
        return sb.ToString();
    }

    private static bool IsPalindrome(string s) => s.ToLower() == Reverse(s).ToLower();

    private static int CountVowels(string s)
    {
        int count = 0;
        foreach (char c in s)
        {
            char lower = char.ToLower(c);
            if (lower == 'а' || lower == 'е' || lower == 'и' || lower == 'о' ||
                lower == 'у' || lower == 'ы' || lower == 'э' || lower == 'ю' ||
                lower == 'я' || lower == 'a' || lower == 'e' || lower == 'i' ||
                lower == 'o' || lower == 'u')
            {
                count++;
            }
        }

        return count;
    }

    private static string Shout(string s) => s.ToUpper() + "!!!";
}

enum StringOperation
{
    Reverse,
    IsPalindrome,
    CountVowels,
    Shout
}