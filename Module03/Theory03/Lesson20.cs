using System.Text;

namespace Module03.Theory03;

public class Lesson20
{
    public static void Run()
    {
        // =====================================================================
// УРОК 20. Конструкторы и инициализаторы объектов.
//
// Демонстрация:
//   * конструктор по умолчанию (неявный)
//   * конструктор с параметрами
//   * валидация в конструкторе
//   * перегрузка конструкторов
//   * первичный конструктор (C# 12+)
//   * инициализатор объекта
//   * конструктор + инициализатор вместе
//   * порядок инициализации
//
// Запуск: Shift+F10 (Run). НЕ интерактивная.
// =====================================================================



        Console.OutputEncoding = Encoding.UTF8;

// ---------------------------------------------------------------------
// Блок 1. Конструктор по умолчанию (неявный).
// ---------------------------------------------------------------------
        Console.WriteLine("=== Блок 1. Default конструктор ===");

        BookDefault b1 = new BookDefault();
        Console.WriteLine($"Title = \"{b1.Title}\", Pages = {b1.Pages}");
        Console.WriteLine("(компилятор создал default-конструктор, значения по умолчанию)");
        Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 2. Конструктор с параметрами + валидация.
// ---------------------------------------------------------------------
        Console.WriteLine("=== Блок 2. Конструктор с параметрами ===");

        Book b2 = new Book("Война и мир", 1225);
        Console.WriteLine(b2.GetInfo());

        Book b3 = new Book("", -50); // валидация нормализует
        Console.WriteLine(b3.GetInfo());
        Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 3. Перегрузка конструкторов.
// ---------------------------------------------------------------------
        Console.WriteLine("=== Блок 3. Перегрузка конструкторов ===");

        BookOverloaded ob1 = new BookOverloaded("Книга 1");
        Console.WriteLine(ob1.GetInfo());

        BookOverloaded ob2 = new BookOverloaded("Книга 2", "Автор 2");
        Console.WriteLine(ob2.GetInfo());

        BookOverloaded ob3 = new BookOverloaded("Книга 3", "Автор 3", 300);
        Console.WriteLine(ob3.GetInfo());
        Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 4. Первичный конструктор (C# 12+).
// ---------------------------------------------------------------------
        Console.WriteLine("=== Блок 4. Первичный конструктор ===");

        Article a = new Article("Новости", "Редактор", 2025);
        Console.WriteLine(a.GetInfo());
        Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 5. Инициализатор объекта.
// ---------------------------------------------------------------------
        Console.WriteLine("=== Блок 5. Инициализатор объекта ===");

        Product p = new Product
        {
            Name = "Ноутбук",
            Price = 79999.99m,
            Stock = 15
        };
        Console.WriteLine(p.GetInfo());
        Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 6. Конструктор + инициализатор вместе.
// ---------------------------------------------------------------------
        Console.WriteLine("=== Блок 6. Конструктор + инициализатор ===");

        Order order = new Order("Иван")
        {
            ProductName = "Ноутбук",
            Quantity = 2,
            Price = 79999.99m
        };
        Console.WriteLine(order.GetInfo());
        Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 7. Порядок инициализации.
// ---------------------------------------------------------------------
        Console.WriteLine("=== Блок 7. Порядок инициализации ===");

        Demo d = new Demo(20) { X = 30 };
        Console.WriteLine($"Demo(20) {{ X = 30 }} → X = {d.X}  (побеждает инициализатор объекта)");
        Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 8. Итог.
// ---------------------------------------------------------------------
        Console.WriteLine("=== Урок 20 завершён ===");
        Console.WriteLine("Конструктор — метод с именем класса, вызывается при new.");
        Console.WriteLine("Компилятор создаёт default-конструктор, если своих нет.");
        Console.WriteLine("Первичный конструктор (C# 12+) — параметры прямо в классе.");
        Console.WriteLine("Инициализатор объекта — задание свойств при new { ... }.");
        Console.WriteLine("Нажми Enter для выхода...");
        Console.ReadLine();
    }
// =====================================================================
// Классы
// =====================================================================

// --- Конструктор по умолчанию (неявный) ---
public class BookDefault
{
    public string Title { get; set; } = "";
    public int Pages { get; set; }
    // конструктора нет — компилятор создаёт default
}

// --- Конструктор с параметрами + валидация ---
public class Book
{
    public string Title { get; set; } = "";
    public int Pages { get; set; }

    public Book(string title, int pages)
    {
        // Валидация: нормализуем «плохие» данные
        if (string.IsNullOrWhiteSpace(title))
        {
            Title = "Без названия";
        }
        else
        {
            Title = title;
        }

        Pages = pages < 0 ? 0 : pages;
    }

    public string GetInfo() => $"\"{Title}\", {Pages} стр.";
}

// --- Перегрузка конструкторов ---
public class BookOverloaded
{
    public string Title { get; set; } = "";
    public string Author { get; set; } = "";
    public int Pages { get; set; }

    // Конструктор 1: только название
    public BookOverloaded(string title)
    {
        Title = title;
    }

    // Конструктор 2: название + автор
    public BookOverloaded(string title, string author)
    {
        Title = title;
        Author = author;
    }

    // Конструктор 3: всё
    public BookOverloaded(string title, string author, int pages)
    {
        Title = title;
        Author = author;
        Pages = pages;
    }

    public string GetInfo() => $"\"{Title}\" — {Author}, {Pages} стр.";
}

// --- Первичный конструктор (C# 12+) ---
public class Article(string title, string author, int year)
{
    public string Title { get; } = title;
    public string Author { get; } = author;
    public int Year { get; } = year;

    public string GetInfo() => $"\"{Title}\" — {Author}, {Year}";
}

// --- Инициализатор объекта ---
public class Product
{
    public string Name { get; set; } = "";
    public decimal Price { get; set; }
    public int Stock { get; set; }

    public string GetInfo() => $"{Name}: {Price:C}, {Stock} шт.";
}

// --- Конструктор + инициализатор ---
public class Order
{
    public string Customer { get; }
    public string ProductName { get; set; } = "";
    public int Quantity { get; set; }
    public decimal Price { get; set; }

    public Order(string customer)
    {
        Customer = customer;   // обязательно через конструктор
    }

    public string GetInfo() =>
        $"Заказ для {Customer}: {ProductName} x{Quantity} = {Price * Quantity:C}";
}

// --- Порядок инициализации ---
public class Demo
{
    public int X = 10;    // (2) инициализатор поля

    public Demo(int x)
    {
        X = x;              // (3) конструктор
    }
}
    }
