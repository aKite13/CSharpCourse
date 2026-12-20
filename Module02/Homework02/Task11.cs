using System.Globalization;
using System.Text;

namespace Module02.Homework02;

public static class Task11
{
    public static void Run()
    {
        Console.OutputEncoding = Encoding.UTF8;

        Console.Write("Высота ёлочки (1..20): ");
        string rawInput = Console.ReadLine()!.Trim();

        if (!int.TryParse(rawInput, NumberStyles.Integer, CultureInfo.InvariantCulture, out int height))
        {
            Console.WriteLine("Ошибка: введи целое число.");
            Console.ReadKey(intercept: true);
            return;
        }

        if (height < 1 || height > 20)
        {
            Console.WriteLine("Ошибка: высота должна быть от 1 до 20.");
            Console.ReadKey(intercept: true);
            return;
        }

        for (int row = 1; row <= height; row++)
        {
            int spacesCount = height - row;
            int starsCount = 2 * row - 1;

            for (int space = 0; space < spacesCount; space++)
            {
                Console.Write(' ');
            }

            for (int star = 0; star < starsCount; star++)
            {
                Console.Write('*');
            }

            Console.WriteLine();
        }

        int trunkSpaces = height - 1;
        for (int trunkLine = 0; trunkLine < 2; trunkLine++)
        {
            for (int space = 0; space < trunkSpaces; space++)
            {
                Console.Write(' ');
            }

            Console.WriteLine('|');
        }

        Console.ReadKey(intercept: true);
    }
}