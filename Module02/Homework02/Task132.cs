namespace Module02.Homework02;

using System.Globalization;

public class Task132
{
    public static void Run()
    {
        // Часть 1. Методы с разными типами возвращаемых значений
        Console.WriteLine("===== PART 1: RETURN TYPES =====");
        PrintWelcome();
        string customerName = GetCustomerName();
        int customerAge = GetCustomerAge();
        decimal orderAmount = 4501.50m;
        decimal discount = CalculateDiscount(orderAmount, customerAge);
        bool isAdult = IsAdult(customerAge);
        (string title, decimal price, int year) productInfo = GetProductInfo();

        Console.WriteLine($"Customer: {customerName}, Age: {customerAge}, Adult: {isAdult}");
        Console.WriteLine($"Discount: {discount.ToString("F2", CultureInfo.InvariantCulture)}");
        Console.WriteLine(
            $"Product: {productInfo.title}, Price: {productInfo.price.ToString("F2", CultureInfo.InvariantCulture)}, Year: {productInfo.year}");
        Console.WriteLine();

        // Часть 2. Параметры и аргументы
        Console.WriteLine("===== PART 2: PARAMETERS & ARGUMENTS =====");
        decimal unitPrice = 1500.50m;
        int quantity = 3;
        decimal totalPrice = CalculateTotalPrice(unitPrice, quantity);
        Console.WriteLine($"Total price: {totalPrice.ToString("F2", CultureInfo.InvariantCulture)}");
        Console.WriteLine();

        // Часть 3. Перегрузка методов
        Console.WriteLine("===== PART 3: OVERLOADS =====");
        int sumTwoInts = CalculateSum(10, 20);
        int sumThreeInts = CalculateSum(10, 20, 30);
        decimal sumDecimals = CalculateSum(12.5m, 7.25m);
        Console.WriteLine($"Sum(10, 20) = {sumTwoInts}");
        Console.WriteLine($"Sum(10, 20, 30) = {sumThreeInts}");
        Console.WriteLine($"Sum(12.5, 7.25) = {sumDecimals.ToString("F2", CultureInfo.InvariantCulture)}");
        Console.WriteLine();

        // Часть 4. out
        Console.WriteLine("===== PART 4: OUT =====");
        if (TryGetProductYear("2021", out int validYear))
        {
            Console.WriteLine($"Parsed '2021' -> {validYear}");
        }
        else
        {
            Console.WriteLine("Failed to parse '2021'");
        }

        if (TryGetProductYear("Volkswagen", out int invalidYear))
        {
            Console.WriteLine($"Parsed 'Volkswagen' -> {invalidYear}");
        }
        else
        {
            Console.WriteLine("Failed to parse 'Volkswagen'");
        }

        Console.WriteLine();

        // Часть 5. ref
        Console.WriteLine("===== PART 5: REF =====");
        decimal balance = 2500m;
        IncreaseBalance(ref balance, 500m);
        Console.WriteLine($"Updated balance: {balance.ToString("F2", CultureInfo.InvariantCulture)}");
        Console.WriteLine();

        // Часть 6. Optional и Named Arguments
        Console.WriteLine("===== PART 6: OPTIONAL & NAMED ARGUMENTS =====");
        PrintCustomer("Alexander");
        PrintCustomer("Alexander", 28);
        PrintCustomer(city: "Kharkiv", name: "Alexander", age: 28);
        Console.WriteLine();

        // Часть 7. Локальная функция
        Console.WriteLine("===== PART 7: LOCAL FUNCTION =====");
        int CalculateSquare(int number) => number * number;

        int numberToSquare = 8;
        int squareResult = CalculateSquare(numberToSquare);
        Console.WriteLine($"Square of {numberToSquare} = {squareResult}");
        Console.WriteLine();

        // Часть 8. Рефакторинг (заказ)
        Console.WriteLine("===== PART 8: ORDER REFACTORING =====");
        PrintOrderCustomerInfo(customerName, "Kharkiv");
        decimal orderTotal = CalculateOrderTotal(unitPrice, quantity, discount);
        PrintOrderSummary(productInfo.title, quantity, discount, orderTotal);
    }

    // --- Часть 1 ---
    public static void PrintWelcome()
    {
        Console.WriteLine("Welcome to the C# course!");
    }

    public static string GetCustomerName() => "Alexander";

    public static int GetCustomerAge() => 28;

    public static decimal CalculateDiscount(decimal amount, int age)
    {
        if (age >= 60)
        {
            return amount * 0.15m;
        }

        if (amount >= 3000m)
        {
            return amount * 0.10m;
        }

        return 0m;
    }

    public static bool IsAdult(int age) => age >= 18;

    public static (string Title, decimal Price, int Year) GetProductInfo()
    {
        return ("Golf Mk8", 1500.50m, 2021);
    }

    // --- Часть 2 ---
    public static decimal CalculateTotalPrice(decimal price, int quantity)
    {
        return price * quantity;
    }

    // --- Часть 3 ---
    public static int CalculateSum(int a, int b) => a + b;

    public static int CalculateSum(int a, int b, int c) => a + b + c;

    public static decimal CalculateSum(decimal a, decimal b) => a + b;

    // --- Часть 4 ---
    public static bool TryGetProductYear(string input, out int year)
    {
        return int.TryParse(input?.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out year);
    }

    // --- Часть 5 ---
    public static void IncreaseBalance(ref decimal balance, decimal amount)
    {
        balance += amount;
    }

    // --- Часть 6 ---
    public static void PrintCustomer(string name, int age = 18, string city = "Unknown")
    {
        Console.WriteLine($"Name: {name}, Age: {age}, City: {city}");
    }

    // --- Часть 8 ---
    private static void PrintOrderCustomerInfo(string customerName, string city)
    {
        Console.WriteLine($"Order customer: {customerName} ({city})");
    }

    private static decimal CalculateOrderTotal(decimal unitPrice, int quantity, decimal discount)
    {
        decimal subtotal = CalculateTotalPrice(unitPrice, quantity);
        decimal finalTotal = subtotal - discount;
        return finalTotal < 0m ? 0m : finalTotal;
    }

    private static void PrintOrderSummary(string productTitle, int quantity, decimal discount, decimal finalTotal)
    {
        Console.WriteLine($"Item: {productTitle}, Qty: {quantity}");
        Console.WriteLine($"Discount applied: {discount.ToString("F2", CultureInfo.InvariantCulture)}");
        Console.WriteLine($"Final total: {finalTotal.ToString("F2", CultureInfo.InvariantCulture)}");
    }
}