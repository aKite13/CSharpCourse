using System.Text;
namespace Module03.Theory03;

public class Lesson22
{
    public static void Run()
    {
        // =====================================================================
// УРОК 22. Деконструкторы — метод Deconstruct.
//
// Демонстрация:
//   * Deconstruct с 3 out-параметрами
//   * использование var (a, b, c) = obj
//   * перегрузка Deconstruct (2 параметра)
//   * пропуск через _ (discard)
//   * прямой вызов book.Deconstruct(out ...)
//   * Deconstruct с this (shadowing)
//
// Запуск: Shift+F10 (Run). НЕ интерактивная.
// =====================================================================



        Console.OutputEncoding = Encoding.UTF8;

// ---------------------------------------------------------------------
// Блок 1. Базовая деконструкция (3 значения).
// ---------------------------------------------------------------------
        Console.WriteLine("=== Блок 1. Базовая деконструкция ===");

        Book book1 = new Book("Война и мир", "Лев Толстой", 1225);

// var (title, author, pages) = book1 — вызывает Deconstruct
        var (title, author, pages) = book1;
        Console.WriteLine($"title  = {title}");
        Console.WriteLine($"author = {author}");
        Console.WriteLine($"pages  = {pages}");
        Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 2. Явные типы и уже объявленные переменные.
// ---------------------------------------------------------------------
        Console.WriteLine("=== Блок 2. Явные типы и готовые переменные ===");

        Book book2 = new Book("Мастер и Маргарита", "Михаил Булгаков", 480);

// С явными типами
        (string t2, string a2, int p2) = book2;
        Console.WriteLine($"(string, string, int): {t2} | {a2} | {p2}");

// С уже объявленными переменными
        string t3;
        string a3;
        int p3;
        (t3, a3, p3) = book2;
        Console.WriteLine($"готовые переменные:    {t3} | {a3} | {p3}");
        Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 3. Перегрузка Deconstruct (2 параметра).
// ---------------------------------------------------------------------
        Console.WriteLine("=== Блок 3. Перегрузка: 2 out-параметра ===");

// Есть 2 перегрузки:
//   Deconstruct(out string title, out string author, out int pages) — 3
//   Deconstruct(out string title, out int pages) — 2

        var (title3, pages3) = book1; // вызывает 2-параметровый
        Console.WriteLine($"2 параметра: title={title3}, pages={pages3}");
        Console.WriteLine("(автор не запрошен — вызвана перегрузка с 2 out)");
        Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 4. Пропуск через _ (discard).
// ---------------------------------------------------------------------
        Console.WriteLine("=== Блок 4. Пропуск через _ ===");

// Только title — автор и pages игнорируются
        var (titleOnly, _, _) = book1;
        Console.WriteLine($"Только название: {titleOnly}");

// title и pages — автор пропущен
        var (titleAndPages, _, pagesOnly) = book1;
        Console.WriteLine($"Название и страницы: {titleAndPages}, {pagesOnly}");
        Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 5. Прямой вызов Deconstruct.
// ---------------------------------------------------------------------
        Console.WriteLine("=== Блок 5. Прямой вызов Deconstruct ===");

        Book book3 = new Book("1984", "Джордж Оруэлл", 328);
        book3.Deconstruct(out string directTitle, out string directAuthor, out int directPages);
        Console.WriteLine($"{directTitle} | {directAuthor} | {directPages}");
        Console.WriteLine("(то же, что var (...), но явный вызов)");
        Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 6. Deconstruct с this (shadowing).
// ---------------------------------------------------------------------
        Console.WriteLine("=== Блок 6. Deconstruct с this ===");

        Point point = new Point(10, 20);

// Deconstruct(out int X, out int Y) — параметры с большой буквы (как свойства)
// Внутри: X = this.X; Y = this.Y;
        var (x, y) = point;
        Console.WriteLine($"Point ({x}, {y})");
        Console.WriteLine("(Deconstruct использует this.X — параметр X затмевает свойство)");
        Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 7. Практическое: перебор книг с деконструкцией.
// ---------------------------------------------------------------------
        Console.WriteLine("=== Блок 7. Перебор с деконструкцией ===");

        Book[] library =
        {
            new Book("Война и мир", "Лев Толстой", 1225),
            new Book("Мастер и Маргарита", "Михаил Булгаков", 480),
            new Book("1984", "Джордж Оруэлл", 328)
        };

        foreach (Book b in library)
        {
            var (t, a, p) = b; // деконструкция внутри цикла
            Console.WriteLine($"{t} — {a} ({p} стр.)");
        }

        Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 8. Итог.
// ---------------------------------------------------------------------
        Console.WriteLine("=== Урок 22 завершён ===");
        Console.WriteLine("Deconstruct(out ...) — распаковка объекта в переменные.");
        Console.WriteLine("var (a, b, c) = obj — синтаксический сахар над Deconstruct.");
        Console.WriteLine("Перегрузки — разное число out-параметров. _ — пропуск.");
        Console.WriteLine("Нажми Enter для выхода...");
        Console.ReadLine();
    }

// =====================================================================
// Класс Book — с перегрузкой Deconstruct.
// =====================================================================

public class Book
{
    public string Title { get; set; } = "";
    public string Author { get; set; } = "";
    public int Pages { get; set; }

    public Book(string title, string author, int pages)
    {
        Title = title;
        Author = author;
        Pages = pages;
    }

    // Deconstruct 1: все три свойства
    public void Deconstruct(out string title, out string author, out int pages)
    {
        title = Title;
        author = Author;
        pages = Pages;
    }

    // Deconstruct 2: только title + pages
    public void Deconstruct(out string title, out int pages)
    {
        title = Title;
        pages = Pages;
    }
}

// =====================================================================
// Класс Point — Deconstruct с this (shadowing).
// =====================================================================

public class Point
{
    public int X { get; set; }
    public int Y { get; set; }

    public Point(int x, int y)
    {
        X = x;
        Y = y;
    }

    // out-параметры с большой буквы (как свойства) — shadowing
    // this.X — свойство, X — out-параметр
    public void Deconstruct(out int X, out int Y)
    {
        X = this.X;
        Y = this.Y;
    }
}
    }
