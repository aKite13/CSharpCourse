using System.Text;
namespace Module03.Theory03;

public class Lesson25
{
    public static void Run()
    {
        // =====================================================================
// УРОК 25. Композиция и отношения между объектами.
//
// Демонстрация (реальные сценарии, НЕ математика):
//   * объект как поле (Car → Engine) — композиция
//   * массив объектов как поле (Library → Book[]) — агрегация
//   * ассоциация (Order → Customer)
//   * has-a vs is-a (объяснение)
//   * инициализация вложенных объектов
//   * защита от null — инициализация полей-объектов
//
// Запуск: Shift+F10 (Run). НЕ интерактивная.
// =====================================================================



        Console.OutputEncoding = Encoding.UTF8;

// ---------------------------------------------------------------------
// Блок 1. Композиция: Car → Engine (объект как поле).
// ---------------------------------------------------------------------
        Console.WriteLine("=== Блок 1. Композиция: Car → Engine ===");

        Car car = new Car("Toyota Camry");
        car.SetEnginePower(200);
        car.SetFuelType("Бензин");

        Console.WriteLine($"Машина: {car.Model}");
        Console.WriteLine($"Двигатель: {car.GetEnginePower()} л.с., {car.GetFuelType()}");
        Console.WriteLine("(Car сам создаёт Engine — композиция)");
        Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 2. Агрегация: Library → Book[] (массив объектов).
// ---------------------------------------------------------------------
        Console.WriteLine("=== Блок 2. Агрегация: Library → Book[] ===");

        Book book1 = new Book("Война и мир", "Лев Толстой");
        Book book2 = new Book("1984", "Джордж Оруэлл");
        Book book3 = new Book("Мастер и Маргарита", "Михаил Булгаков");

        Library library = new Library();
        library.AddBook(book1);
        library.AddBook(book2);
        library.AddBook(book3);

        Console.WriteLine($"В библиотеке книг: {library.GetBookCount()}");
        library.PrintAllBooks();
        Console.WriteLine("(книги переданы снаружи — могут жить отдельно)");
        Console.WriteLine($"book1.Title вне библиотеки: {book1.Title}");
        Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 3. Ассоциация: Order → Customer.
// ---------------------------------------------------------------------
        Console.WriteLine("=== Блок 3. Ассоциация: Order → Customer ===");

        Customer customer = new Customer { Name = "Иван Петров" };
        Order order = new Order
        {
            Number = 42,
            Customer = customer,
            Amount = 1500m
        };

        Console.WriteLine($"Заказ #{order.Number}");
        Console.WriteLine($"Покупатель: {order.Customer.Name}");
        Console.WriteLine($"Сумма: {order.Amount:C}");
        Console.WriteLine("(Order знает о Customer — ассоциация)");
        Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 4. Инициализация вложенного объекта — инициализатор.
// ---------------------------------------------------------------------
        Console.WriteLine("=== Блок 4. Инициализатор вложенного объекта ===");

        Car car2 = new Car("BMW X5")
        {
            // Вложенный объект задаётся через инициализатор
        };
        car2.SetEnginePower(300);

// Другой способ — через конструктор (сложнее, но возможно)
        Console.WriteLine($"Машина 2: {car2.Model}, {car2.GetEnginePower()} л.с.");
        Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 5. has-a vs is-a (объяснение).
// ---------------------------------------------------------------------
        Console.WriteLine("=== Блок 5. has-a vs is-a ===");
        Console.WriteLine("Car HAS-A Engine     — композиция (поле Engine)");
        Console.WriteLine("Library HAS-A Book[] — агрегация (массив Book)");
        Console.WriteLine("Order HAS-A Customer — ассоциация (поле Customer)");
        Console.WriteLine("Dog IS-A Animal      — наследование (Урок 42, позже)");
        Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 6. Защита от null — инициализация полей-объектов.
// ---------------------------------------------------------------------
        Console.WriteLine("=== Блок 6. Защита от null ===");

        Order safeOrder = new Order();
// Customer инициализирован в поле — даже без set не будет null
        Console.WriteLine($"safeOrder.Customer.Name = \"{safeOrder.Customer.Name}\"  (не null — инициализировано)");
        Console.WriteLine();


// ---------------------------------------------------------------------
// Блок 7. Итог.
// ---------------------------------------------------------------------
        Console.WriteLine("=== Урок 25 завершён ===");
        Console.WriteLine("Объект как поле = has-a. Три типа: ассоциация, агрегация, композиция.");
        Console.WriteLine("Инициализируй поля-объекты — избегай NullReferenceException.");
        Console.WriteLine("Нажми Enter для выхода...");
        Console.ReadLine();
    }

// =====================================================================
// Класс Engine — часть Car (композиция).
// =====================================================================

public class Engine
{
    public int HorsePower { get; set; }
    public string FuelType { get; set; } = "";
}

// =====================================================================
// Класс Car — композиция с Engine.
// Engine создаётся ВНУТРИ Car (не передаётся снаружи).
// =====================================================================

public class Car
{
    public string Model { get; set; } = "";

    // Engine — private поле, создаётся внутри Car
    private Engine _engine = new Engine();

    public Car(string model)
    {
        Model = model;
    }

    public void SetEnginePower(int hp) => _engine.HorsePower = hp;
    public int GetEnginePower() => _engine.HorsePower;

    public void SetFuelType(string fuel) => _engine.FuelType = fuel;
    public string GetFuelType() => _engine.FuelType;
}

// =====================================================================
// Класс Book — самостоятельный объект (агрегация в Library).
// =====================================================================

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

// =====================================================================
// Класс Library — агрегация с Book[] (массив объектов, Урок 14).
// Книги передаются снаружи через AddBook — могут существовать отдельно.
// =====================================================================

public class Library
{
    private Book[] _books = new Book[100];   // массив объектов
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

// =====================================================================
// Класс Customer — самостоятельный объект (ассоциация в Order).
// =====================================================================

public class Customer
{
    public string Name { get; set; } = "";
}

// =====================================================================
// Класс Order — ассоциация с Customer.
// Customer передаётся снаружи (через инициализатор), может существовать отдельно.
// =====================================================================

public class Order
{
    public int Number { get; set; }
    public Customer Customer { get; set; } = new Customer();   // инициализирован — не null
    public decimal Amount { get; set; }
}
    }
