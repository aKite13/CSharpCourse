using System.Text;

namespace Module02.Homework02;

public static class Task121
{
    public static void Run()
    {
   

        // ===== Часть 2. Работа с enum =====
        OrderStatus orderStatus = OrderStatus.Processing;
        PaymentMethod paymentMethod = PaymentMethod.Card;
        UserRole userRole = UserRole.Customer;

        Console.WriteLine("===== ENUM INFORMATION =====");
        Console.WriteLine($"Статус заказа: {orderStatus}");
        Console.WriteLine($"Числовое значение статуса: {(int)orderStatus}");
        Console.WriteLine($"Способ оплаты: {paymentMethod}");
        Console.WriteLine($"Числовое значение способа оплаты: {(int)paymentMethod}");
        Console.WriteLine($"Роль пользователя: {userRole}");
        Console.WriteLine();

        // ===== Часть 3. Switch с enum =====
        Console.WriteLine("===== ORDER STATUS =====");

        switch (orderStatus)
        {
            case OrderStatus.Created:
                Console.WriteLine("Order created");
                break;
            case OrderStatus.Processing:
                Console.WriteLine("Order is processing");
                break;
            case OrderStatus.Shipped:
                Console.WriteLine("Order shipped");
                break;
            case OrderStatus.Delivered:
                Console.WriteLine("Order delivered");
                break;
            case OrderStatus.Cancelled:
                Console.WriteLine("Order cancelled");
                break;
            default:
                Console.WriteLine("Unknown order status");
                break;
        }
        Console.WriteLine();

        // ===== Часть 4. Создание Tuple =====
        var product = (
            Name: "Volkswagen Polo",
            Year: 2021,
            Price: 5700.59m,
            Weight: 1.457,
            IsAvailable: true
        );

        Console.WriteLine("===== PRODUCT INFORMATION =====");
        Console.WriteLine($"Название: {product.Name}");
        Console.WriteLine($"Год: {product.Year}");
        Console.WriteLine($"Цена: {product.Price:F2}");
        Console.WriteLine($"Вес: {product.Weight:F3}");
        Console.WriteLine($"В наличии: {product.IsAvailable}");
        Console.WriteLine();

        // ===== Часть 5. Изменение Tuple =====
        product.Price = 5500.00m;
        product.IsAvailable = false;

        Console.WriteLine("===== UPDATED PRODUCT =====");
        Console.WriteLine($"Название: {product.Name}");
        Console.WriteLine($"Год: {product.Year}");
        Console.WriteLine($"Цена: {product.Price:F2}");
        Console.WriteLine($"Вес: {product.Weight:F3}");
        Console.WriteLine($"В наличии: {product.IsAvailable}");
        Console.WriteLine();

        // ===== Часть 6. Deconstruction =====
        var customer = (
            Name: "Alexander",
            Age: 25,
            Balance: 2500m
        );

        // Распаковка кортежа
        var (customerName, customerAge, customerBalance) = customer;

        Console.WriteLine("===== CUSTOMER INFORMATION =====");
        Console.WriteLine($"Имя: {customerName}");
        Console.WriteLine($"Возраст: {customerAge}");
        Console.WriteLine($"Баланс: {customerBalance:F2}");
        Console.WriteLine();

        // ===== Часть 7. Сравнение кортежей =====
        var product1 = ("Laptop", 1200m);
        var product2 = ("Laptop", 1200m);
        var product3 = ("Phone", 800m);

        Console.WriteLine("===== TUPLE COMPARISON =====");
        Console.WriteLine(product1 == product2);   // True
        Console.WriteLine(product1 == product3);   // False

        // Объяснение:
        // Кортежи сравниваются по значениям всех элементов.
        // product1 и product2 содержат одинаковые данные ("Laptop" и 1200),
        // поэтому результат сравнения — true.
        // product3 имеет другие значения, поэтому сравнение с product1 даёт false.
    }
}

// ===== Часть 1. Создание перечислений =====
// Перечисления объявляем в конце файла

enum OrderStatus
{
    Created,      // 0
    Processing,   // 1
    Shipped,      // 2
    Delivered,    // 3
    Cancelled     // 4
}

enum PaymentMethod
{
    Cash,           // 0
    Card,           // 1
    BankTransfer,   // 2
    Online          // 3
}

enum UserRole
{
    Guest,          // 0
    Customer,       // 1
    Manager,        // 2
    Administrator   // 3
}