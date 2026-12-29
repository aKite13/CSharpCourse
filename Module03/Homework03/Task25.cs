using System.Text;

namespace Module03.Homework03;

public static class Task25
{
    public static void Run()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Book book1 = new Book("Война и мир", "Лев Толстой");
        Book book2 = new Book("1984", "Джордж Оруэлл");
        Book book3 = new Book("Мастер и Маргарита", "Михаил Булгаков");

        Library library = new Library();
        library.AddBook(book1);
        library.AddBook(book2);
        library.AddBook(book3);
        Console.WriteLine($"Книг в библиотеке: {library.GetBookCount()}");
        library.PrintAllBooks();
        Console.ReadKey(intercept: true);
    }

    public class Book
    {
        public string Title { get; set; } = "";
        public string Author { get; set; } = "";

        public Book(string title, string author)
        {
            Title = title;
            Author = author;
        }
    }

    public class Library
    {
        private Book[] _books = new Book[100]; // массив объектов
        private int _count = 0;

        public void AddBook(Book book)
        {
            if (_count < _books.Length)
            {
                _books[_count] = book;
                _count++;
            }
        }

        public int GetBookCount() => _count;

        public void PrintAllBooks()
        {
            for (int i = 0; i < _count; i++)
            {
                Console.WriteLine($"  {i + 1}. \"{_books[i].Title}\" — {_books[i].Author}");
            }
        }
    }
}