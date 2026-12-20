using System.Globalization;

namespace Module02.Homework02;

public static class Task101
{
    public static void Run()
    {
        // Задание 1. Объявление переменных
        string customerName = "Alexander";
        int menuOption = 3;
        decimal accountBalance = 2500m;
        int cartItems = 4;

        // Задание 3. Switch Expression
        string pageTitle = menuOption switch
        {
            1 => "Home",
            2 => "Product Catalog",
            3 => "Shopping Cart",
            4 => "Customer Profile",
            5 => "Settings",
            6 => "Exit",
            _ => "Unknown Page"
        };

        // Задание 6. Вывод информации о клиенте и меню
        Console.WriteLine("===== CUSTOMER INFORMATION =====");
        Console.WriteLine($"Customer: {customerName}");
        Console.WriteLine($"Account balance: {accountBalance.ToString("F2", CultureInfo.InvariantCulture)}");
        Console.WriteLine($"Cart items: {cartItems}");
        Console.WriteLine();

        Console.WriteLine("===== MENU =====");
        Console.WriteLine($"Selected option: {menuOption}");
        Console.WriteLine($"Selected page: {pageTitle}");
        Console.WriteLine();

        // Задание 2. Switch Statement
        Console.WriteLine("===== ACTION =====");
        switch (menuOption)
        {
            case 1:
                Console.WriteLine("Opening home page...");
                break;
            case 2:
                Console.WriteLine("Opening product catalog...");
                break;
            case 3:
                Console.WriteLine("Opening shopping cart...");
                break;
            case 4:
                Console.WriteLine("Opening customer profile...");
                break;
            case 5:
                Console.WriteLine("Opening settings...");
                break;
            case 6:
                Console.WriteLine("Exiting application...");
                break;
            default:
                Console.WriteLine("Invalid menu option.");
                break;
        }

        Console.WriteLine();

        // Задание 4. Switch со строками
        string userCommand = "orders";

        Console.WriteLine("===== USER COMMAND =====");
        switch (userCommand)
        {
            case "profile":
                Console.WriteLine("Opening profile...");
                break;
            case "orders":
                Console.WriteLine("Opening orders...");
                break;
            case "catalog":
                Console.WriteLine("Opening catalog...");
                break;
            case "settings":
                Console.WriteLine("Opening settings...");
                break;
            default:
                Console.WriteLine("Unknown command.");
                break;
        }

        Console.WriteLine();

        // Задание 5. Группировка case
        int dayOfWeek = 1;

        Console.WriteLine("===== DAY OF WEEK =====");
        switch (dayOfWeek)
        {
            case 1:
            case 2:
            case 3:
            case 4:
            case 5:
                Console.WriteLine("Working day");
                break;
            case 6:
            case 7:
                Console.WriteLine("Weekend");
                break;
            default:
                Console.WriteLine("Invalid day");
                break;
        }
    }
}