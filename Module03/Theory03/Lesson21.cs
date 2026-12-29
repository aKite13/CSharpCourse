using System.Text;

namespace Module03.Theory03;

public class Lesson21
{
    public static void Run()
    {
        // =====================================================================
// УРОК 21. Ключевое слово this.
//
// Демонстрация:
//   * this.Field — разрешение shadowing
//   * this.Method() — явный вызов своего метода
//   * this(...) — делегирование конструкторов
//   * this как параметр — передача объекта
//   * return this — цепочки вызовов
//   * this в static — ошибка (в комментарии)
//
// Запуск: Shift+F10 (Run). НЕ интерактивная.
// =====================================================================


        Console.OutputEncoding = Encoding.UTF8;

// ---------------------------------------------------------------------
// Блок 1. Shadowing — без this (плохо) vs с this (хорошо).
// ---------------------------------------------------------------------
        Console.WriteLine("=== Блок 1. Shadowing ===");

        Book b1 = new Book("Война и мир", "Лев Толстой", 1225);
        Console.WriteLine($"Создана: {b1.GetInfo()}");

        b1.BadSetTitle("Анна Каренина"); // shadowing — не работает
        Console.WriteLine($"После BadSetTitle: \"{b1.Title}\"  ← не изменилось (баг)");

        b1.SetTitle("Анна Каренина"); // с this — работает
        Console.WriteLine($"После SetTitle:    \"{b1.Title}\"  ← изменилось");
        Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 2. this(...) — делегирование конструкторов.
// ---------------------------------------------------------------------
        Console.WriteLine("=== Блок 2. this(...) — делегирование ===");

        Book full = new Book("Война и мир", "Лев Толстой", 1225);
        Console.WriteLine($"3 параметра: {full.GetInfo()}");

        Book noPages = new Book("Мастер и Маргарита", "Михаил Булгаков");
        Console.WriteLine($"2 параметра: {noPages.GetInfo()}");

        Book titleOnly = new Book("1984");
        Console.WriteLine($"1 параметр:  {titleOnly.GetInfo()}");
        Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 3. this как параметр — передача объекта.
// ---------------------------------------------------------------------
        Console.WriteLine("=== Блок 3. this как параметр (Player.Attack) ===");

        Player hero = new Player { Name = "Арагорн", Health = 100 };
        Player enemy = new Player { Name = "Орк", Health = 50 };

        Console.WriteLine($"До: {hero.Name} HP={hero.Health}, {enemy.Name} HP={enemy.Health}");
        hero.Attack(enemy);
        Console.WriteLine($"После атаки: {hero.Name} HP={hero.Health}, {enemy.Name} HP={enemy.Health}");
        Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 4. Сравнение с другим объектом через this.
// ---------------------------------------------------------------------
        Console.WriteLine("=== Блок 4. Сравнение (this vs other) ===");

        Player p1 = new Player { Name = "Мария", Health = 80 };
        Player p2 = new Player { Name = "Петр", Health = 60 };

        Console.WriteLine($"{p1.Name} здоровее {p2.Name}? {p1.IsHealthierThan(p2)}");
        Console.WriteLine($"{p2.Name} здоровее {p1.Name}? {p2.IsHealthierThan(p1)}");
        Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 5. Цепочки вызовов — return this.
// ---------------------------------------------------------------------
        Console.WriteLine("=== Блок 5. Цепочки вызовов ===");

        Book chained = new Book("1984")
            .WithAuthor("Джордж Оруэлл")
            .WithPages(328);
        Console.WriteLine($"Цепочка: {chained.GetInfo()}");
        Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 6. this в static — ошибка (в комментарии).
// ---------------------------------------------------------------------
        Console.WriteLine("=== Блок 6. this в static ===");
        Book.StaticMethodDemo();
        Console.WriteLine("(в static методе this недоступен — ошибка CS0026)");
        Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 7. Итог.
// ---------------------------------------------------------------------
        Console.WriteLine("=== Урок 21 завершён ===");
        Console.WriteLine("this — ссылка на текущий объект.");
        Console.WriteLine("this.Title = Title — resolves shadowing.");
        Console.WriteLine("this(...) — делегирование конструкторов.");
        Console.WriteLine("return this — цепочки вызовов (fluent API).");
        Console.WriteLine("Нажми Enter для выхода...");
        Console.ReadLine();
    }

// =====================================================================
// Класс Book — this в shadowing, this(...), return this.
// =====================================================================

    public class Book
    {
        public string Title { get; set; } = "";
        public string Author { get; set; } = "";
        public int Pages { get; set; }

        // --- Основной конструктор ---
        public Book(string title, string author, int pages)
        {
            Title = title;
            Author = author;
            Pages = pages;
        }

        // --- Делегирование через this(...) ---
        // Вызывает основной конструктор с дефолтными значениями
        public Book(string title, string author) : this(title, author, 0)
        {
            // тело пустое — всё сделал вызванный конструктор
        }

        public Book(string title) : this(title, "Неизвестен", 0)
        {
        }

        // --- Shadowing БЕЗ this — БАГ ---
        // Параметр Title затмевает свойство Title.
        public void BadSetTitle(string Title)
        {
            Title = Title; // ⚠️ оба Title — параметр! Свойство не меняется
        }

        // --- Shadowing С this — РАБОТАЕТ ---
        public void SetTitle(string Title)
        {
            this.Title = Title; // ✅ слева — свойство объекта, справа — параметр
        }

        // --- Обычный метод (без this) ---
        public string GetInfo()
        {
            return $"\"{Title}\" — {Author}, {Pages} стр.";
        }

        // --- Цепочки — return this ---
        public Book WithAuthor(string author)
        {
            Author = author;
            return this; // возвращаем себя
        }

        public Book WithPages(int pages)
        {
            Pages = pages;
            return this;
        }

        // --- Static-метод — this недоступен ---
        public static void StaticMethodDemo()
        {
            Console.WriteLine("StaticMethodDemo: this здесь НЕДОСТУПЕН");
            // Console.WriteLine(this.Title);   ❌ ошибка CS0026
        }
    }

// =====================================================================
// Класс Player — this как параметр и сравнение.
// =====================================================================

    public class Player
    {
        public string Name { get; set; } = "";
        public int Health { get; set; } = 100;

        public void TakeDamage(int damage)
        {
            Health -= damage;
            if (Health < 0) Health = 0;
        }

        // this — атакующий, target — цель
        public void Attack(Player target)
        {
            Console.WriteLine($"{this.Name} атакует {target.Name}!");
            target.TakeDamage(10);
        }

        // Сравнение: this vs other
        public bool IsHealthierThan(Player other)
        {
            return this.Health > other.Health;
        }
    }
}