namespace Module03.Theory03;
using System.Text;
public class Lesson17
{
    public static void Run()
    {
        // =====================================================================
// УРОК 17. Поля и область видимости: поля, локальные, shadowing.
//
// Демонстрация:
//   * поле класса vs локальная переменная
//   * область видимости: класс → метод → блок
//   * shadowing: параметр с именем поля затмевает поле
//   * поле сохраняется между вызовами, локальная — нет
//   * порядок поиска имени (локальные → параметры → поля)
//
// Запуск: Shift+F10 (Run). НЕ интерактивная.
// =====================================================================



        Console.OutputEncoding = Encoding.UTF8;

// ---------------------------------------------------------------------
// Блок 1. Поле vs локальная — базовое различие.
// ---------------------------------------------------------------------
        Console.WriteLine("=== Блок 1. Поле vs локальная ===");

        Player p1 = new Player();
        p1.Name = "Арагорн";
        p1.Health = 100;

        p1.TakeDamage(30);
        p1.TakeDamage(20);

// После двух вызовов Health = 50 — поле сохранилось!
        Console.WriteLine($"После двух атак: {p1.Name}, Health = {p1.Health}");
        Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 2. Область видимости — три уровня.
// ---------------------------------------------------------------------
        Console.WriteLine("=== Блок 2. Область видимости ===");

        p1.ShowScopeDemo();
        Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 3. Shadowing — параметр затмевает поле.
// ---------------------------------------------------------------------
// ВНИМАНИЕ: BadHeal(int Health) — параметр с именем поля!
// Внутри метода Health — это ПАРАМЕТР, не поле.
        Console.WriteLine("=== Блок 3. Shadowing: плохо ===");

        Player p2 = new Player();
        p2.Name = "Мария";
        p2.Health = 100;

        Console.WriteLine($"До BadHeal(10): Health = {p2.Health}");
        p2.BadHeal(10); // ← меняет параметр, НЕ поле!
        Console.WriteLine($"После BadHeal(10): Health = {p2.Health}  ← НЕ изменилось!");
        Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 4. Shadowing: хорошо (другое имя параметра).
// ---------------------------------------------------------------------
        Console.WriteLine("=== Блок 4. Правильно: другое имя параметра ===");

        Player p3 = new Player();
        p3.Name = "Петр";
        p3.Health = 100;

        Console.WriteLine($"До GoodHeal(10): Health = {p3.Health}");
        p3.GoodHeal(10); // ← параметр amount — меняет ПОЛЕ
        Console.WriteLine($"После GoodHeal(10): Health = {p3.Health}  ← изменилось!");
        Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 5. Поле сохраняется между вызовами, локальная — нет.
// ---------------------------------------------------------------------
        Console.WriteLine("=== Блок 5. Время жизни ===");

        Player p4 = new Player();
        p4.Name = "Ольга";
        p4.Health = 100;

        p4.UseLocalCounter();
        p4.UseLocalCounter();
        p4.UseLocalCounter();
// Каждый вызов — новая локальная counter, начинается с 0.
// Поле Health сохраняется между вызовами.

        Console.WriteLine($"Health после 3 вызовов: {p4.Health}  (поле сохранилось)");
        Console.WriteLine("(локальная counter каждый раз = 0, не сохраняется)");
        Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 6. Порядок поиска имени.
// ---------------------------------------------------------------------
        Console.WriteLine("=== Блок 6. Порядок поиска имени ===");

        Player p5 = new Player();
        p5.Name = "Сергей";
        p5.Health = 100;

        p5.ShowNameResolution();
        Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 7. Итог.
// ---------------------------------------------------------------------
        Console.WriteLine("=== Урок 17 завершён ===");
        Console.WriteLine("Поле — состояние объекта (живёт с объектом). Локальная — временная (живёт с методом).");
        Console.WriteLine("Параметр с именем поля ЗАТМЕВАЕТ поле — частая ошибка!");
        Console.WriteLine("Локальная с именем поля — ЗАПРЕЩЕНА (CS0136).");
        Console.WriteLine("Порядок поиска: локальные → параметры → поля.");
        Console.WriteLine("Нажми Enter для выхода...");
        Console.ReadLine();
    }
// =====================================================================
// Класс Player — демонстрация полей, локальных, shadowing.
// =====================================================================

public class Player
{
    // --- ПОЛЯ (уровень класса) ---
    public string Name = "";
    public int Health = 100;

    // --- Метод: работа с полем через локальную ---
    public void TakeDamage(int damage)
    {
        // Локальная переменная — для расчёта
        int reduced = damage / 2;
        
        // Работа с ПОЛЕМ Health
        Health -= reduced;
        
        Console.WriteLine($"{Name} получил {reduced} урона. Осталось: {Health}");
        // reduced исчезнет после выхода из метода
    }

    // --- Демонстрация трёх уровней видимости ---
    public void ShowScopeDemo()
    {
        int methodLocal = 10;                 // уровень метода
        
        Console.WriteLine($"  Поле Health = {Health}  (уровень класса)");
        Console.WriteLine($"  methodLocal = {methodLocal}  (уровень метода)");
        
        {
            int blockVar = 20;                // уровень блока
            
            Console.WriteLine($"  blockVar = {blockVar}  (уровень блока)");
            // Видны все три: Health, methodLocal, blockVar
            Console.WriteLine($"  Сумма всех: {Health + methodLocal + blockVar}");
        }
        
        // blockVar здесь НЕ видна (компилятор бы не дал)
        // Console.WriteLine(blockVar);       // ❌ ошибка
    }

    // --- ПЛОХО: параметр затмевает поле ---
    // Параметр Health — то же имя, что поле Health.
    // Внутри метода Health — это ПАРАМЕТР, не поле.
    public void BadHeal(int Health)
    {
        Console.WriteLine($"  Внутри BadHeal: параметр Health = {Health}");
        Console.WriteLine($"  Поле Health (из класса) = ... не видно без this (Урок 21)");
        
        Health += 10;   // ← меняет ПАРАМЕТР, не поле!
        Console.WriteLine($"  После Health += 10: параметр Health = {Health}");
        // Поле Health класса НЕ изменилось!
    }

    // --- ХОРОШО: параметр с другим именем ---
    public void GoodHeal(int amount)
    {
        Console.WriteLine($"  Внутри GoodHeal: amount = {amount}");
        
        Health += amount;   // ← меняет ПОЛЕ Health
        Console.WriteLine($"  Поле Health стало: {Health}");
    }

    // --- Демонстрация: поле живёт, локальная — нет ---
    public void UseLocalCounter()
    {
        int counter = 0;    // локальная — новая при каждом вызове
        
        counter++;
        Health += 5;         // поле — сохраняется
        
        Console.WriteLine($"  Вызов: локальная counter = {counter}, поле Health = {Health}");
    }

    // --- Порядок поиска имени ---
    public void ShowNameResolution()
    {
        int methodLocal = 5;    // локальная
        
        // 1. Ищем локальные — нашли methodLocal
        Console.WriteLine($"  methodLocal = {methodLocal}  (локальная)");
        
        // 2. Параметров нет — идём к полям
        // 3. Нашли поле Name
        Console.WriteLine($"  Name = {Name}  (поле)");
        Console.WriteLine($"  Health = {Health}  (поле)");
    }
}
    }
