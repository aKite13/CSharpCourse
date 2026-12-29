using System.Text;

namespace Module03.Homework03;

public class Task21
{
    public static void Run()
    {
        Console.OutputEncoding = Encoding.UTF8;

        Book b1 = new Book("Война и мир", "Лев Толстой", 1225);
        Book b2 = new Book("Мастер и Маргарита", "Михаил Булгаков");
        Book b3 = new Book("1984");
        Console.WriteLine(b1.GetInfo());
        Console.WriteLine(b2.GetInfo());
        Console.WriteLine(b3.GetInfo());

        b1.SetTitle("Анна Каренина");
        Console.WriteLine(b1.GetInfo()); // Title изменился на "Анна Каренина"

        b1.SetTitle(""); // guard — не меняется
        Console.WriteLine(b1.GetInfo()); // всё ещё "Анна Каренина"
        Console.ReadKey(intercept: true);
    }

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

        public Book(string title, string author) : this(title, author, 0)
        {
        }

        public Book(string title) : this(title, "Неизвестен", 0)
        {
        }

        // public void SetTitle(string title)
        // {
        //     if (string.IsNullOrWhiteSpace(title))
        //     {
        //         return;
        //     }
        //
        //     Title = title;
        // }
        public void SetTitle(string Title)   // ← параметр Title (большая буква) — shadowing!
        {
            if (string.IsNullOrWhiteSpace(Title))
            {
                return;
            }

            this.Title = Title;   // ← слева this.Title — свойство, справа Title — параметр
        }

        public string GetInfo()
        {
            return $"\"{Title}\" — {Author}, {Pages} стр.";
        }
    }
}