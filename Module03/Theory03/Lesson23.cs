using System.Text;

namespace Module03.Theory03;

public class Lesson23
{
    public static void Run()
    {
        // =====================================================================
// УРОК 23. Перегрузка методов. Сигнатура метода.
//
// Демонстрация (НЕ математика — логирование и вывод):
//   * перегрузка Print(string / int / string,int)
//   * сигнатура — что различает перегрузки
//   * params — переменное число аргументов
//   * опциональные параметры vs перегрузка
//   * точное совпадение vs неявное преобразование
//   * Logger с перегрузками Log
//
// Запуск: Shift+F10 (Run). НЕ интерактивная.
// =====================================================================


        Console.OutputEncoding = Encoding.UTF8;

// ---------------------------------------------------------------------
// Блок 1. Базовая перегрузка — одно имя, разные параметры.
// ---------------------------------------------------------------------
        Console.WriteLine("=== Блок 1. Базовая перегрузка Print ===");

        Printer.Print("Привет, мир!");
        Printer.Print(42);
        Printer.Print("Привет", 3);
        Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 2. Сигнатура — что различает перегрузки.
// ---------------------------------------------------------------------
        Console.WriteLine("=== Блок 2. Сигнатура метода ===");
        Console.WriteLine("Printer.Print(string)        — сигнатура Print(string)");
        Console.WriteLine("Printer.Print(int)            — сигнатура Print(int)");
        Console.WriteLine("Printer.Print(string, int)    — сигнатура Print(string, int)");
        Console.WriteLine("Все три — разные сигнатуры → валидные перегрузки.");
        Console.WriteLine("Тип возврата / имена параметров — НЕ в сигнатуре.");
        Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 3. Выбор по количеству и типам аргументов.
// ---------------------------------------------------------------------
        Console.WriteLine("=== Блок 3. Выбор перегрузки ===");

        Printer.PrintWithLevel("Старт приложения"); // PrintWithLevel(string)
        Printer.PrintWithLevel("Старт приложения", 2); // PrintWithLevel(string, int)
        Printer.PrintWithLevel("Старт приложения", "INFO"); // PrintWithLevel(string, string)
        Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 4. Точное совпадение vs неявное преобразование.
// ---------------------------------------------------------------------
        Console.WriteLine("=== Блок 4. Точное совпадение важнее неявного ===");

        Printer.Print(42); // int → Print(int) — точное
        //   Printer.Print(42L); // long — нет Print(long), но Print(double)? нет.

// ⚠️ На самом деле: Print(int) — long неявно НЕ преобразуется в int.
//    Print(double) — long неявно преобразуется в double.
//    Компилятор выберет Print(double).
        Console.WriteLine("(long 42L → Print(double) через неявное преобразование)");
        Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 5. params — переменное число аргументов.
// ---------------------------------------------------------------------
        Console.WriteLine("=== Блок 5. params ===");

        Printer.PrintAll("A");
        Printer.PrintAll("A", "B", "C");
        Printer.PrintAll("Первый", "Второй", "Третий", "Четвёртый");
        Printer.PrintAll(); // 0 аргументов
        Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 6. Опциональные параметры vs перегрузка.
// ---------------------------------------------------------------------
        Console.WriteLine("=== Блок 6. Опциональные параметры ===");

        Printer.Greet("Иван"); // prefix = "Привет"
        Printer.Greet("Иван", "Здравствуй"); // переопределили
        Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 7. Logger — практический пример перегрузки.
// ---------------------------------------------------------------------
        Console.WriteLine("=== Блок 7. Logger с перегрузками ===");

        Logger.Log("Приложение запущено");
        Logger.Log("Подключение к БД", 2);
        Logger.Log("ERROR", "Не удалось подключиться");
        Logger.Log("WARN", "Медленный ответ", 3);
        Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 8. Итог.
// ---------------------------------------------------------------------
        Console.WriteLine("=== Урок 23 завершён ===");
        Console.WriteLine("Перегрузка — одно имя, разные параметры.");
        Console.WriteLine("Сигнатура = имя + типы/количество параметров.");
        Console.WriteLine("Тип возврата / имена параметров — НЕ в сигнатуре.");
        Console.WriteLine("params — переменное число аргументов.");
        Console.WriteLine("Нажми Enter для выхода...");
        Console.ReadLine();
    }

// =====================================================================
// Класс Printer — демонстрация перегрузки.
// =====================================================================

    public static class Printer
    {
        // --- Базовая перегрузка ---

        public static void Print(string message)
        {
            Console.WriteLine($"[TEXT] {message}");
        }

        public static void Print(int number)
        {
            Console.WriteLine($"[NUM]  {number}");
        }

        public static void Print(string message, int times)
        {
            for (int i = 0; i < times; i++)
            {
                Console.WriteLine($"[MULTI] {message}");
            }
        }

        // --- Выбор по типам (string, int vs string, string) ---

        public static void PrintWithLevel(string message)
        {
            Console.WriteLine($"[MSG] {message}");
        }

        public static void PrintWithLevel(string message, int level)
        {
            Console.WriteLine($"[L{level}] {message}");
        }

        public static void PrintWithLevel(string message, string levelName)
        {
            Console.WriteLine($"[{levelName}] {message}");
        }

        // --- params — переменное число аргументов ---

        public static void PrintAll(params string[] messages)
        {
            if (messages.Length == 0)
            {
                Console.WriteLine("(ничего не передано)");
                return;
            }

            Console.WriteLine($"Передано {messages.Length} сообщений:");
            foreach (string msg in messages)
            {
                Console.WriteLine($"  • {msg}");
            }
        }

        // --- Опциональные параметры (альтернатива перегрузке) ---

        public static void Greet(string name, string prefix = "Привет")
        {
            Console.WriteLine($"{prefix}, {name}!");
        }
    }

// =====================================================================
// Класс Logger — практический пример.
// =====================================================================

    public static partial class Logger
    {
        // Log(string) — просто сообщение
        public static void Log(string message)
        {
            Console.WriteLine($"[LOG]     {message}");
        }

        // Log(string, int) — с числовым уровнем
        public static void Log(string message, int level)
        {
            Console.WriteLine($"[LOG:{level}] {message}");
        }

        // Log(string, string) — с именем уровня
        public static void Log(string levelName, string message)
        {
            Console.WriteLine($"[{levelName}]    {message}");
        }

        // Log(string, string, int) — уровень именем + числовой
        public static void Log(string levelName, string message, int priority)
        {
            Console.WriteLine($"[{levelName}:{priority}] {message}");
        }
    }
}