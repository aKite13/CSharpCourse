namespace Module01.Homework;

public class Task01
{
    public static void Run()
    {
        Console.WriteLine("Добро пожаловать в C#!");
        Console.Write("Как тебя зовут? ");
        string name = Console.ReadLine()!;
        Console.Write("Из какого ты города? ");
        string? city = Console.ReadLine();
        Console.WriteLine($" Привет, {name} из {city}!");
        Console.WriteLine();
        Console.WriteLine("Press any key to continue...");
        Console.ReadKey(intercept: true);
    }
}