using System.Text;

namespace Module03.Homework03;

public static class Task23
{
    public static void Run()
    {
        Console.OutputEncoding = Encoding.UTF8;

        Logger.Log("Приложение запущено");
        Logger.Log("Подключение к БД", 2);
        Logger.Log("ERROR", "Не удалось подключиться");

        Console.ReadKey(intercept: true);
    }
}

public static class Logger
{
    public static void Log(string message)
    {
        Console.WriteLine($"[LOG] {message}");
    }

    public static void Log(string message, int level)
    {
        Console.WriteLine($"[LOG:{level}] {message}");
    }

    public static void Log(string levelName, string message)
    {
        Console.WriteLine($"[{levelName}] {message}");
    }
}