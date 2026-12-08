namespace Module01.Theory;

using System.Globalization; // для CultureInfo
using System.Text; // для StringBuilder, Encoding

public class Les07
{
    public static void Run()
    {
// =====================================================================
// УРОК 7. Строки: интерполяция, форматирование, неизменяемость, StringBuilder.
//
// Демонстрация:
//   * литералы (обычные, @, """)
//   * Length, индексатор, диапазоны
//   * методы: ToUpper, Trim, Substring, IndexOf, Contains, Replace, PadLeft, PadRight
//   * интерполяция с форматированием: C, F, N, D, X, выравнивание
//   * StringComparison
//   * CultureInfo
//   * Encoding (UTF-8)
//   * StringBuilder
//
// Запуск: Shift+F10 (Run). Не интерактивная (без ReadLine — просто вывод).
// =====================================================================


        Console.OutputEncoding = Encoding.UTF8; // чтобы ₽ и кириллица отображались

// ---------------------------------------------------------------------
// Блок 1. Литералы строк.
// ---------------------------------------------------------------------
// Обычный, verbatim (@), raw (""").
        string normal = "Привет\nМир";
        string verbatim = @"C:\Users\Ivan\Documents";
        string verbatimQuote = @"Он сказал: ""Привет!""";
        string rawJson = """
                         {
                             "name": "Ivan",
                             "age": 25
                         }
                         """;

        Console.WriteLine("=== Блок 1. Литералы ===");
        Console.WriteLine($"normal:\n{normal}");
        Console.WriteLine($"verbatim: {verbatim}");
        Console.WriteLine($"verbatimQuote: {verbatimQuote}");
        Console.WriteLine($"rawJson:\n{rawJson}");
        Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 2. Length, индексатор, диапазоны.
// ---------------------------------------------------------------------
        string text = "Привет, мир!";

        Console.WriteLine("=== Блок 2. Length, индексатор, диапазоны ===");
        Console.WriteLine($"text = \"{text}\"");
        Console.WriteLine($"text.Length = {text.Length}");
        Console.WriteLine($"text[0] = '{text[0]}'  (первый)");
        Console.WriteLine($"text[^1] = '{text[^1]}'  (последний)");
        Console.WriteLine($"text[..6] = \"{text[..6]}\"  (первые 6)");
        Console.WriteLine($"text[8..] = \"{text[8..]}\"  (с 8-го до конца)");
        Console.WriteLine($"text[8..^1] = \"{text[8..^1]}\"  (с 8-го до предпоследнего)");
        Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 3. Регистр и Trim.
// ---------------------------------------------------------------------
        string messy = "   Привет Мир   ";

        Console.WriteLine("=== Блок 3. ToUpper, ToLower, Trim ===");
        Console.WriteLine($"Исходная: \"{messy}\"");
        Console.WriteLine($"Trim:     \"{messy.Trim()}\"");
        Console.WriteLine($"ToUpper:  \"{messy.Trim().ToUpper()}\"");
        Console.WriteLine($"ToLower:  \"{messy.Trim().ToLower()}\"");
        Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 4. Поиск, замена, подстрока.
// ---------------------------------------------------------------------
        string sentence = "Hello, World!";

        Console.WriteLine("=== Блок 4. Поиск, замена, подстрока ===");
        Console.WriteLine($"Исходная: \"{sentence}\"");
        Console.WriteLine($"IndexOf('o') = {sentence.IndexOf('o')}  (первое)");
        Console.WriteLine($"LastIndexOf('o') = {sentence.LastIndexOf('o')}  (последнее)");
        Console.WriteLine($"IndexOf('x') = {sentence.IndexOf('x')}  (не найдено = -1)");
        Console.WriteLine($"Contains(\"World\") = {sentence.Contains("World")}");
        Console.WriteLine($"StartsWith(\"Hello\") = {sentence.StartsWith("Hello")}");
        Console.WriteLine($"EndsWith(\"!\") = {sentence.EndsWith("!")}");
        Console.WriteLine($"Replace: \"{sentence.Replace("World", "C#")}\"");
        Console.WriteLine($"Substring(7, 5): \"{sentence.Substring(7, 5)}\"  (с 7, длина 5)");
        Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 5. Выравнивание (PadLeft, PadRight).
// ---------------------------------------------------------------------
// Таблица: имя | возраст | зарплата.
// PadRight — выравнивание по левому краю, PadLeft — по правому.

        string name1 = "Иван";
        string name2 = "Александр";
        int age1 = 25;
        int age2 = 30;
        decimal salary1 = 50000.50m;
        decimal salary2 = 120000m;

        Console.WriteLine("=== Блок 5. Выравнивание (PadLeft / PadRight) ===");
        Console.WriteLine($"{name1.PadRight(12)} | {age1.ToString().PadLeft(3)} | {salary1,15:F2}");
        Console.WriteLine($"{name2.PadRight(12)} | {age2.ToString().PadLeft(3)} | {salary2,15:F2}");
        Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 6. Интерполяция с форматированием (F, N, C, D, X).
// ---------------------------------------------------------------------
        decimal price = 79999.99m;
        double rating = 4.7;
        int count = 255;
        double percent = 0.156;

        Console.WriteLine("=== Блок 6. Форматирование ===");
        Console.WriteLine($"price:F2  = {price:F2}  (2 знака)");
        Console.WriteLine($"price:N2  = {price:N2}  (разделитель тысяч)");
        Console.WriteLine($"price:C   = {price:C}  (валюта)");
        Console.WriteLine($"price:C0  = {price:C0}  (валюта без копеек)");
        Console.WriteLine($"rating:F1 = {rating:F1}");
        Console.WriteLine($"count:D5  = {count:D5}  (5 цифр с ведущими нулями)");
        Console.WriteLine($"count:X   = {count:X}  (hex)");
        Console.WriteLine($"count:X4  = {count:X4}  (hex, 4 знака)");
        Console.WriteLine($"percent:P1 = {percent:P1}  (процент)");
        Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 7. Выравнивание через интерполяцию (width).
// ---------------------------------------------------------------------
        Console.WriteLine("=== Блок 7. Выравнивание через {x,width} ===");
        Console.WriteLine($"[{name1,10}]  (справа, ширина 10)");
        Console.WriteLine($"[{name1,-10}]  (слева, ширина 10)");
        Console.WriteLine($"[{price,15:F2}]  (справа, ширина 15, 2 знака)");
        Console.WriteLine($"[{price,-15:F2}]  (слева)");
        Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 8. StringComparison.
// ---------------------------------------------------------------------
        string a = "hello";
        string b = "HELLO";

        Console.WriteLine("=== Блок 8. StringComparison ===");
        Console.WriteLine($"a == b: {a == b}  (Ordinal, регистр важен)");
        Console.WriteLine($"a.Equals(b, OrdinalIgnoreCase): {a.Equals(b, StringComparison.OrdinalIgnoreCase)}");
        Console.WriteLine(
            $"a.StartsWith(\"HE\", OrdinalIgnoreCase): {a.StartsWith("HE", StringComparison.OrdinalIgnoreCase)}");
        Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 9. CultureInfo — разные локали.
// ---------------------------------------------------------------------
        Console.WriteLine("=== Блок 9. CultureInfo ===");
        Console.WriteLine($"ru-RU: {price.ToString("C", CultureInfo.GetCultureInfo("ru-RU"))}");
        Console.WriteLine($"en-US: {price.ToString("C", CultureInfo.GetCultureInfo("en-US"))}");
        Console.WriteLine($"de-DE: {price.ToString("C", CultureInfo.GetCultureInfo("de-DE"))}");
        Console.WriteLine($"Invariant: {price.ToString("C", CultureInfo.InvariantCulture)}");
        Console.WriteLine($"(CurrentCulture: {price:C})");
        Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 10. IsNullOrEmpty / IsNullOrWhiteSpace.
// ---------------------------------------------------------------------
        string nullStr = null!;
        string emptyStr = "";
        string whitespaceStr = "   ";

        Console.WriteLine("=== Блок 10. Проверка на null / пустоту ===");
        Console.WriteLine($"IsNullOrEmpty(null) = {string.IsNullOrEmpty(nullStr)}");
        Console.WriteLine($"IsNullOrEmpty(\"\") = {string.IsNullOrEmpty(emptyStr)}");
        Console.WriteLine($"IsNullOrEmpty(\"   \") = {string.IsNullOrEmpty(whitespaceStr)}");
        Console.WriteLine($"IsNullOrWhiteSpace(null) = {string.IsNullOrWhiteSpace(nullStr)}");
        Console.WriteLine($"IsNullOrWhiteSpace(\"   \") = {string.IsNullOrWhiteSpace(whitespaceStr)}");
        Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 11. String.Format (старый способ).
// ---------------------------------------------------------------------
// string.Format — альтернатива интерполяции. {0}, {1} — индексы.
        string formatted = string.Format("Привет, {0}! Тебе {1} лет. Зарплата: {2:C}.", name1, age1, salary1);
        Console.WriteLine("=== Блок 11. string.Format ===");
        Console.WriteLine(formatted);
        Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 12. StringBuilder.
// ---------------------------------------------------------------------
// Демонстрация: собираем большой текст. Без циклов (циклы — позже).
// Но смысл: каждое Append — БЕЗ создания новой строки.

        Console.WriteLine("=== Блок 12. StringBuilder ===");
        var sb = new StringBuilder();
        sb.AppendLine("=== Чек ===");
        sb.AppendLine($"Покупатель: {name1}");
        sb.AppendLine($"Товар:      {"Ноутбук",-15}");
        sb.AppendLine($"Цена:       {price,15:C}");
        sb.AppendLine($"Количество: {1,15}");
        sb.AppendLine($"Итого:      {price * 1,15:C}");
        sb.AppendLine("Спасибо за покупку!");

        string receipt = sb.ToString();
        Console.WriteLine(receipt);
        Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 13. Неизменяемость — иллюстрация.
// ---------------------------------------------------------------------
// ToUpper() НЕ меняет исходную строку, а возвращает новую.

        string original = "hello";
        string upper = original.ToUpper();

        Console.WriteLine("=== Блок 13. Неизменяемость ===");
        Console.WriteLine($"original после ToUpper: \"{original}\"  (не изменилась!)");
        Console.WriteLine($"upper: \"{upper}\"  (новая строка)");
        Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 14. Итог.
// ---------------------------------------------------------------------
        Console.WriteLine("=== Урок 7 завершён ===");
        Console.WriteLine("Строки — неизменяемы, StringBuilder — для сборки, интерполяция — для форматирования.");
        Console.WriteLine("Нажми Enter для выхода...");
        
// ----------------------------------------------------------------------
      //  информация об автомобиле
        // Исходные данные
        string carBrand = "Volkswagen";
        string carModel = "Polo";
        string carColor = "Black";
        int carYear = 2021;
        decimal carPrice = 5700.59m;

        // Интерполяция строк
        Console.WriteLine("===== CAR INFORMATION =====");
        Console.WriteLine($"Brand: {carBrand}");
        Console.WriteLine($"Model: {carModel}");
        Console.WriteLine($"Color: {carColor}");
        Console.WriteLine($"Year: {carYear}");
        Console.WriteLine($"Price: {carPrice:F2}");

        // Длина строки
        Console.WriteLine();
        Console.WriteLine($"Brand length: {carBrand.Length}");

        // Преобразование регистра
        Console.WriteLine($"Brand uppercase: {carBrand.ToUpper()}");
        Console.WriteLine($"Brand lowercase: {carBrand.ToLower()}");

        // Проверка содержимого
        Console.WriteLine(
            $"Contains 'wagen': {carBrand.Contains("wagen")}");

        // Замена текста
        string updatedBrand = carBrand.Replace("Volkswagen", "VW");

        Console.WriteLine($"Updated brand: {updatedBrand}");

        // StringBuilder
        StringBuilder report = new StringBuilder();

        report.AppendLine("===== CAR REPORT =====");
        report.AppendLine($"Brand: {carBrand}");
        report.AppendLine($"Model: {carModel}");
        report.AppendLine($"Year: {carYear}");
        report.AppendLine($"Price: {carPrice:F2}");

        Console.WriteLine();
        Console.WriteLine(report);
    }
}