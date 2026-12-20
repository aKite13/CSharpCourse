namespace Module02.Theory02;

using System.Text;


public class Lesson12
{
    public static void Run()
    {
    // =====================================================================
// УРОК 12. enum и кортежи (tuples).
//
// Демонстрация:
//   * enum — базовое использование, числовые значения, базовый тип byte
//   * enum + switch (классический и expression)
//   * Enum.Parse, TryParse, IsDefined
//   * кортежи — безымянные, именованные, изменение, deconstruction
//   * сравнение кортежей
//   * switch по кортежу (pattern matching)
//
// Запуск: Shift+F10 (Run). НЕ интерактивная (без ReadLine).
// =====================================================================
Console.OutputEncoding = Encoding.UTF8;
// ---------------------------------------------------------------------
// Блок 1. enum — базовое использование.
// ---------------------------------------------------------------------
// DayOfWeek — enum, объявлен в конце файла (после top-level statements).
// Значения: Monday=0, Tuesday=1, ... Sunday=6.

Console.WriteLine("=== Блок 1. enum — базовое ===");

DayOfWeek today = DayOfWeek.Wednesday;
Console.WriteLine($"today = {today}");
Console.WriteLine($"ToString() = {today.ToString()}");
Console.WriteLine($"(int)today = {(int)today}");
Console.WriteLine($"Обратное приведение (DayOfWeek)2 = {(DayOfWeek)2}");
Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 2. Явные числовые значения.
// ---------------------------------------------------------------------
// Priority — enum с явными значениями (1..4).
// Базовый тип — byte (1 байт вместо 4).

Console.WriteLine("=== Блок 2. Явные значения + базовый тип ===");

Priority p = Priority.High;
Console.WriteLine($"Priority.High → имя: {p}, число: {(int)p}");
Console.WriteLine($"sizeof(Priority) = {sizeof(Priority)} байт (byte)");

// Low=1, Medium=2, High=3, Critical=4
Console.WriteLine($"Low={(int)Priority.Low}, Medium={(int)Priority.Medium}, High={(int)Priority.High}, Critical={(int)Priority.Critical}");
Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 3. enum + классический switch.
// ---------------------------------------------------------------------
Console.WriteLine("=== Блок 3. enum + классический switch ===");

DayOfWeek day = DayOfWeek.Saturday;

switch (day)
{
    case DayOfWeek.Saturday:
    case DayOfWeek.Sunday:
        Console.WriteLine($"{day} — выходной");
        break;
    default:
        Console.WriteLine($"{day} — рабочий день");
        break;
}
Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 4. enum + switch expression (современный стиль).
// ---------------------------------------------------------------------
Console.WriteLine("=== Блок 4. enum + switch expression ===");

string dayType = day switch
{
    DayOfWeek.Saturday or DayOfWeek.Sunday => "выходной",
    _ => "рабочий"
};
Console.WriteLine($"{day} — {dayType}");

// Ещё пример: день → расписание
int workHours = day switch
{
    DayOfWeek.Monday or DayOfWeek.Tuesday or DayOfWeek.Wednesday
        or DayOfWeek.Thursday or DayOfWeek.Friday => 8,
    DayOfWeek.Saturday => 6,
    DayOfWeek.Sunday => 0,
    _ => 0
};
Console.WriteLine($"Рабочих часов: {workHours}");
Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 5. Enum.Parse / Enum.TryParse / Enum.IsDefined.
// ---------------------------------------------------------------------
Console.WriteLine("=== Блок 5. Enum.Parse / TryParse / IsDefined ===");

// 5.1. Enum.Parse — строка → enum (бросает исключение при ошибке).
DayOfWeek parsed = Enum.Parse<DayOfWeek>("Friday");
Console.WriteLine($"Enum.Parse<DayOfWeek>(\"Friday\") = {parsed}");

// 5.2. Enum.TryParse — безопасно (возвращает bool).
string input1 = "Monday";
if (Enum.TryParse<DayOfWeek>(input1, out DayOfWeek result1))
{
    Console.WriteLine($"TryParse(\"{input1}\") → {result1}");
}

// 5.3. ignoreCase — игнорировать регистр.
string input2 = "wednesday";
if (Enum.TryParse<DayOfWeek>(input2, ignoreCase: true, out DayOfWeek result2))
{
    Console.WriteLine($"TryParse(\"{input2}\", ignoreCase) → {result2}");
}

// 5.4. ЛОВУШКА: TryParse принимает числа!
string input3 = "999";
if (Enum.TryParse<DayOfWeek>(input3, out DayOfWeek result3))
{
    Console.WriteLine($"TryParse(\"{input3}\") → {result3} (но это НЕ день недели!)");
    Console.WriteLine($"  IsDefined → {Enum.IsDefined(result3)}  ← вот это проверяет");
}

// 5.5. Полный паттерн: TryParse + IsDefined.
string input4 = "999";
if (!Enum.TryParse<DayOfWeek>(input4, out DayOfWeek result4) || !Enum.IsDefined(result4))
{
    Console.WriteLine($"'{input4}' — не день недели");
}

// 5.6. IsDefined по имени (тоже работает).
Console.WriteLine($"IsDefined(typeof(DayOfWeek), \"Monday\") = {Enum.IsDefined(typeof(DayOfWeek), "Monday")}");
Console.WriteLine($"IsDefined(typeof(DayOfWeek), \"Funday\") = {Enum.IsDefined(typeof(DayOfWeek), "Funday")}");
Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 6. Кортежи — базовое использование.
// ---------------------------------------------------------------------
Console.WriteLine("=== Блок 6. Кортежи — базовое ===");

// Безымянный кортеж — доступ через Item1, Item2.
(string, int) unnamed = ("Иван", 25);
Console.WriteLine($"unnamed.Item1 = {unnamed.Item1}");
Console.WriteLine($"unnamed.Item2 = {unnamed.Item2}");

// Именованный — читаемо.
(string name, int age) person = ("Мария", 30);
Console.WriteLine($"person.name = {person.name}");
Console.WriteLine($"person.age = {person.age}");
Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 7. Изменение элементов кортежа.
// ---------------------------------------------------------------------
Console.WriteLine("=== Блок 7. Изменение кортежа ===");

(string name, int age) user = ("Иван", 25);
Console.WriteLine($"До: {user.name}, {user.age}");

user.age = 26;               // изменить одно поле
Console.WriteLine($"После изменения age: {user.name}, {user.age}");

user = ("Мария", 30);         // заменить кортеж целиком
Console.WriteLine($"После замены: {user.name}, {user.age}");
Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 8. Deconstruction — распаковка.
// ---------------------------------------------------------------------
Console.WriteLine("=== Блок 8. Deconstruction ===");

(string name, int age) employee = ("Иван", 25);

// С var — типы выводятся.
var (n, a) = employee;
Console.WriteLine($"var (n, a) = employee → n={n}, a={a}");

// С явными типами.
(string nn, int aa) = employee;
Console.WriteLine($"(string nn, int aa) = employee → nn={nn}, aa={aa}");

// С заранее объявленными переменными.
string nameOut;
int ageOut;
(nameOut, ageOut) = employee;
Console.WriteLine($"(nameOut, ageOut) = employee → nameOut={nameOut}, ageOut={ageOut}");

// Игнорировать элемент через _.
var (justName, _) = employee;
Console.WriteLine($"var (justName, _) = employee → justName={justName}");
Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 9. Сравнение кортежей.
// ---------------------------------------------------------------------
Console.WriteLine("=== Блок 9. Сравнение кортежей ===");

var t1 = (1, 2);
var t2 = (1, 2);
var t3 = (1, 3);

Console.WriteLine($"(1,2) == (1,2) -> {t1 == t2}");
Console.WriteLine($"(1,2) == (1,3) -> {t1 == t3}");
Console.WriteLine($"(1,2) <= (1,3) -> {t1.CompareTo(t3) <= 0} (лексикографически)");
Console.WriteLine($"(1,5) < (2,0)  -> {(1, 5).CompareTo((2, 0)) < 0} (первый элемент важнее)");
Console.WriteLine($"(1,2).Equals((1,2)) -> {t1.Equals(t2)}");

// ---------------------------------------------------------------------
// Блок 10. switch по кортежу — pattern matching.
// ---------------------------------------------------------------------
Console.WriteLine("=== Блок 10. switch по кортежу ===");

int x = 0;
int y = 5;

string position = (x, y) switch
{
    (0, 0) => "начало координат",
    (_, 0) => "на оси X",
    (0, _) => "на оси Y",
    _ => "в плоскости"
};

Console.WriteLine($"({x}, {y}) → {position}");

// Ещё пример: оценка по баллам и посещаемости.
int score = 85;
int attendance = 90;

string grade = (score, attendance) switch
{
    (>= 90, >= 90) => "A — отлично",
    (>= 70, >= 70) => "B — хорошо",
    (>= 50, _) => "C — удовлетворительно",
    _ => "F — плохо"
};

Console.WriteLine($"Баллы: {score}, посещаемость: {attendance} → {grade}");
Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 11. Интересный пример: enum + tuple + switch вместе.
// ---------------------------------------------------------------------
Console.WriteLine("=== Блок 11. enum + tuple + switch вместе ===");

// Система обработки заказов.
OrderStatus orderStatus = OrderStatus.Shipped;
int orderNumber = 42;
decimal orderAmount = 1299.99m;

// Определяем, что можно делать с заказом (tuple: можно ли отменить, текст).
(bool canCancel, string message) = orderStatus switch
{
    OrderStatus.Created => (true, "Заказ создан. Можно отменить."),
    OrderStatus.Paid => (true, "Заказ оплачен. Отмена — с возвратом."),
    OrderStatus.Shipped => (false, "Заказ отправлен. Отмена невозможна."),
    OrderStatus.Delivered => (false, "Заказ доставлен. Можно вернуть в течение 14 дней."),
    OrderStatus.Cancelled => (false, "Заказ отменён."),
    _ => (false, "Неизвестный статус.")
};

Console.WriteLine($"Заказ #{orderNumber} на сумму {orderAmount:C}");
Console.WriteLine($"Статус: {orderStatus}");
Console.WriteLine($"Можно отменить: {canCancel}");
Console.WriteLine($"Сообщение: {message}");
Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 12. Итог.
// ---------------------------------------------------------------------
Console.WriteLine("=== Урок 12 завершён ===");
Console.WriteLine("enum — для фиксированных наборов (статусы, дни, типы).");
Console.WriteLine("Кортеж — для объединения значений (возврат из метода, промежуточные результаты).");
Console.WriteLine("Enum.TryParse + Enum.IsDefined — безопасный парсинг.");
Console.WriteLine("switch по кортежу — элегантная логика с несколькими условиями.");
Console.WriteLine("Нажми Enter для выхода...");
Console.ReadLine();

// =====================================================================
// ОБЪЯВЛЕНИЯ enum — ПОСЛЕ top-level statements (требование C#).
// Компилятор видит их независимо от порядка — top-level код уже может
// использовать их по имени.
// =====================================================================


    }
    /// <summary>Дни недели. По умолчанию: Monday=0, Tuesday=1, ..., Sunday=6.</summary>
    enum DayOfWeek
    {
        Monday,
        Tuesday,
        Wednesday,
        Thursday,
        Friday,
        Saturday,
        Sunday
    }

    /// <summary>Приоритет задачи. Базовый тип — byte, значения 1..4.</summary>
    enum Priority : byte
    {
        Low = 1,
        Medium = 2,
        High = 3,
        Critical = 4
    }

    /// <summary>Статус заказа в интернет-магазине.</summary>
    enum OrderStatus
    {
        Created,
        Paid,
        Shipped,
        Delivered,
        Cancelled
    }
}