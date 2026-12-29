namespace Module03.Theory03;
using System.Text;
public class Lesson16
{
    public static int Run(string[] args)
    {
// =====================================================================
// УРОК 16. Класс Program, метод Main и Top-level Statements.
//
// Демонстрация:
//   * args — аргументы командной строки
//   * args.Length, args[i], foreach по args
//   * switch по args[0] (команда)
//   * guard clauses для проверки аргументов
//   * return с кодом выхода (int Main)
//   * справка / неизвестная команда
//
// Запуск:
//   Без аргументов: dotnet run
//   С аргументами:  dotnet run -- help
//                   dotnet run -- greet Иван
//                   dotnet run -- info
//                   dotnet run -- ping
//                   dotnet run -- unknown
//
// В Rider: Run → Edit Configurations → Program arguments → ввести "help"
//          (без --, Rider сам передаст как args)
// ====================================================================
// ---------------------------------------------------------------------
// Блок 1. Отладка — что пришло в args.
// ---------------------------------------------------------------------
// Полезно в начале разработки — убедиться, что аргументы правильно
// пришли. Потом можно убрать.
Console.WriteLine("=== Аргументы ===");
Console.WriteLine($"Количество: {args.Length}");
for (int i = 0; i < args.Length; i++)
{
    Console.WriteLine($"  [{i}] = \"{args[i]}\"");
}
Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 2. Guard clause — нет аргументов.
// ---------------------------------------------------------------------
// Без аргументов — показываем справку и выходим с кодом 1 (ошибка).
if (args.Length == 0)
{
    Console.WriteLine("=== Справка ===");
    Console.WriteLine("Использование: myapp <command> [args]");
    Console.WriteLine();
    Console.WriteLine("Команды:");
    Console.WriteLine("  help           — эта справка");
    Console.WriteLine("  greet <имя>    — приветствие");
    Console.WriteLine("  info           — информация о программе");
    Console.WriteLine("  ping           — проверка связи");
    return 1;   // код возврата 1 (ошибка)
}

// ---------------------------------------------------------------------
// Блок 3. Команда = args[0], обработка через switch.
// ---------------------------------------------------------------------
// Стандартный CLI-паттерн: первый аргумент — команда,
// остальные — параметры.

string command = args[0];

switch (command)
{
    case "help":
        Console.WriteLine("=== Справка ===");
        Console.WriteLine("Доступные команды: help, greet, info, ping");
        break;

    case "greet":
        // Guard: нужен второй аргумент — имя.
        if (args.Length < 2)
        {
            Console.WriteLine("Ошибка: нужен аргумент <имя>");
            Console.WriteLine("Использование: greet <имя>");
            return 1;
        }
        string name = args[1];
        Console.WriteLine($"Привет, {name}!");
        break;

    case "info":
        Console.WriteLine("=== Информация ===");
        Console.WriteLine("Программа: myapp");
        Console.WriteLine("Версия:    1.0.0");
        Console.WriteLine($"Запущено:  {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
        break;

    case "ping":
        Console.WriteLine("pong");
        break;

    default:
        Console.WriteLine($"Неизвестная команда: \"{command}\"");
        Console.WriteLine("Используйте: help");
        return 1;
}

return 0;   // успех
    }
}