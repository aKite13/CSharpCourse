namespace Module01.Homework;

public class Task07
{
    public static void Run()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        decimal salary = 150000.50m;
        int experienceYears = 3;
        double rating = 4.85;

        Console.Write("Как тебя зовут? ");
        string name = Console.ReadLine()!.Trim();
        Console.Write("Как твоя фамилия? ");
        string surname = Console.ReadLine()!.Trim();
        Console.Write("Из какого ты города? ");
        string city = Console.ReadLine()!.Trim();

        // Строки карточки — с фиксированными префиксами.
        string line1 = $"Имя:      {name.ToUpper()} {surname.ToUpper()}";
        string line2 = $"Город:    {city}";
        string line3 = $"Опыт:     {experienceYears:D2} лет";
        string line4 = $"Зарплата: {salary:C}";
        string line5 = $"Рейтинг:  {rating:F2}";

        Console.WriteLine();
        Console.WriteLine("+------------------------------------+");
        Console.WriteLine($"|{"ПРОФИЛЬ РАЗРАБОТЧИКА",-36}|");
        Console.WriteLine("+------------------------------------+");
        Console.WriteLine($"|{line1,-36}|");
        Console.WriteLine($"|{line2,-36}|");
        Console.WriteLine($"|{line3,-36}|");
        Console.WriteLine($"|{line4,-36}|");
        Console.WriteLine($"|{line5,-36}|");
        Console.WriteLine("+------------------------------------+");
        Console.WriteLine();
        Console.WriteLine("Нажми любую клавишу для выхода...");
        Console.ReadKey(intercept: true);
    }
}