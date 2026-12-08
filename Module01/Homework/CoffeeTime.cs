using System.Globalization;
using System.Text;

namespace Module01.Homework;

public static class CoffeeTime     // ← static class
{
    public static void Run()
    {
        Console.OutputEncoding = Encoding.UTF8;

        const decimal VatRate = 0.2m;
        const decimal TipRate = 0.1m;
        const string CafeName = "COFFEE TIME";

        Console.Write("Имя клиента: ");
        string customerName = Console.ReadLine()!.Trim();

        Console.Write("Название напитка: ");
        string drinkName = Console.ReadLine()!.Trim();

        Console.Write("Цена за 1 шт: ");
        string priceInput = Console.ReadLine()!.Trim();
        decimal.TryParse(priceInput, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal pricePerItem);

        Console.Write("Количество: ");
        string quantityInput = Console.ReadLine()!.Trim();
        int.TryParse(quantityInput, NumberStyles.Integer, CultureInfo.InvariantCulture, out int quantity);

        // Расчёты.
        decimal subtotal = pricePerItem * quantity;
        decimal vat = subtotal * VatRate;
        decimal tip = subtotal * TipRate;
        var total = subtotal + vat + tip;

        // Подготовка вывода.
        string upperName = customerName.ToUpper();
        string divider = new string('=', 40);
        string dashLine = new string('-', 40);
        string centeredTitle = CafeName.PadLeft((40 + CafeName.Length) / 2).PadRight(40);

        // Чек.
        Console.WriteLine(divider);
        Console.WriteLine(centeredTitle);
        Console.WriteLine(divider);
        Console.WriteLine($"{"Клиент:",-15}{upperName}");
        Console.WriteLine(dashLine);
        Console.WriteLine($"{"Напиток:",-15}{drinkName}");
        Console.WriteLine($"{"Цена:",-15}{pricePerItem:C}");
        Console.WriteLine($"{"Кол-во:",-15}{quantity}");
        Console.WriteLine($"{"Подытог:",-15}{subtotal:C}");
        Console.WriteLine($"{"НДС (20%):",-15}{vat:C}");
        Console.WriteLine($"{"Чаевые(10%):",-15}{tip:C}");
        Console.WriteLine(divider);
        Console.WriteLine($"{"ИТОГО:",-15}{total:C}");
        Console.WriteLine(divider);
        Console.WriteLine($"Спасибо за заказ, {upperName}!");
        Console.WriteLine(divider);

        // Пауза с приглашением.
        Console.WriteLine();
        Console.Write("Нажми любую клавишу для выхода...");
        Console.ReadKey(intercept: true);
    }
}