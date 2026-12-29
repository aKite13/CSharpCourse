using System.Text;

namespace Module03.Theory03;

public class Lesson19
{
    public static void Run()
    {
        // =====================================================================
// УРОК 19. Свойства и инкапсуляция.
//
// Демонстрация:
//   * автосвойства { get; set; }
//   * свойство с валидацией в set (get/set/value)
//   * { get; } — только чтение
//   * { get; private set; }
//   * вычисляемое свойство (=>)
//   * init — только при создании
//   * required — обязательно задать
//   * field — C# 14 (опционально)
//
// Запуск: Shift+F10 (Run). НЕ интерактивная.
// =====================================================================
        Console.OutputEncoding = Encoding.UTF8;
// ---------------------------------------------------------------------
// Блок 1. Автосвойства — простой случай.
// ---------------------------------------------------------------------
        Console.WriteLine("=== Блок 1. Автосвойства ===");

        Book book1 = new Book();
        book1.Title = "Война и мир";
        book1.Author = "Лев Толстой";

        Console.WriteLine($"Книга: {book1.Title} — {book1.Author}");
        Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 2. Свойство с валидацией в set.
// ---------------------------------------------------------------------
        Console.WriteLine("=== Блок 2. Валидация в set (Player.Health) ===");

        Player p = new Player();
        Console.WriteLine($"Начальное здоровье: {p.Health}");

        p.Health = 75;
        Console.WriteLine($"Health = 75 → {p.Health}");

        p.Health = 150;
        Console.WriteLine($"Health = 150 → {p.Health}  (нормализовано к 100)");

        p.Health = -50;
        Console.WriteLine($"Health = -50 → {p.Health}  (нормализовано к 0)");
        Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 3. Свойство с guard в set (Book.Title — не пустое).
// ---------------------------------------------------------------------
        Console.WriteLine("=== Блок 3. Guard в set (Book.Title) ===");

        Book book2 = new Book();
        book2.Title = "Мастер и Маргарита";
        Console.WriteLine($"Title = \"Мастер и Маргарита\" → \"{book2.Title}\"");

        book2.Title = "";
        Console.WriteLine($"Title = \"\" → \"{book2.Title}\"  (не изменилось)");

        book2.Title = "   ";
        Console.WriteLine($"Title = \"   \" → \"{book2.Title}\"  (не изменилось)");
        Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 4. Свойство только для чтения.
// ---------------------------------------------------------------------
        Console.WriteLine("=== Блок 4. { get; } — только чтение ===");

        Product product = new Product();
        Console.WriteLine($"Product.Id = {product.Id}  (задать нельзя — только get)");
        Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 5. { get; private set; } — читать всем, менять только классу.
// ---------------------------------------------------------------------
        Console.WriteLine("=== Блок 5. { get; private set; } ===");

        Order order = new Order();
        Console.WriteLine($"Статус до: {order.Status}");
        order.MarkPaid();
        Console.WriteLine($"Статус после MarkPaid: {order.Status}");
// order.Status = "Отменён";   // ❌ ошибка компиляции — private set
        Console.WriteLine("(order.Status = ... — ошибка компиляции, private set)");
        Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 6. Вычисляемое свойство.
// ---------------------------------------------------------------------
        Console.WriteLine("=== Блок 6. Вычисляемое свойство ===");

        User user = new User();
        user.FirstName = "Иван";
        user.LastName = "Петров";

        Console.WriteLine($"FullName = {user.FullName}");
        Console.WriteLine("(FullName не хранится — вычисляется при обращении)");
        Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 7. init — только при создании.
// ---------------------------------------------------------------------
        Console.WriteLine("=== Блок 7. init ===");

        Article article = new Article
        {
            Title = "Новости",
            Author = "Редактор"
        };
        Console.WriteLine($"Статья: {article.Title} — {article.Author}");
// article.Title = "Другое";   // ❌ ошибка компиляции — init
        Console.WriteLine("(article.Title = ... — ошибка компиляции, init)");
        Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 8. required — обязательно задать.
// ---------------------------------------------------------------------
        Console.WriteLine("=== Блок 8. required ===");

        Customer customer = new Customer
        {
            Name = "Мария",
            Email = "maria@example.com"
        };
        Console.WriteLine($"Customer: {customer.Name} ({customer.Email})");
        Console.WriteLine("(без required — забыть Name/Email было бы легко)");
        Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 9. Итог.
// ---------------------------------------------------------------------
        Console.WriteLine("=== Урок 19 завершён ===");
        Console.WriteLine("Свойства — идиоматичная инкапсуляция в C#.");
        Console.WriteLine("Валидация в set защищает объект. Автосвойства — без логики.");
        Console.WriteLine("init — иммутабельность при создании. required — обязательно задать.");
        Console.WriteLine("Нажми Enter для выхода...");
        Console.ReadLine();
    }

// =====================================================================
// Классы — каждый демонстрирует свою фичу.
// =====================================================================

// --- Автосвойства ---
public class Book
{
    public string Title { get; set; } = "";
    public string Author { get; set; } = "";
}

// --- Валидация в set (нормализация) ---
public class Player
{
    private int _health = 100;

    public int Health
    {
        get => _health;
        set
        {
            if (value < 0) value = 0;
            if (value > 100) value = 100;
            _health = value;
        }
    }
}

// --- Свойство с guard в set ---
public class BookGuarded
{
    private string _title = "Без названия";

    public string Title
    {
        get => _title;
        set
        {
            if (string.IsNullOrWhiteSpace(value)) return;
            _title = value;
        }
    }
}

// --- Свойство только для чтения ---
public class Product
{
    public int Id { get; } = 42;   // значение задано при инициализации, менять нельзя
}

// --- { get; private set; } ---
public class Order
{
    public string Status { get; private set; } = "Новый";

    public void MarkPaid()
    {
        Status = "Оплачен";
    }
}

// --- Вычисляемое свойство ---
public class User
{
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";

    public string FullName => $"{FirstName} {LastName}".Trim();
}

// --- init ---
public class Article
{
    public string Title { get; init; } = "";
    public string Author { get; init; } = "";
}

// --- required + init ---
public class Customer
{
    public required string Name { get; init; }
    public required string Email { get; init; }
}
    }
