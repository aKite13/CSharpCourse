namespace Module02.Homework02;

using System.Text;

public class Task111
{
    public static void Run()
    {
        Console.WriteLine("===== FOR LOOP =====");
        for (int i = 0; i <= 10; i++)
        {
            Console.Write($"{i} ");
        }

        Console.WriteLine();

        for (int i = 2; i <= 20; i++)
        {
            if (i % 2 != 0)
            {
                continue; // пропускаем не чётные
            }

            Console.Write($"{i} ");
        }

        Console.WriteLine();

        int sumFrom1To100 = 0;
        for (int numberToSum = 1; numberToSum <= 100; numberToSum++)
        {
            sumFrom1To100 += numberToSum;
        }

        Console.WriteLine($"Sum of numbers from 1 to 100: {sumFrom1To100}");
        Console.WriteLine();

        Console.WriteLine("===== WHILE LOOP =====");
        int number = 10;

        while (number >= 1)
        {
            Console.Write($"{number} ");
            number--;
        }

        Console.WriteLine("Countdown finished!");


        Console.WriteLine("===== DO-WHILE LOOP =====");
        int counter = 1;

        do
        {
            Console.Write(counter);
            counter++;
        } while (counter <= 5);

        Console.WriteLine();

// ===== Часть 4. Цикл foreach =====
        Console.WriteLine("===== FOREACH LOOP =====");

        string carBrand = "Volkswagen";
        int charCount = 0;

        foreach (char symbol in carBrand)
        {
            Console.WriteLine(symbol);
            charCount++;
        }

        Console.WriteLine($"Total characters: {charCount}");
        Console.WriteLine();

        // ===== Часть 5. Оператор break =====
        Console.WriteLine("===== BREAK =====");

        for (int breakNumber = 1; breakNumber <= 10; breakNumber++)
        {
            if (breakNumber == 7)
            {
                break;
            }

            Console.WriteLine(breakNumber);
        }

        Console.WriteLine();

        // ===== Часть 6. Оператор continue =====
        Console.WriteLine("===== CONTINUE =====");

        // Числа от 1 до 10, пропуская 5
        Console.WriteLine("Numbers from 1 to 10 (skipping 5):");
        for (int skipFiveNumber = 1; skipFiveNumber <= 10; skipFiveNumber++)
        {
            if (skipFiveNumber == 5)
            {
                continue;
            }

            Console.WriteLine(skipFiveNumber);
        }

        // Нечётные числа от 1 до 15 с использованием continue
        Console.WriteLine("Odd numbers from 1 to 15:");
        for (int oddCandidate = 1; oddCandidate <= 15; oddCandidate++)
        {
            if (oddCandidate % 2 == 0)
            {
                continue;
            }

            Console.WriteLine(oddCandidate);
        }

        Console.WriteLine();

        // ===== Часть 7. Вложенные циклы =====
        Console.WriteLine("===== NESTED LOOPS =====");

        for (int row = 1; row <= 5; row++)
        {
            for (int col = 1; col <= 5; col++)
            {
                Console.Write("*");
            }

            Console.WriteLine();
        }
    }
}