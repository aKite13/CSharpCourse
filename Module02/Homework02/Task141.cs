using System.Globalization;
using System.Text;

namespace Module02.Homework02;

public static class Task141
{
    public static void Run()
    {
        Console.OutputEncoding = Encoding.UTF8;
        CultureInfo culture = CultureInfo.InvariantCulture;

        // Часть 1. Создание массивов
        string[] customerNames =
        {
            "Alexander",
            "John",
            "Michael",
            "David",
            "Robert"
        };

        string[] cities =
        {
            "Kharkiv",
            "Kyiv",
            "Lviv",
            "Odesa",
            "Dnipro"
        };

        decimal[] productPrices =
        {
            1500.50m,
            2500.75m,
            3500.00m,
            1200.25m,
            4500.90m
        };

        Console.WriteLine("=== Часть 1. Длины массивов ===");
        Console.WriteLine($"customerNames.Length: {customerNames.Length}");
        Console.WriteLine($"cities.Length: {cities.Length}");
        Console.WriteLine($"productPrices.Length: {productPrices.Length}");
        Console.WriteLine();

        // Часть 2. Работа с индексами
        Console.WriteLine("=== Часть 2. Работа с индексами ===");
        Console.WriteLine($"Первое имя: {customerNames[0]}");
        Console.WriteLine($"Последнее имя: {customerNames[customerNames.Length - 1]}");
        Console.WriteLine($"Второй город: {cities[1]}");
        Console.WriteLine($"Последняя цена: {productPrices[productPrices.Length - 1].ToString("F2", culture)}");
        Console.WriteLine();

        // Часть 3. Цикл for
        Console.WriteLine("=== Часть 3. Клиенты и цены ===");
        for (int i = 0; i < customerNames.Length; i++)
        {
            Console.WriteLine($"{i + 1}. {customerNames[i]}");
        }

        Console.WriteLine("Цены:");
        for (int i = 0; i < productPrices.Length; i++)
        {
            Console.WriteLine(productPrices[i].ToString("F2", culture));
        }
        Console.WriteLine();

        // Часть 4. Цикл foreach
        Console.WriteLine("=== Часть 4. Города и длина названий ===");
        foreach (string city in cities)
        {
            Console.WriteLine($"{city} — {city.Length} символов");
        }
        Console.WriteLine();

        // Часть 5. Вычисления
        Console.WriteLine("=== Часть 5. Статистика по ценам ===");
        decimal totalPrice = 0m;
        decimal maxPrice = productPrices[0];
        decimal minPrice = productPrices[0];

        foreach (decimal price in productPrices)
        {
            totalPrice += price;
            if (price > maxPrice)
            {
                maxPrice = price;
            }

            if (price < minPrice)
            {
                minPrice = price;
            }
        }

        decimal averagePrice = totalPrice / productPrices.Length;
        Console.WriteLine($"Общая стоимость: {totalPrice.ToString("F2", culture)}");
        Console.WriteLine($"Средняя стоимость: {averagePrice.ToString("F2", culture)}");
        Console.WriteLine($"Максимальная стоимость: {maxPrice.ToString("F2", culture)}");
        Console.WriteLine($"Минимальная стоимость: {minPrice.ToString("F2", culture)}");
        Console.WriteLine();

        // Часть 6. Методы Array
        Console.WriteLine("=== Часть 6. Методы Array ===");
        string[] copiedNames = new string[customerNames.Length];
        Array.Copy(customerNames, copiedNames, customerNames.Length);
        Console.WriteLine($"Копия создана: {string.Join(", ", copiedNames)}");

        Array.Sort(copiedNames);
        Console.WriteLine($"После Array.Sort: {string.Join(", ", copiedNames)}");

        Array.Reverse(copiedNames);
        Console.WriteLine($"После Array.Reverse: {string.Join(", ", copiedNames)}");

        int michaelIndex = Array.IndexOf(customerNames, "Michael");
        Console.WriteLine($"Индекс \"Michael\" в исходном массиве: {michaelIndex}");

        string? startsWithD = Array.Find(customerNames, name => name.StartsWith("D"));
        Console.WriteLine($"Первое имя на \"D\": {startsWithD ?? "не найдено"}");

        bool hasRobert = Array.Exists(customerNames, name => name == "Robert");
        Console.WriteLine($"Существует \"Robert\": {hasRobert}");
        Console.WriteLine();

        // Часть 7. Многомерный массив
        Console.WriteLine("=== Часть 7. Таблица продаж ===");
        int[,] sales =
        {
            { 10, 20, 30 },
            { 15, 25, 35 },
            { 20, 30, 40 }
        };

        int rowCount = sales.GetLength(0);
        int colCount = sales.GetLength(1);

        for (int row = 0; row < rowCount; row++)
        {
            for (int col = 0; col < colCount; col++)
            {
                Console.Write($"{sales[row, col],4}");
            }
            Console.WriteLine();
        }

        Console.WriteLine($"Количество строк: {rowCount}");
        Console.WriteLine($"Количество столбцов: {colCount}");
        Console.WriteLine($"Общее количество элементов: {sales.Length}");
        Console.WriteLine();

        // Часть 8. Проверка границ массива
        Console.WriteLine("=== Часть 8. Проверка границ массива ===");
        string[] sampleItems = { "First", "Second", "Third" };
        const int targetIndex = 2;

        if (targetIndex >= 0 && targetIndex < sampleItems.Length)
        {
            Console.WriteLine($"Элемент с индексом {targetIndex} существует: {sampleItems[targetIndex]}");
        }
        else
        {
            Console.WriteLine($"Индекс {targetIndex} выходит за пределы массива.");
        }

        Console.ReadKey(intercept: true);
    }
}