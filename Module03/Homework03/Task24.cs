using System.Text;

namespace Module03.Homework03;

public static class Task24
{
    public static void Run()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.WriteLine($"До: LogCount = {Loggers.LogCount}");
        Loggers.Log("Приложение запущено");
        Loggers.Log("Подключение к БД", 2);
        Loggers.Log("ERROR", "Не удалось подключиться");
        Console.WriteLine($"После: LogCount = {Loggers.LogCount}");
        Console.ReadKey(intercept: true);
    }
}

public static class Loggers
{
    private static int _logCount = 0;
    public static int LogCount => _logCount;

    public static void Log(string message)
    {
        _logCount++;
        Console.WriteLine($"[LOG] {message}");
    }

    public static void Log(string message, int level)
    {
        _logCount++;
        Console.WriteLine($"[LOG:{level}] {message}");
    }

    public static void Log(string levelName, string message)
    {
        _logCount++;
        Console.WriteLine($"[{levelName}] {message}");
    }
}