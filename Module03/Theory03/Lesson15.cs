namespace Module03.Theory03;

using System.Text;

public class Lesson15
{
    public static void Run()
    {
        // =====================================================================
// УРОК 15. Классы и объекты: класс, объект, экземпляр. new. Поля и методы.
//
// Демонстрация:
//   * класс Book — шаблон (поля + методы)
//   * создание объектов через new
//   * поля у каждого объекта свои
//   * методы экземпляра (не static)
//   * ссылочный тип (obj2 = obj1 — один объект)
//   * null и default-значения
//   * массив объектов
//
// Запуск: Shift+F10 (Run). НЕ интерактивная.
// =====================================================================


        Console.OutputEncoding = Encoding.UTF8;

// ---------------------------------------------------------------------
// Блок 1. Создание первого объекта и работа с полями.
// ---------------------------------------------------------------------
        Console.WriteLine("=== Блок 1. Первый объект ===");

        Book book1 = new Book(); // создали объект в куче, book1 — ссылка
        book1.Title = "Война и мир"; // записали поля
        book1.Author = "Лев Толстой";
        book1.Year = 1869;
        book1.Pages = 1225;

// Вызов метода экземпляра — работает с полями ЭТОГО объекта.
        Console.WriteLine(book1.GetDescription());
        Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 2. Второй объект — независимые поля.
// ---------------------------------------------------------------------
        Console.WriteLine("=== Блок 2. Второй объект (независимый) ===");

        Book book2 = new Book();
        book2.Title = "Мастер и Маргарита";
        book2.Author = "Михаил Булгаков";
        book2.Year = 1967;
        book2.Pages = 480;

        Console.WriteLine(book2.GetDescription());
        Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 3. Поля независимы — сравнение.
// ---------------------------------------------------------------------
        Console.WriteLine("=== Блок 3. Поля независимы ===");
        Console.WriteLine($"book1.Title = {book1.Title}");
        Console.WriteLine($"book2.Title = {book2.Title}");
        Console.WriteLine("(изменение book1 не трогает book2)");
        Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 4. Метод меняет поле своего объекта.
// ---------------------------------------------------------------------
        Console.WriteLine("=== Блок 4. Метод MarkAsRead ===");
        Console.WriteLine($"До:    {book1.GetDescription()}");
        book1.MarkAsRead();
        Console.WriteLine($"После: {book1.GetDescription()}");
        Console.WriteLine("(book2 остался 'не прочитана' — его не трогали)");
        Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 5. Ссылочный тип — obj2 = obj1 (один объект).
// ---------------------------------------------------------------------
        Console.WriteLine("=== Блок 5. Ссылочный тип ===");

        Book alias = book1; // копия ССЫЛКИ — оба указывают на один объект
        alias.Title = "Анна Каренина"; // меняем через alias

        Console.WriteLine($"book1.Title = {book1.Title}  ← изменилось через alias!");
        Console.WriteLine($"alias.Title = {alias.Title}");
        Console.WriteLine("(book2 не затронут: " + book2.Title + ")");
        Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 6. Сравнение ссылок через ==.
// ---------------------------------------------------------------------
        Console.WriteLine("=== Блок 6. Сравнение ссылок ==");

        Book a = new Book();
        Book b = new Book();
        Book c = a;

        Console.WriteLine($"a == b (разные объекты): {a == b}");
        Console.WriteLine($"a == c (одна ссылка):    {a == c}");
        Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 7. null и default-значения.
// ---------------------------------------------------------------------
        Console.WriteLine("=== Блок 7. null и default ===");

        Book? noBook = null;
        Console.WriteLine($"noBook == null: {noBook == null}");

        Book emptyBook = new Book();
        Console.WriteLine(
            $"new Book() → Title = \"{emptyBook.Title}\", Year = {emptyBook.Year}, IsRead = {emptyBook.IsRead}");
        Console.WriteLine("(Title инициализирован \"\", Year=0, IsRead=false)");
        Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 8. Массив объектов.
// ---------------------------------------------------------------------
        Console.WriteLine("=== Блок 8. Массив объектов ===");

        Book[] library = new Book[3]; // 3 ссылки, все null
        library[0] = book1;
        library[1] = book2;

        library[2] = new Book();
        library[2].Title = "1984";
        library[2].Author = "Джордж Оруэлл";
        library[2].Year = 1949;
        library[2].Pages = 328;

        for (int i = 0; i < library.Length; i++)
        {
            Console.WriteLine($"{i + 1}. {library[i].GetDescription()}");
        }

        Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 9. Итог.
// ---------------------------------------------------------------------
        Console.WriteLine("=== Урок 15 завершён ===");
        Console.WriteLine("Класс — чертёж. Объект — экземпляр (new). Поля — данные, методы — поведение.");
        Console.WriteLine("Ссылочный тип: obj2 = obj1 — один объект. == сравнивает ссылки.");
        Console.WriteLine("Нажми Enter для выхода...");
        Console.ReadLine();
    }
// =====================================================================
// КЛАСС Book — объявлен ПОСЛЕ top-level statements.
// Это НОРМАЛЬНО для C# 9+ (типы после top-level).
// В реальном проекте — отдельный файл Book.cs.
// =====================================================================

    public class Book
    {
        // Поля (public — пока для простоты; подробно про модификаторы — Урок 18)
        // string инициализируем "", чтобы не было null
        public string Title = "";
        public string Author = "";
        public int Year;
        public int Pages;
        public bool IsRead;

        // Метод экземпляра — работает с полями СВОЕГО объекта
        public string GetDescription()
        {
            string status = IsRead ? "прочитана" : "не прочитана";
            return $"\"{Title}\" — {Author}, {Year}, {Pages} стр. ({status})";
        }

        // Метод экземпляра — меняет поле своего объекта
        public void MarkAsRead()
        {
            IsRead = true;
        }
    }
}