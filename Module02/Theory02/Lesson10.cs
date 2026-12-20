namespace Module02.Theory02;
using System.Text;
public class Lesson10
{
    public static void Run()
    {
// =====================================================================
// УРОК 10. switch / switch expression.
//
// Демонстрация:
//   * классический switch (case/break/default)
//   * switch expression (C# 8+): =>, _, or, when
//   * switch по int, char, string, bool
//   * несколько значений для одной ветки (case 1: case 2:)
//   * switch expression с диапазонами (< 18)
//   * типичные ошибки
//
// Запуск: Shift+F10 (Run). Не интерактивная.
// =====================================================================



Console.OutputEncoding = Encoding.UTF8;

// ---------------------------------------------------------------------
// Блок 1. Классический switch по int.
// ---------------------------------------------------------------------
int day = 3;

Console.WriteLine("=== Блок 1. switch по int (классический) ===");
Console.WriteLine($"day = {day}");

switch (day)
{
    case 1:
        Console.WriteLine("Понедельник");
        break;
    case 2:
        Console.WriteLine("Вторник");
        break;
    case 3:
        Console.WriteLine("Среда");
        break;
    case 4:
        Console.WriteLine("Четверг");
        break;
    case 5:
        Console.WriteLine("Пятница");
        break;
    case 6:
    case 7:
        // пустые case выше — fall-through намеренно
        Console.WriteLine("Выходной");
        break;
    default:
        Console.WriteLine("Ошибка: неверный день");
        break;
}
Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 2. switch expression — современный стиль.
// ---------------------------------------------------------------------
// То же самое, но короче и как выражение (возвращает значение).

Console.WriteLine("=== Блок 2. switch expression по int ===");
string dayName = day switch
{
    1 => "Понедельник",
    2 => "Вторник",
    3 => "Среда",
    4 => "Четверг",
    5 => "Пятница",
    6 or 7 => "Выходной",
    _ => "Ошибка: неверный день"
};

Console.WriteLine($"day = {day} → {dayName}");
Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 3. switch expression с or — несколько значений.
// ---------------------------------------------------------------------
int month = 4;

Console.WriteLine("=== Блок 3. switch expression с or ===");
string season = month switch
{
    12 or 1 or 2 => "Зима",
    3 or 4 or 5 => "Весна",
    6 or 7 or 8 => "Лето",
    9 or 10 or 11 => "Осень",
    _ => "Ошибка: месяц вне 1..12"
};

Console.WriteLine($"month = {month} → {season}");
Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 4. switch expression с диапазонами (relational patterns).
// ---------------------------------------------------------------------
// < 18, >= 18 — работают только в switch expression (pattern matching).

int age = 25;

Console.WriteLine("=== Блок 4. switch expression с диапазонами ===");
string category = age switch
{
    < 0 => "Ошибка: отрицательный возраст",
    < 18 => "Ребёнок",
    < 65 => "Взрослый",
    _ => "Пенсионер"
};

Console.WriteLine($"age = {age} → {category}");
Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 5. switch expression с when — сложные условия.
// ---------------------------------------------------------------------
int number = 42;

Console.WriteLine("=== Блок 5. switch expression с when ===");
string description = number switch
{
    0 => "ноль",
    > 0 when number % 2 == 0 => "положительное чётное",
    > 0 => "положительное нечётное",
    < 0 when number % 2 == 0 => "отрицательное чётное",
    _ => "отрицательное нечётное"
};

Console.WriteLine($"number = {number} → {description}");
Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 6. switch по char.
// ---------------------------------------------------------------------
char grade = 'B';

Console.WriteLine("=== Блок 6. switch по char ===");
switch (grade)
{
    case 'A':
        Console.WriteLine("Отлично");
        break;
    case 'B':
    case 'C':
        Console.WriteLine("Хорошо");
        break;
    case 'D':
        Console.WriteLine("Удовлетворительно");
        break;
    case 'F':
        Console.WriteLine("Плохо");
        break;
    default:
        Console.WriteLine("Неизвестная оценка");
        break;
}

// То же через switch expression:
string gradeText = grade switch
{
    'A' => "Отлично",
    'B' or 'C' => "Хорошо",
    'D' => "Удовлетворительно",
    'F' => "Плохо",
    _ => "Неизвестная оценка"
};
Console.WriteLine($"switch expression: {grade} → {gradeText}");
Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 7. switch по string.
// ---------------------------------------------------------------------
// ВАЖНО: switch по string — регистрозависимый (Ordinal).
// Нормализуем ввод (ToLower) ДО switch.

string command = "START";   // как будто ввели "START"
string normalized = command.Trim().ToLower();

Console.WriteLine("=== Блок 7. switch по string ===");
Console.WriteLine($"Ввод: \"{command}\" → нормализовано: \"{normalized}\"");

switch (normalized)
{
    case "start":
        Console.WriteLine("Запуск...");
        break;
    case "stop":
        Console.WriteLine("Остановка...");
        break;
    case "help":
        Console.WriteLine("Доступно: start, stop, help");
        break;
    default:
        Console.WriteLine($"Неизвестная команда: {normalized}");
        break;
}
Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 8. switch по bool — обычно не нужен, но работает.
// ---------------------------------------------------------------------
// Для bool лучше тернарник или if. Но для nullable bool? — switch оправдан.
// Покажем просто для демонстрации:

bool isActive = true;

Console.WriteLine("=== Блок 8. switch по bool ===");
switch (isActive)
{
    case true:
        Console.WriteLine("Активен");
        break;
    case false:
        Console.WriteLine("Неактивен");
        break;
}

// Лучше — тернарник:
Console.WriteLine($"Тернарник: {(isActive ? "Активен" : "Неактивен")}");
Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 9. switch expression с null (для string?).
// ---------------------------------------------------------------------
string? nullableInput = null;   // как будто ReadLine вернул null

Console.WriteLine("=== Блок 9. switch expression с null ===");
string nullHandling = nullableInput switch
{
    null => "null (нет данных)",
    "" => "пустая строка",
    "yes" => "да",
    "no" => "нет",
    _ => $"другое: {nullableInput}"
};

Console.WriteLine($"nullableInput = {(nullableInput ?? "null")} → {nullHandling}");
Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 10. Типичные ошибки (в комментариях).
// ---------------------------------------------------------------------
Console.WriteLine("=== Блок 10. Типичные ошибки ===");

// 10.1. Забытый break в классическом switch — ОШИБКА КОМПИЛЯЦИИ:
// switch (day)
// {
//     case 1:
//         Console.WriteLine("1");
//         // нет break → CS0163 (не скомпилируется)
//     case 2:
//         Console.WriteLine("2");
//         break;
// }

// 10.2. switch по double — ОШИБКА КОМПИЛЯЦИИ:
// double d = 1.5;
// switch (d) { ... }   // cannot switch on double

// 10.3. switch expression без _ — SwitchExpressionException в рантайме:
int unknown = 99;
// string res = unknown switch { 1 => "один", 2 => "два" };   // ⚠️ краш!
// Правильно:
string resSafe = unknown switch
{
    1 => "один",
    2 => "два",
    _ => "другое"
};
Console.WriteLine($"Безопасный switch: unknown = {unknown} → {resSafe}");

// 10.4. switch по строке без нормализации:
string rawInput = "Start";
switch (rawInput)   // case "start" не сработает
{
    case "start":
        Console.WriteLine("Не выполнится (регистр!)");
        break;
    default:
        Console.WriteLine($"⚠️ \"{rawInput}\" не совпало с \"start\" (регистр). Нужен ToLower().");
        break;
}

// 10.5. default в середине — работает, но плохой стиль:
// switch (x) { case 1: ... default: ... case 2: ... }  // ⚠️ default не в конце

Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 11. Итог.
// ---------------------------------------------------------------------
Console.WriteLine("=== Урок 10 завершён ===");
Console.WriteLine("switch expression — для простых соответствий. Классический switch — для сложных действий.");
Console.WriteLine("Всегда добавляй _ (default). Для string — нормализуй регистр.");
Console.WriteLine("Нажми Enter для выхода...");
Console.ReadLine();
    } 
}