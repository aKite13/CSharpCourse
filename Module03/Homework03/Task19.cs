using System.Text;

namespace Module03.Homework03;

public class Task19
{
    public class Book
    {
        public string Title { get; set; } = ""; // —** автосвойство.

        public string Author { get; set; } = ""; // —** автосвойство.  
        private int _pages = 0;

        public int Pages
        {
            get => _pages;
            set => _pages = value < 0 ? 0 : value;
        }
    }

    public static void Run()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Book book = new Book
        {
            Title = "Война и мир",
            Author = "Лев Толстой",
            Pages = 1225
        };
        Console.WriteLine($"{book.Title} — {book.Author}, {book.Pages} стр.");
        book.Pages = -50;
        Console.WriteLine($"После Pages = -50: {book.Pages}  (нормализовано к 0)");
        Console.ReadKey(intercept: true);
    }
}