using System.Text;

namespace Module03.Homework03;

public class Task22
{
    class Book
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

        public void Deconstruct(out string title, out string author, out int pages)
        {
            title = Title;
            author = Author;
            pages = Pages;
        }
    }

    public static void Run()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Book book = new Book("Война и мир", "Лев Толстой", 1225);

        var (title, author, pages) = book;
        Console.WriteLine($"Книга: {title}");
        Console.WriteLine($"Автор: {author}");
        Console.WriteLine($"Страниц: {pages}");

        var (onlyTitle, _, _) = book;
        Console.WriteLine($"Только название: {onlyTitle}");
        Console.ReadKey(intercept: true);
    }
}