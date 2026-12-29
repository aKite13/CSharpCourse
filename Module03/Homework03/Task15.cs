using System.Text;

namespace Module03.Homework03;

public static class Task15
{
    public static void Run()
    {
        Console.OutputEncoding = Encoding.UTF8;

        // Книга 1: БЕЗ Price в инициализаторе (private set)
        Book book1 = new Book
        {
            Isbn = "978-5-389-01234-5",
            Title = "Война и мир",
            Author = "Лев Толстой",
            Pages = 1225
        };
        book1.SetPrice(1500m);   // через метод — с валидацией

        Book book2 = new Book
        {
            Isbn = "978-5-17-098765-4",
            Title = "Преступление и наказание",
            Author = "Фёдор Достоевский"
        };

        Book book3 = new Book
        {
            Isbn = "978-5-699-12345-6",
            Title = "Мастер и Маргарита",
            Author = "Михаил Булгаков",
            Pages = 480
        };
        book3.SetPrice(-100m);   // → 0

        Book book4 = new Book
        {
            Isbn = "978-0-452-28423-4",
            Title = "1984",
            Author = "Джордж Оруэлл",
            Pages = 328
        };
        book4.MarkUnavailable();
        book4.SetPrice(500m);

        Book[] books = { book1, book2, book3, book4 };

        Console.WriteLine("=== КАТАЛОГ ===");
        for (int i = 0; i < books.Length; i++)
        {
            Book book = books[i];
            string availability = book.IsAvailable ? "в наличии" : "нет в наличии";
            Console.WriteLine(
                $"{i + 1}. {book.DisplayName} | {book.Pages} стр. | {book.Price:C} | {availability}");
        }

        Console.ReadKey(intercept: true);
        Console.WriteLine();
    }
}

public class Book
{
    public string Isbn { get; init; } = string.Empty;
    public required string Title { get; init; }
    public required string Author { get; init; }
    public int Pages { get; init; }

    // СТРОГО private set — только через SetPrice
    public decimal Price { get; private set; }

    public bool IsAvailable { get; private set; } = true;

    public string DisplayName => $"{Title} — {Author}";

    public void SetPrice(decimal newPrice)
    {
        Price = newPrice < 0 ? 0 : newPrice;
    }

    public void MarkUnavailable()
    {
        IsAvailable = false;
    }

    public string GetInfo()
    {
        string availability = IsAvailable ? "да" : "нет";
        return $"\"{Title}\" — {Author}, {Pages} стр., {Price:C}, в наличии: {availability}";
    }
}