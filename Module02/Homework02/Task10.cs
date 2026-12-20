using System.Globalization;

namespace Module02.Homework02;

public class Task10
{
    public static void Run()
    {
        Console.Write("Первое число: ");
        string input = Console.ReadLine()!.Trim();
        if (!double.TryParse(input,NumberStyles.Float, CultureInfo.InvariantCulture, out double distance))
        {
            Console.WriteLine("Ошибка: первое число не распознано.");
            return;
        }

        Console.Write("Второе число: ");
        string input2 = Console.ReadLine()!.Trim();
        if (!double.TryParse(input2,NumberStyles.Float, CultureInfo.InvariantCulture, out double distance2))
        {
            Console.WriteLine("Ошибка: второе число не распознано.");
            return;
        }

        Console.Write("Операция (+, -, *, /): ");
        string operation = Console.ReadLine()!.Trim();
        double result = operation switch
        {
            
            "+" => distance + distance2,
            "-" => distance - distance2,
            "*" => distance * distance2,
            "/" when distance2 != 0 => distance / distance2,
            "/" => double.NaN,   // деление на ноль
            _ => double.NaN        // неизвестная операция
        };
        if (double.IsNaN(result))
        {
            Console.WriteLine("Ошибка: деление на ноль или неизвестная операция.");
        }
        else
        {
            Console.WriteLine($"{distance} {operation} {distance2} = {result:F2}");  
        }
        Console.ReadKey(intercept: true);

    }
}