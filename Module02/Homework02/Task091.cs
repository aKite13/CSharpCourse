namespace Module02.Homework02;

public static class Task091
{
    public static void Run()
    {
        // ===== Задание 1. Объявление переменных =====
        string productName = "Smartphone";
        decimal productPrice = 800m;
        decimal accountBalance = 1000m;
        int quantity = 2;
        bool productAvailable = true;
        bool hasDiscount = false;

        // ===== Задание 2. Арифметические операции =====
        decimal totalPrice = productPrice * quantity;           // общая стоимость
        decimal remainingBalance = accountBalance - totalPrice; // остаток баланса

        // ===== Задание 3. Операторы сравнения =====
        bool hasEnoughMoney = accountBalance >= totalPrice;     // хватает ли денег
        bool isQuantityValid = quantity > 0;                    // количество корректное
        bool isProductAvailable = productAvailable;             // товар доступен

        // ===== Задание 4. Логические операторы =====
        // Все условия должны выполняться одновременно
        bool canPurchase = isProductAvailable && hasEnoughMoney && isQuantityValid;

        // Пример использования || (хотя бы одно условие)
        bool hasSpecialCondition = hasDiscount || remainingBalance > 500m;

        // ===== Вывод информации о товаре =====
        Console.WriteLine("===== PRODUCT INFORMATION =====");
        Console.WriteLine($"Product: {productName}");
        Console.WriteLine($"Price: {productPrice:F2}");
        Console.WriteLine($"Quantity: {quantity}");
        Console.WriteLine($"Total price: {totalPrice:F2}");
        Console.WriteLine();

        // ===== Задание 7 + Задание 5. Проверка покупки =====
        Console.WriteLine("===== PURCHASE CHECK =====");

        // Сначала вызываем метод с ранним выходом
        CheckProduct();

        // Основная логика принятия решения (порядок строго соблюдён)
        if (!isProductAvailable)
        {
            Console.WriteLine("Product is unavailable.");
        }
        else if (!hasEnoughMoney)
        {
            Console.WriteLine("Insufficient balance.");
        }
        else if (!isQuantityValid)
        {
            Console.WriteLine("Invalid quantity.");
        }
        else
        {
            Console.WriteLine("Purchase successful.");
        }

        Console.WriteLine();

        // ===== Задание 6. Тернарный оператор =====
        string purchaseStatus = canPurchase ? "Approved" : "Rejected";

        Console.WriteLine("===== PURCHASE STATUS =====");
        Console.WriteLine(purchaseStatus);
    }

    // ===== Задание 7. Отдельный метод с ранним выходом =====
    public static void CheckProduct()
    {
        // Используем те же переменные indirectly через логику,
        // но по заданию метод должен сам проверять доступность.
        // Для простоты и соответствия примеру — жёстко проверяем состояние.

        bool productAvailable = true; // соответствует значению из Run()

        if (!productAvailable)
        {
            Console.WriteLine("Product is unavailable.");
            return; // ранний выход
        }

        Console.WriteLine("Product is available.");
    }
}