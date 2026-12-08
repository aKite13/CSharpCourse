using System.Globalization;
using System.Text;

namespace Module01.Homework
{
    public static class Task08
    {
        public static void Run()
        {
            Console.OutputEncoding = Encoding.UTF8;

            // const — PascalCase по соглашению.
            const double MetersPerKilometer = 1000.0;
            const double CentimetersPerMeter = 100.0;
            const double MetersPerMile = 1609.344;
            const decimal PoundsToKilograms = 0.45359237m;

            Console.Write("Как тебя зовут? ");
            string name = Console.ReadLine()!.Trim();

            // distance — NumberStyles.Float (не Any).
            Console.Write("Введи расстояние в метрах: ");
            string distanceInput = Console.ReadLine()!.Trim();
            bool distanceSuccess = double.TryParse(
                distanceInput, NumberStyles.Float, CultureInfo.InvariantCulture, out double distanceMeters);
            Console.WriteLine($"Парсинг успешен: {distanceSuccess}, значение: {distanceMeters}");

            // weight — NumberStyles.Number (не Any).
            Console.Write("Введи вес в фунтах: ");
            string weightInput = Console.ReadLine()!.Trim();
            bool weightSuccess = decimal.TryParse(
                weightInput, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal weightPounds);
            Console.WriteLine($"Парсинг успешен: {weightSuccess}, значение: {weightPounds}");

            // Конвертации.
            double kilometers = distanceMeters / MetersPerKilometer;
            double centimeters = distanceMeters * CentimetersPerMeter;
            var miles = distanceMeters / MetersPerMile;
            var kg = weightPounds * PoundsToKilograms;

            // Карточка.
            Console.WriteLine();
            Console.WriteLine($"=== КАРТОЧКА: {name.ToUpper()} ===");
            Console.WriteLine("Расстояние:");
            Console.WriteLine($"  В метрах:      {distanceMeters} м");
            Console.WriteLine($"  В километрах:  {kilometers:F2} км");
            Console.WriteLine($"  В сантиметрах: {centimeters} см");
            Console.WriteLine($"  В милях:       {miles:F2} миль");
            Console.WriteLine();
            Console.WriteLine("Вес:");
            Console.WriteLine($"  В фунтах:      {weightPounds} фунтов");
            Console.WriteLine($"  В килограммах: {kg:F2} кг");
            Console.WriteLine();

            Console.Write("Нажми любую клавишу для выхода...");
            Console.ReadKey(intercept: true);
        }
    }
}