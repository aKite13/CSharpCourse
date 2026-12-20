// =====================================================================
// УРОК 13. Методы: объявление, параметры, возврат, перегрузка, out, ref.
//
// ВАЖНО: все методы — в статическом классе MethodDemo, а НЕ после
// top-level statements. Причина: локальные функции (которые получаются
// из методов после top-level) НЕЛЬЗЯ перегружать. Методы класса — можно.
//
// Запуск: Shift+F10 (Run). НЕ интерактивная (только блок 11 ждёт ввод).
// =====================================================================

using System.Text;

// Top-level просто делегирует в класс.
// Все методы и перегрузки — внутри MethodDemo.
MethodDemo.Run();

// =====================================================================
// Класс с методами — здесь перегрузка РАБОТАЕТ.
// =====================================================================
public static class MethodDemo
{
    // -----------------------------------------------------------------
    // Run — оркестратор: вызывает блоки демонстрации по порядку.
    // -----------------------------------------------------------------
    public static void Run()
    {
        // --- Блок 1. void без параметров ---
        Console.WriteLine("=== Блок 1. void без параметров ===");
        PrintSeparator();

        // --- Блок 2. Параметры по значению ---
        Console.WriteLine("=== Блок 2. Параметры по значению ===");
        int a = 5;
        IncrementValue(a);
        Console.WriteLine($"После IncrementValue(a): a = {a}  ← НЕ изменилось");

        // --- Блок 3. Возврат значения ---
        Console.WriteLine("=== Блок 3. Возврат значения ===");
        int sum = Add(3, 5);
        Console.WriteLine($"Add(3, 5) = {sum}");
        Console.WriteLine($"Add(10, 20) = {Add(10, 20)}");

        // --- Блок 4. out — параметр-вывод ---
        Console.WriteLine("=== Блок 4. out — параметр-вывод ===");
        if (TryDivide(10, 2, out double result1))
            Console.WriteLine($"10 / 2 = {result1}");
        if (!TryDivide(10, 0, out double result2))
            Console.WriteLine($"10 / 0 — деление на ноль (result2 = {result2})");

        // --- Блок 5. ref — по ссылке ---
        Console.WriteLine("=== Блок 5. ref — по ссылке ===");
        int b = 5;
        IncrementRef(ref b);
        Console.WriteLine($"После IncrementRef(ref b): b = {b}  ← ИЗМЕНИЛОСЬ");

        // --- Блок 6. Перегрузка ---
        // Здесь РАБОТАЕТ, потому что Add — метод класса, а не local function.
        Console.WriteLine("=== Блок 6. Перегрузка ===");
        Console.WriteLine($"Add(int, int)         = {Add(3, 5)}");
        Console.WriteLine($"Add(double, double)   = {Add(3.5, 5.2)}");
        Console.WriteLine($"Add(decimal, decimal) = {Add(3.5m, 5.2m)}");
        Console.WriteLine($"Add(string, string)   = {Add("Привет, ", "мир!")}");

        // --- Блок 7. Опциональные параметры ---
        Console.WriteLine("=== Блок 7. Опциональные параметры ===");
        Greet("Иван");
        Greet("Иван", "Здравствуй");
        Greet("Иван", "Привет", 2);

        // --- Блок 8. Именованные аргументы ---
        Console.WriteLine("=== Блок 8. Именованные аргументы ===");
        CreateUser("Иван", 25, "Москва");
        CreateUser(name: "Мария", age: 30, city: "Киев");
        CreateUser(age: 22, city: "Одесса", name: "Петр");

        // --- Блок 9. Кортеж как возврат ---
        Console.WriteLine("=== Блок 9. Кортеж как возврат ===");
        var (min, max) = GetMinMax(5, 3);
        Console.WriteLine($"GetMinMax(5, 3) → min={min}, max={max}");
        var (min2, max2) = GetMinMax(10, 2);
        Console.WriteLine($"GetMinMax(10, 2) → min={min2}, max={max2}");

        // --- Блок 10. Локальная функция ВНУТРИ метода — можно ---
        // (это настоящая local function, но она ОДНА, не перегружается)
        Console.WriteLine("=== Блок 10. Локальная функция ===");
        int Square(int x) => x * x;
        Console.WriteLine($"Square(5) = {Square(5)}");
        Console.WriteLine($"Square(3) = {Square(3)}");

        // --- Блок 11. Декомпозиция ---
        Console.WriteLine("=== Блок 11. Декомпозиция ===");
        string? name = ReadName();
        if (name != null)
            PrintGreeting(name);
        else
            Console.WriteLine("(Имя не введено — пропускаем приветствие)");

        // --- Итог ---
        Console.WriteLine("=== Урок 13 завершён ===");
        Console.WriteLine("Методы класса можно перегружать. Локальные функции — нельзя.");
        Console.WriteLine("Нажми Enter для выхода...");
        Console.ReadLine();
    }

    // -----------------------------------------------------------------
    // Простые методы — один метод, одна ответственность.
    // -----------------------------------------------------------------

    private static void PrintSeparator() => Console.WriteLine(new string('-', 40));

    private static void IncrementValue(int x)
    {
        x = x + 1;
        Console.WriteLine($"Внутри IncrementValue: x = {x}  (локальная копия)");
    }

    // --- Перегрузки Add — РАБОТАЮТ, потому что это методы класса ---

    private static int Add(int a, int b) => a + b;
    private static double Add(double a, double b) => a + b;
    private static decimal Add(decimal a, decimal b) => a + b;
    private static string Add(string a, string b) => a + b;

    // --- out / ref ---

    private static bool TryDivide(double a, double b, out double result)
    {
        if (b == 0)
        {
            result = 0;
            return false;
        }
        result = a / b;
        return true;
    }

    private static void IncrementRef(ref int x)
    {
        x = x + 1;
    }

    // --- Опциональные параметры ---

    private static void Greet(string name, string prefix = "Привет", int times = 1)
    {
        for (int i = 0; i < times; i++)
            Console.WriteLine($"{prefix}, {name}!");
    }

    // --- Именованные аргументы ---

    private static void CreateUser(string name, int age, string city)
    {
        Console.WriteLine($"Пользователь: {name}, {age} лет, из {city}");
    }

    // --- Кортеж как возврат ---

    private static (int min, int max) GetMinMax(int a, int b)
    {
        return a < b ? (a, b) : (b, a);
    }

    // --- Декомпозиция (ввод / вывод) ---

    private static string? ReadName()
    {
        Console.Write("Введи имя (Enter — пропустить): ");
        string input = Console.ReadLine()!.Trim();
        if (string.IsNullOrWhiteSpace(input)) return null;
        return input;
    }

    private static void PrintGreeting(string name)
    {
        Console.WriteLine($"Привет, {name}!");
        Console.WriteLine($"Длина имени: {name.Length}");
    }
}