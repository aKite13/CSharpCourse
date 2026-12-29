using System.Text;

namespace Module03.Theory03;

public class Lesson24
{
    public static void Run()
    {
// =====================================================================
// УРОК 24. Статические члены и static.
//
// Демонстрация:
//   * static поле — счётчик созданных объектов
//   * static свойство — только чтение (get-only)
//   * static метод — утилита без объекта
//   * static конструктор — один раз при первом обращении
//   * static class — только static-члены
//   * this в static — недоступен (в комментарии)
//
// Запуск: Shift+F10 (Run). НЕ интерактивная.
// =====================================================================


        Console.OutputEncoding = Encoding.UTF8;

// ---------------------------------------------------------------------
// Блок 1. static поле — счётчик созданных объектов.
// ---------------------------------------------------------------------
        Console.WriteLine("=== Блок 1. static поле TotalPlayers ===");
        Console.WriteLine($"До создания: TotalPlayers = {Player.TotalPlayers}");

        Player p1 = new Player { Name = "Арагорн" };
        Player p2 = new Player { Name = "Орк" };
        Player p3 = new Player { Name = "Леголас" };

        Console.WriteLine($"После 3 объектов: TotalPlayers = {Player.TotalPlayers}");
        Console.WriteLine("(одно поле на весь класс — видят все объекты)");
        Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 2. static свойство — только чтение.
// ---------------------------------------------------------------------
        Console.WriteLine("=== Блок 2. static свойство (get-only) ===");
        Console.WriteLine($"Player.TotalPlayers = {Player.TotalPlayers}");
// Player.TotalPlayers = 999;   ❌ ошибка компиляции — get-only
        Console.WriteLine("(Player.TotalPlayers = 999 — ошибка компиляции, get-only)");
        Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 3. static метод — утилита без объекта.
// ---------------------------------------------------------------------
        Console.WriteLine("=== Блок 3. static метод ===");
        Console.WriteLine($"Utility.FormatName(\"  иван  \") = \"{Utility.FormatName("  иван  ")}\"");
        Console.WriteLine($"Utility.IsValidName(\"Мария\") = {Utility.IsValidName("Мария")}");
        Console.WriteLine($"Utility.IsValidName(\"   \") = {Utility.IsValidName("   ")}");
        Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 4. static конструктор — один раз при первом обращении.
// ---------------------------------------------------------------------
        Console.WriteLine("=== Блок 4. static конструктор ===");
// Первое обращение к классу Config — сейчас выполнится static Config()
        Console.WriteLine($"Config.AppName = {Config.AppName}");
        Console.WriteLine($"Config.Version = {Config.Version}");
// Второе обращение — static конструктор уже НЕ выполняется
        Console.WriteLine($"Config.AppName (повторно) = {Config.AppName}");
        Console.WriteLine("(static-конструктор выполнился ровно один раз)");
        Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 5. Logger — static класс со счётчиком.
// ---------------------------------------------------------------------
        Console.WriteLine("=== Блок 5. Logger с static-счётчиком ===");
        Console.WriteLine($"До вызовов: LogCount = {Logger.LogCount}");

        Logger.Log("Приложение запущено");
        Logger.Log("Подключение к БД", 2);
        Logger.Log("ERROR", "Не удалось подключиться");

        Console.WriteLine($"После 3 вызовов: LogCount = {Logger.LogCount}");
        Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 6. this в static — недоступен (в комментарии).
// ---------------------------------------------------------------------
        Console.WriteLine("=== Блок 6. this в static ===");
        Console.WriteLine("static-метод не имеет this — ошибка CS0026:");
        Console.WriteLine("  public static void Foo() { this.Name = ...; }  ❌");
        Console.WriteLine("(метод static не видит поля экземпляра)");
        Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 7. Итог.
// ---------------------------------------------------------------------
        Console.WriteLine("=== Урок 24 завершён ===");
        Console.WriteLine("static поле — одно на класс. static свойство — get/set с static.");
        Console.WriteLine("static метод — утилита. static конструктор — один раз.");
        Console.WriteLine("static class — только утилиты, нельзя new.");
        Console.WriteLine("Нажми Enter для выхода...");
        Console.ReadLine();
    }

// =====================================================================
// Класс Player — static счётчик + конструктор (Урок 20).
// =====================================================================

    public class Player
    {
        // --- Поля экземпляра ---
        public string Name { get; set; } = "";

        // --- Статическое поле (одно на класс) ---
        private static int _totalPlayers = 0;

        // --- Статическое свойство (только чтение) ---
        public static int TotalPlayers => _totalPlayers;

        // --- Конструктор (Урок 20) — вызывается при new ---
        public Player()
        {
            _totalPlayers++; // увеличиваем общий счётчик
        }
    }

// =====================================================================
// Класс Utility — static class с утилитами.
// =====================================================================

    public static class Utility
    {
        public static string FormatName(string name)
        {
            string trimmed = name.Trim();
            if (string.IsNullOrWhiteSpace(trimmed)) return "Безымянный";
            return char.ToUpper(trimmed[0]) + trimmed.Substring(1).ToLower();
        }

        public static bool IsValidName(string name)
        {
            return !string.IsNullOrWhiteSpace(name);
        }
    }

// =====================================================================
// Класс Config — static конструктор.
// =====================================================================

    public class Config
    {
        public static readonly string AppName;
        public static readonly string Version;

        // Static-конструктор — выполнится ОДИН раз при первом обращении к классу
        static Config()
        {
            Console.WriteLine("  >>> static Config() выполнен");
            AppName = "CSharpCourse";
            Version = "1.0.0";
        }
    }

// =====================================================================
// Класс Logger — static class со счётчиком (Урок 23 + static счётчик).
// =====================================================================

    public static class Logger
    {
        private static int _logCount = 0;

        // Статическое свойство только для чтения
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
}