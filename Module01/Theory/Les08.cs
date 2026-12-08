namespace Module01.Theory;
using System.Globalization;   // для CultureInfo
public class Les08
{
    public static void Run()
    {
// =====================================================================
// УРОК 8. Преобразование типов: неявное/явное, Parse, TryParse, const, var.
//
// Демонстрация:
//   * неявное преобразование (int → long, double, decimal)
//   * явное (long → int, double → int, с усечением и переполнением)
//   * checked / unchecked
//   * int.Parse / double.Parse / decimal.Parse (с исключением)
//   * int.TryParse (безопасно, возвращает bool)
//   * Convert.ToInt32
//   * const / var
//
// Запуск: Shift+F10 (Run).
// ⚠️ НЕ интерактивная (ReadLine не используем — только в практике).
// =====================================================================



Console.OutputEncoding = System.Text.Encoding.UTF8;

// ---------------------------------------------------------------------
// Блок 1. Неявное преобразование (implicit).
// ---------------------------------------------------------------------
// Безопасно: компилятор САМ делает, потери нет.

int small = 42;
long big = small;        // int → long
double d = small;         // int → double
decimal m = small;        // int → decimal

Console.WriteLine("=== Блок 1. Неявное ===");
Console.WriteLine($"int small = {small}");
Console.WriteLine($"long big = small → {big}   (тип: {big.GetType().Name})");
Console.WriteLine($"double d = small → {d}   (тип: {d.GetType().Name})");
Console.WriteLine($"decimal m = small → {m}   (тип: {m.GetType().Name})");
Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 2. Явное преобразование (explicit, cast) — усечение.
// ---------------------------------------------------------------------
// (int) отбрасывает дробную часть. Округления НЕТ.

double d2 = 3.99;
int i2 = (int)d2;        // 3, НЕ 4

Console.WriteLine("=== Блок 2. Явное (усечение) ===");
Console.WriteLine($"double d2 = {d2}");
Console.WriteLine($"(int)d2 = {i2}   (дробная часть ОТБРОШЕНА, не округлена)");
Console.WriteLine($"(int)-3.99 = {(int)-3.99}   (отрицательное — тоже отбрасывает)");
Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 3. Переполнение — тихое (unchecked).
// ---------------------------------------------------------------------
// long → int с переполнением, БЕЗ checked → тихо "заворачивается".
// ⚠️ Результат непредсказуем!

long bigLong = 5_000_000_000L;   // больше int.MaxValue
int overflow = (int)bigLong;      // тихое переполнение (unchecked по умолчанию)

Console.WriteLine("=== Блок 3. Переполнение (unchecked) ===");
Console.WriteLine($"long bigLong = {bigLong}");
Console.WriteLine($"(int)bigLong = {overflow}   ← тихое переполнение! ({int.MaxValue} макс)");
Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 4. checked — бросает OverflowException.
// ---------------------------------------------------------------------
// Мы НЕ используем try/catch (Урок 12) — только демонстрация в комментарии.
// checked((int)bigLong) — бросит OverflowException.
// Если НЕ поймать — программа упадёт. Поэтому НЕ выполняем.

Console.WriteLine("=== Блок 4. checked (в комментарии) ===");
Console.WriteLine("checked((int)5_000_000_000L) бросил бы OverflowException.");
Console.WriteLine("(Без try/catch — программа упала бы. Проверим — в Уроке 12.)");
Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 5. int.Parse / double.Parse / decimal.Parse.
// ---------------------------------------------------------------------
// Строка "42" → int.Parse → 42.
// Строка "3.14" → double.Parse (InvariantCulture, т.к. точка) → 3.14.

int parsedInt = int.Parse("42");
double parsedDouble = double.Parse("3.14", CultureInfo.InvariantCulture);
decimal parsedDecimal = decimal.Parse("99.99", CultureInfo.InvariantCulture);

Console.WriteLine("=== Блок 5. Parse ===");
Console.WriteLine($"int.Parse(\"42\") = {parsedInt}");
Console.WriteLine($"double.Parse(\"3.14\", Invariant) = {parsedDouble}");
Console.WriteLine($"decimal.Parse(\"99.99\", Invariant) = {parsedDecimal}");
Console.WriteLine("(int.Parse(\"abc\") бросил бы FormatException — краш! Урок 12.)");
Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 6. TryParse — безопасно (возвращает bool).
// ---------------------------------------------------------------------
// НЕ бросает исключение — возвращает true/false + out-значение.

Console.WriteLine("=== Блок 6. TryParse ===");

// 6.1. Успешный парсинг.
string good = "123";
bool ok1 = int.TryParse(good, out int result1);
Console.WriteLine($"int.TryParse(\"{good}\", out ...) → success={ok1}, number={result1}");

// 6.2. Неудачный парсинг (не число).
string bad = "abc";
bool ok2 = int.TryParse(bad, out int result2);
Console.WriteLine($"int.TryParse(\"{bad}\", out ...) → success={ok2}, number={result2} (default)");

// 6.3. Пустая строка.
string empty = "";
bool ok3 = int.TryParse(empty, out int result3);
Console.WriteLine($"int.TryParse(\"\", out ...) → success={ok3}, number={result3}");

// 6.4. Дробная строка для int.TryParse.
string decimalStr = "3.14";
bool ok4 = int.TryParse(decimalStr, out int result4);
Console.WriteLine($"int.TryParse(\"{decimalStr}\", out ...) → success={ok4}, number={result4}");

// 6.5. TryParse для double.
bool ok5 = double.TryParse("3.14", NumberStyles.Float, CultureInfo.InvariantCulture, out double d5);
Console.WriteLine($"double.TryParse(\"3.14\", Invariant, out ...) → success={ok5}, number={d5}");

Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 7. Convert — универсальный.
// ---------------------------------------------------------------------
// Работает с null (→ 0), с разными типами.

int c1 = Convert.ToInt32("42");           // 42
int c2 = Convert.ToInt32(42.7);            // 42 (банковское округление)
int c3 = Convert.ToInt32(42.5);            // 42 (к чётному)
int c4 = Convert.ToInt32(43.5);            // 44 (к чётному)
int c5 = Convert.ToInt32(null);            // 0 (не исключение!)
int c6 = Convert.ToInt32(true);            // 1
int c7 = Convert.ToInt32(false);           // 0

Console.WriteLine("=== Блок 7. Convert ===");
Console.WriteLine($"Convert.ToInt32(\"42\") = {c1}");
Console.WriteLine($"Convert.ToInt32(42.7) = {c2}   (округление)");
Console.WriteLine($"Convert.ToInt32(42.5) = {c3}   (к чётному!)");
Console.WriteLine($"Convert.ToInt32(43.5) = {c4}   (к чётному!)");
Console.WriteLine($"Convert.ToInt32(null) = {c5}   (null → 0)");
Console.WriteLine($"Convert.ToInt32(true) = {c6}");
Console.WriteLine($"Convert.ToInt32(false) = {c7}");
Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 8. const — константы.
// ---------------------------------------------------------------------
// const — значение известно на этапе компиляции, не меняется.

const double TaxRate = 0.2;                // НДС 20%
const int MaxLoginAttempts = 3;
const string DefaultCity = "Москва";
const double Pi = 3.14159;

decimal price = 1000m;
decimal totalWithTax = price * (1 + (decimal)TaxRate);

Console.WriteLine("=== Блок 8. const ===");
Console.WriteLine($"TaxRate = {TaxRate}   (НДС)");
Console.WriteLine($"MaxLoginAttempts = {MaxLoginAttempts}");
Console.WriteLine($"DefaultCity = {DefaultCity}");
Console.WriteLine($"Pi = {Pi}");
Console.WriteLine($"price = {price}, с НДС = {totalWithTax}");
Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 9. var — вывод типа.
// ---------------------------------------------------------------------
// var — тип выводится ОДИН раз при компиляции, навсегда.

var varInt = 42;              // int
var varDouble = 3.14;          // double
var varDecimal = 99.99m;       // decimal
var varString = "Привет";      // string
var varBool = true;            // bool

Console.WriteLine("=== Блок 9. var ===");
Console.WriteLine($"var varInt = 42 → тип: {varInt.GetType().Name}, значение: {varInt}");
Console.WriteLine($"var varDouble = 3.14 → тип: {varDouble.GetType().Name}, значение: {varDouble}");
Console.WriteLine($"var varDecimal = 99.99m → тип: {varDecimal.GetType().Name}, значение: {varDecimal}");
Console.WriteLine($"var varString = \"Привет\" → тип: {varString.GetType().Name}, значение: {varString}");
Console.WriteLine($"var varBool = true → тип: {varBool.GetType().Name}, значение: {varBool}");
Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 10. Практика — конвертация единиц.
// ---------------------------------------------------------------------
// const для коэффициентов, Parse/TryParse для ввода (демо на литералах).

const double MetersPerKilometer = 1000;
const double CentimetersPerMeter = 100;
const double MilesPerKilometer = 0.621371;

double distanceMeters = 2500;

double km = distanceMeters / MetersPerKilometer;
double cm = distanceMeters * CentimetersPerMeter;
double miles = km * MilesPerKilometer;

Console.WriteLine("=== Блок 10. Конвертация единиц ===");
Console.WriteLine($"Расстояние: {distanceMeters} м");
Console.WriteLine($"= {km} км");
Console.WriteLine($"= {cm} см");
Console.WriteLine($"= {miles:F2} миль");
Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 11. Итог.
// ---------------------------------------------------------------------
Console.WriteLine("=== Урок 8 завершён ===");
Console.WriteLine("TryParse — для пользовательского ввода. const — вместо магических чисел. var — когда тип очевиден.");



 // =========================================
        // 1. IMPLICIT CONVERSION
        // =========================================

        int carYear = 2021;

        // Неявное преобразование int в double.
        double yearAsDouble = carYear;

        Console.WriteLine("=== IMPLICIT CONVERSION ===");
        Console.WriteLine($"Car year: {carYear}");
        Console.WriteLine($"Year as double: {yearAsDouble}");
        Console.WriteLine();


        // =========================================
        // 2. EXPLICIT CONVERSION
        // =========================================

        double carWeight = 1450.75;

        // Явное преобразование double в int.
        // Дробная часть будет отброшена.
        int wholeWeight = (int)carWeight;

        Console.WriteLine("=== EXPLICIT CONVERSION ===");
        Console.WriteLine($"Original weight: {carWeight}");
        Console.WriteLine($"Whole weight: {wholeWeight}");
        Console.WriteLine();


        // =========================================
        // 3. PARSE
        // =========================================

        string priceInput = "5700";

        // Преобразование строки в decimal.
        decimal carPrice = decimal.Parse(priceInput);

        Console.WriteLine("=== PARSE ===");
        Console.WriteLine($"Price: {carPrice}");
        Console.WriteLine();


        // =========================================
        // 4. TRYPARSE
        // =========================================

        string yearInput = "2025";

        bool conversionSuccess =
            int.TryParse(yearInput, out int updatedYear);

        Console.WriteLine("=== TRYPARSE ===");
        Console.WriteLine($"Conversion successful: {conversionSuccess}");
        Console.WriteLine($"Updated year: {updatedYear}");
        Console.WriteLine();


        // =========================================
        // 5. CONST
        // =========================================

        const string CarBrand = "Volkswagen";
        const int MaxSpeed = 220;

        Console.WriteLine("=== CONST ===");
        Console.WriteLine($"Brand: {CarBrand}");
        Console.WriteLine($"Maximum speed: {MaxSpeed}");
        Console.WriteLine();


        // =========================================
        // 6. VAR
        // =========================================

        var model = "Polo";
        var isAvailable = true;
        var discount = 10.5m;

        Console.WriteLine("=== VAR ===");
        Console.WriteLine($"Model: {model}");
        Console.WriteLine($"Available: {isAvailable}");
        Console.WriteLine($"Discount: {discount}");
    }
}