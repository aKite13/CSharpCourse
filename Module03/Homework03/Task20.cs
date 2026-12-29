using System.Text;

namespace Module03.Homework03;

public class Task20
{
    class Book
    {
        public string Title { get; set; } = "";

        public string Author { get; set; } = "";

        public int Pages { get; set; }

        public Book(string title, string author, int pages)
        {
            Title = string.IsNullOrWhiteSpace(title) ? "Без названия" : title;
            Author = string.IsNullOrWhiteSpace(author) ? "Неизвестен" : author; 
            Pages = pages < 0 ? 0 : pages;
        }

        public string GetInfo()
        {
            return $"\"{Title}\" — {Author}, {Pages} стр.";
        }
    }


    public static void Run()
    {
        Book book1 = new Book("Война и мир", "Лев Толстой", 1225);
        Console.WriteLine(book1.GetInfo());

        Book book2 = new Book("", "  ", -50);
        Console.WriteLine(book2.GetInfo());
        Console.ReadKey(intercept: true);
    }
}