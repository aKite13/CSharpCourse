using System.Text;

namespace Module03.Homework03;

public static class Task161
{
    // Возвращает 0 при успехе, 1 при ошибке
    public static int Run(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;

        // ===== Отладочный вывод аргументов =====
        Console.WriteLine("=== Аргументы ===");
        Console.WriteLine($"Количество: {args.Length}");

        for (int i = 0; i < args.Length; i++)
        {
            Console.WriteLine($"  [{i}] = \"{args[i]}\"");
        }
        Console.WriteLine();

        // ===== Нет аргументов → справка + ошибка =====
        if (args.Length == 0)
        {
            PrintHelp();
            return 1;
        }

        // Массив заметок (для list и count)
        string[] notes =
        {
            "Купить молоко",
            "Позвонить маме",
            "Закончить урок 16"
        };

        string command = args[0].ToLower();

        switch (command)
        {
            case "add":
                // Нужен хотя бы один аргумент после команды
                if (args.Length < 2)
                {
                    Console.WriteLine("Ошибка: нужен текст заметки.");
                    Console.WriteLine("Использование: add <текст>");
                    return 1;
                }

                string noteText = args[1];
                Console.WriteLine($"Заметка добавлена: \"{noteText}\"");
                return 0;

            case "list":
                Console.WriteLine("=== Заметки ===");
                for (int i = 0; i < notes.Length; i++)
                {
                    Console.WriteLine($"{i + 1}. {notes[i]}");
                }
                return 0;

            case "count":
                Console.WriteLine($"Заметок: {notes.Length}");
                return 0;

            case "help":
                PrintHelp();
                return 0;

            default:
                Console.WriteLine($"Неизвестная команда: \"{args[0]}\". Используйте help.");
                return 1;
        }
    }

    // Вывод справки
    private static void PrintHelp()
    {
        Console.WriteLine("=== Справка ===");
        Console.WriteLine("Использование: notes <command> [args]");
        Console.WriteLine();
        Console.WriteLine("Команды:");
        Console.WriteLine("  add <текст>  — добавить заметку");
        Console.WriteLine("  list         — список заметок");
        Console.WriteLine("  count        — количество заметок");
        Console.WriteLine("  help         — эта справка");
    }
}