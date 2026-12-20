
using System;

namespace Module02.Homework02;

public class MiniShop09
{
    public static void Run()
    {
        // =====================================
        // 1. ДАННЫЕ ПОКУПКИ
        // =====================================

        string productName = "Laptop";

        decimal productPrice = 2500m;
        decimal accountBalance = 3000m;

        bool productAvailable = true;

        int quantity = 1;


        // =====================================
        // 2. АРИФМЕТИЧЕСКИЕ ОПЕРАЦИИ
        // =====================================

        decimal totalPrice = productPrice * quantity;

        decimal remainingBalance = accountBalance - totalPrice;


        // =====================================
        // 3. ЛОГИЧЕСКИЕ ПРОВЕРКИ
        // =====================================

        bool hasEnoughMoney = accountBalance >= totalPrice;

        bool canPurchase =
            productAvailable && hasEnoughMoney;


        // =====================================
        // 4. ВЫВОД ИНФОРМАЦИИ
        // =====================================

        Console.WriteLine("===== PRODUCT INFORMATION =====");

        Console.WriteLine($"Product: {productName}");
        Console.WriteLine($"Price: {productPrice:F2}");
        Console.WriteLine($"Quantity: {quantity}");
        Console.WriteLine($"Total: {totalPrice:F2}");

        Console.WriteLine();


        // =====================================
        // 5. УСЛОВИЯ
        // =====================================

        if (!productAvailable)
        {
            Console.WriteLine("Product is unavailable.");
        }
        else if (!hasEnoughMoney)
        {
            Console.WriteLine("Insufficient balance.");
        }
        else
        {
            Console.WriteLine("Purchase successful.");
            Console.WriteLine($"Remaining balance: {remainingBalance:F2}");
        }


        // =====================================
        // 6. ТЕРНАРНЫЙ ОПЕРАТОР
        // =====================================

        string purchaseStatus = canPurchase
            ? "Approved"
            : "Rejected";

        Console.WriteLine();
        Console.WriteLine($"Purchase status: {purchaseStatus}");
    }
}
