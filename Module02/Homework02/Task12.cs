using System.Globalization;
using System.Text;

namespace Module02.Homework02;

public static class Task12
{
    public static void Run()
    {
        Console.OutputEncoding = Encoding.UTF8;

        // ===== 1. Ввод типа транспорта =====
        Console.Write("Тип транспорта (Car, Bus, Train, Bike, Plane): ");
        string transportInput = Console.ReadLine()!.Trim();

        // Guard: парсинг + проверка, что значение действительно существует в enum
        if (!Enum.TryParse<TransportType>(transportInput, ignoreCase: true, out TransportType transport)
            || !Enum.IsDefined(transport))
        {
            Console.WriteLine("Ошибка: неизвестный тип транспорта.");
            return;
        }

        // ===== 2. Ввод расстояния =====
        Console.Write("Расстояние (км): ");
        string distanceInput = Console.ReadLine()!.Trim();

        // Guard: не удалось распознать число
        if (!double.TryParse(distanceInput, NumberStyles.Float, CultureInfo.InvariantCulture, out double distanceKm))
        {
            Console.WriteLine("Ошибка: расстояние не распознано.");
            return;
        }

        // Guard: расстояние должно быть положительным
        if (distanceKm <= 0)
        {
            Console.WriteLine("Ошибка: расстояние должно быть положительным.");
            return;
        }

        // ===== 3. Получаем скорость и стоимость за км через switch expression + кортеж =====
        (double speedKmh, decimal costPerKm) = transport switch
        {
            TransportType.Car   => (90.0, 10m),
            TransportType.Bus   => (60.0, 5m),
            TransportType.Train => (100.0, 8m),
            TransportType.Bike  => (20.0, 0m),
            TransportType.Plane => (800.0, 50m),
            _                   => (0.0, 0m)   // защита (после IsDefined сюда не попадём)
        };

        // ===== 4. Вычисления =====
        double timeHours = distanceKm / speedKmh;
        decimal totalCost = (decimal)distanceKm * costPerKm;

        // Дополнительно: часы + минуты
        int totalMinutes = (int)(timeHours * 60);
        int hours = totalMinutes / 60;
        int minutes = totalMinutes % 60;

        // ===== 5. Красивый вывод =====
        Console.WriteLine();
        Console.WriteLine("=== Поездка ===");
        Console.WriteLine($"Транспорт:  {transport}");
        Console.WriteLine($"Расстояние: {distanceKm} км");
        Console.WriteLine($"Скорость:   {speedKmh} км/ч");
        Console.WriteLine($"Время:      {timeHours:F2} ч ({hours} ч {minutes} мин)");
        Console.WriteLine($"Стоимость:  {totalCost:N2} ₽");

        // ===== 6. Пауза =====
        Console.ReadKey(intercept: true);
    }
}

// Enum объявляем в конце файла (требование при top-level / для чистоты)
enum TransportType
{
    Car,
    Bus,
    Train,
    Bike,
    Plane
}