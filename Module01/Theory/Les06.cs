namespace Module01.Theory;

public class Les06
{
  
    public static void Run()
    {
// =====================================================================
// УРОК 6. Переменные и примитивные типы.
//
// Демонстрация:
//   * все примитивные типы: int, long, double, decimal, bool, char
//   * литералы, суффиксы (L, f, m, d)
//   * диапазоны через MinValue / MaxValue
//   * переполнение (checked / unchecked)
//   * неточность double vs точность decimal
//   * default значения
//   * область видимости (вложенные блоки, методы)
//
// Запуск: Shift+F10 (Run) — программа НЕ интерактивная.
// =====================================================================

// ---------------------------------------------------------------------
// Блок 1. Объявление и инициализация.
// ---------------------------------------------------------------------
// int age; — объявили, но НЕ инициализировали.
// Если попробовать Console.WriteLine(age) — компилятор ОШИБКА CS0165.
// Мы сразу инициализируем — так проще.

int age = 25;                        // int (32-бит) — "по умолчанию" для целых
long worldPopulation = 8_100_000_000L;   // long (64-бит), суффикс L обязателен
double temperature = 36.6;           // double — литерал без суффикса = double
decimal accountBalance = 1234.56m;   // decimal, суффикс m ОБЯЗАТЕЛЕН
bool isStudent = false;
char grade = 'A';
string fullName = "Иван Петров";

Console.WriteLine("=== Блок 1. Объявление и инициализация ===");
Console.WriteLine($"age = {age} (тип int)");
Console.WriteLine($"worldPopulation = {worldPopulation} (тип long)");
Console.WriteLine($"temperature = {temperature} (тип double)");
Console.WriteLine($"accountBalance = {accountBalance} (тип decimal)");
Console.WriteLine($"isStudent = {isStudent} (тип bool)");
Console.WriteLine($"grade = {grade} (тип char)");
Console.WriteLine($"fullName = {fullName} (тип string)");
Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 2. Все целочисленные типы — диапазоны.
// ---------------------------------------------------------------------
// Каждый целочисленный тип имеет MinValue и MaxValue — константы BCL.
// sizeof(T) — размер в байтах (встроенный оператор C#).

Console.WriteLine("=== Блок 2. Целочисленные типы ===");
Console.WriteLine($"sbyte:  {sbyte.MinValue} … {sbyte.MaxValue} ({sizeof(sbyte)} байт)");
Console.WriteLine($"byte:   {byte.MinValue} … {byte.MaxValue} ({sizeof(byte)} байт)");
Console.WriteLine($"short:  {short.MinValue} … {short.MaxValue} ({sizeof(short)} байт)");
Console.WriteLine($"ushort: {ushort.MinValue} … {ushort.MaxValue} ({sizeof(ushort)} байт)");
Console.WriteLine($"int:    {int.MinValue} … {int.MaxValue} ({sizeof(int)} байт)");
Console.WriteLine($"uint:   {uint.MinValue} … {uint.MaxValue} ({sizeof(uint)} байт)");
Console.WriteLine($"long:   {long.MinValue} … {long.MaxValue} ({sizeof(long)} байт)");
Console.WriteLine($"ulong:  {ulong.MinValue} … {ulong.MaxValue} ({sizeof(ulong)} байт)");
Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 3. Литералы — разные форматы записи.
// ---------------------------------------------------------------------
// 0x — hex, 0b — binary, _ — разделитель для читаемости.

int decimalLiteral = 255;
int hexLiteral = 0xFF;           // 255
int binaryLiteral = 0b1111_1111; // 255
int withUnderscores = 1_000_000; // 1 миллион

Console.WriteLine("=== Блок 3. Литералы ===");
Console.WriteLine($"decimal:  {decimalLiteral}");
Console.WriteLine($"hex 0xFF: {hexLiteral}");
Console.WriteLine($"bin 0b11111111: {binaryLiteral}");
Console.WriteLine($"with _:   {withUnderscores}");
Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 4. Переполнение int (по умолчанию — unchecked, тихое).
// ---------------------------------------------------------------------
// int.MaxValue + 1 = int.MinValue (тихо, без ошибки).
// checked(...) — бросит OverflowException.
// Мы НЕ используем try/catch (Урок 12) — поэтому checked-пример
// покажу в комментарии, а выполню только unchecked.

int maxInt = int.MaxValue;
int overflow = maxInt + 1;   // тихо "завернулось" в MinValue

Console.WriteLine("=== Блок 4. Переполнение int ===");
Console.WriteLine($"int.MaxValue       = {maxInt}");
Console.WriteLine($"int.MaxValue + 1    = {overflow}  ← тихое переполнение!");
Console.WriteLine("(Проверка checked(...) бросила бы OverflowException — Урок 12.)");
Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 5. double vs decimal — неточность.
// ---------------------------------------------------------------------
// double НЕ может точно представить 0.1 и 0.2.
// decimal МОЖЕТ — он десятичный.

double d1 = 0.1 + 0.2;
decimal m1 = 0.1m + 0.2m;

Console.WriteLine("=== Блок 5. double vs decimal ===");
Console.WriteLine($"double  0.1 + 0.2 = {d1}   ← неточность!");
Console.WriteLine($"decimal 0.1m + 0.2m = {m1}   ← точно!");
Console.WriteLine($"double  0.1 + 0.2 == 0.3 ?  {d1 == 0.3}");
Console.WriteLine($"decimal 0.1m + 0.2m == 0.3m ?  {m1 == 0.3m}");
Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 6. Спец. значения double.
// ---------------------------------------------------------------------
// NaN, PositiveInfinity, NegativeInfinity, Epsilon.

double nan = double.NaN;
double posInf = double.PositiveInfinity;
double negInf = double.NegativeInfinity;

Console.WriteLine("=== Блок 6. Спец. значения double ===");
Console.WriteLine($"double.NaN = {nan}");
Console.WriteLine($"double.PositiveInfinity = {posInf}");
Console.WriteLine($"double.NegativeInfinity = {negInf}");
Console.WriteLine($"(NaN никогда не равен сам себе: {nan} == {nan} ? {nan == nan})");
Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 7. bool и логические операторы (без if — просто вычисления).
// ---------------------------------------------------------------------
// Операторы: && (И), || (ИЛИ), ! (НЕ), ==, !=, >, <, >=, <=.
// Все они возвращают bool.

bool a = true;
bool b = false;
bool andResult = a && b;   // false
bool orResult = a || b;    // true
bool notA = !a;            // false
bool comparison = 10 > 5;  // true
bool inRange = 15 >= 10 && 15 <= 20;   // true (два сравнения через &&)

Console.WriteLine("=== Блок 7. bool и логика ===");
Console.WriteLine($"true && false = {andResult}");
Console.WriteLine($"true || false = {orResult}");
Console.WriteLine($"!true = {notA}");
Console.WriteLine($"10 > 5 = {comparison}");
Console.WriteLine($"15 >= 10 && 15 <= 20 = {inRange}");
Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 8. char — один символ.
// ---------------------------------------------------------------------
// 'A' = 65, 'a' = 97 в Unicode (UTF-16).
// Спецсимволы: '\n' (новая строка), '\t' (таб), '\'' (апостроф).

char letter = 'A';
char digit = '5';
char cyrillic = 'Ж';
char newLine = '\n';
char quote = '\'';

Console.WriteLine("=== Блок 8. char ===");
Console.WriteLine($"letter = {letter}");
Console.WriteLine($"digit = {digit}");
Console.WriteLine($"cyrillic = {cyrillic}");
Console.WriteLine($"(int)letter = {(int)letter}   ← 'A' = 65 в Unicode");
Console.WriteLine($"(int)cyrillic = {(int)cyrillic}   ← 'Ж' = 1046 в Unicode");
Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 9. default значения.
// ---------------------------------------------------------------------
// default(T) — значение по умолчанию для типа.
// int → 0, bool → false, char → '\0', double → 0.0, decimal → 0.0m.
// Для reference types (string, классы) → null.

int defaultInt = default(int);                 // 0
bool defaultBool = default(bool);              // false
char defaultChar = default(char);              // '\0'
double defaultDouble = default(double);        // 0.0
string defaultString = default(string)!;       // null (с ! — чтобы компилятор не ругался)

Console.WriteLine("=== Блок 9. default значения ===");
Console.WriteLine($"default(int) = {defaultInt}");
Console.WriteLine($"default(bool) = {defaultBool}");
Console.WriteLine($"default(char) = '{(int)defaultChar}' (код 0)");
Console.WriteLine($"default(double) = {defaultDouble}");
Console.WriteLine($"default(string) = {(defaultString == null ? "null" : defaultString)}");
Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 10. Область видимости — вложенные блоки.
// ---------------------------------------------------------------------
// Внутренний блок видит внешние переменные, но НЕ наоборот.
// Переменная уничтожается при выходе из блока.

int outerVariable = 100;

{
    // Внутренний блок.
    
    int innerVariable = 200;

    Console.WriteLine("=== Блок 10. Область видимости ===");
    Console.WriteLine($"Внутри блока: outerVariable = {outerVariable} (видна)");
    Console.WriteLine($"Внутри блока: innerVariable = {innerVariable} (видна)");
}

// Console.WriteLine(innerVariable); // ← ОШИБКА компиляции: не видна снаружи

Console.WriteLine($"Снаружи блока: outerVariable = {outerVariable}");
Console.WriteLine("(innerVariable снаружи НЕ видна — была бы ошибка компиляции.)");
Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 11. Соглашения об именах.
// ---------------------------------------------------------------------
// camelCase — локальные, PascalCase — методы/классы.
// Осмысленные имена: totalPrice, а не tp.
// _camelCase — для private-полей (ООП — позже).

string userName = "Мария";           // camelCase — локальная
decimal totalPrice = 999.99m;        // camelCase
int itemCount = 3;                    // camelCase
// (методы/классы — PascalCase: Task01, Run — но их мы уже видели.)

Console.WriteLine("=== Блок 11. Соглашения об именах ===");
Console.WriteLine($"userName = {userName}   (camelCase)");
Console.WriteLine($"totalPrice = {totalPrice}   (camelCase)");
Console.WriteLine($"itemCount = {itemCount}   (camelCase)");
Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 12. Итог.
// ---------------------------------------------------------------------
Console.WriteLine("=== Урок 6 завершён ===");
Console.WriteLine("Ты познакомился со всеми примитивными типами C#.");
Console.WriteLine("Ключевое: int для целых, decimal для денег, double для науки.");
Console.WriteLine("Нажми Enter для выхода...");
Console.ReadLine();
    }  
}