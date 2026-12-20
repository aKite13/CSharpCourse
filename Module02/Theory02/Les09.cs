namespace Module02.Theory02;
using System.Globalization;
public class Les09
{
    public static void Run()
    {
// =====================================================================
// УРОК 9. Операторы и условия: if/else, &&, ||, !, return, тернарник.
//
// Демонстрация:
//   * арифметика (особенно % и целочисленное деление)
//   * сравнения, логические операторы, короткое замыкание
//   * if / else if / else
//   * return в if (guard clauses)
//   * тернарный оператор ? :
//   * типичные ошибки (в комментариях)
//
// Запуск: Shift+F10 (Run). НЕ интерактивная (без ReadLine).
// =====================================================================
// ---------------------------------------------------------------------
// Блок 1. Арифметика — особенно % и целочисленное деление.
// ---------------------------------------------------------------------
int a = 10;
int b = 3;

Console.WriteLine("=== Блок 1. Арифметика ===");
Console.WriteLine($"10 + 3  = {a + b}");
Console.WriteLine($"10 - 3  = {a - b}");
Console.WriteLine($"10 * 3  = {a * b}");
Console.WriteLine($"10 / 3  = {a / b}   ← ЦЕЛОЧИСЛЕННОЕ! (не 3.33)");
Console.WriteLine($"10 % 3  = {a % b}   ← остаток (10 = 3*3 + 1)");
Console.WriteLine($"10.0/3  = {10.0 / 3}   ← дробное (один операнд double)");
Console.WriteLine($"10/3.0  = {10 / 3.0}   ← то же самое");

// Проверка чётности через %:
int number = 7;
bool isEven = number % 2 == 0;
Console.WriteLine($"{number} чётное? {isEven}");
Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 2. Составные присваивания и ++/--.
// ---------------------------------------------------------------------
int x = 10;

Console.WriteLine("=== Блок 2. Составные присваивания ===");
x += 5;   Console.WriteLine($"x += 5  → {x}");
x -= 3;   Console.WriteLine($"x -= 3  → {x}");
x *= 2;   Console.WriteLine($"x *= 2  → {x}");
x /= 4;   Console.WriteLine($"x /= 4  → {x}");
x %= 4;   Console.WriteLine($"x %= 4  → {x}");

// Префикс vs постфикс
int p = 5;
int q = p++;   // q = 5, p = 6 (сначала присвоили, потом увеличили)
Console.WriteLine($"p = 5; q = p++ → p={p}, q={q}");

int r = 5;
int s = ++r;   // r = 6, s = 6 (сначала увеличили, потом присвоили)
Console.WriteLine($"r = 5; s = ++r → r={r}, s={s}");
Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 3. Сравнения и логические операторы.
// ---------------------------------------------------------------------
Console.WriteLine("=== Блок 3. Сравнения и логика ===");

int age = 25;
bool isAdult = age >= 18;
bool inRange = age >= 18 && age <= 65;
bool isChildOrSenior = age < 18 || age > 65;

Console.WriteLine($"age = {age}");
Console.WriteLine($"age >= 18 → {isAdult}");
Console.WriteLine($"age >= 18 && age <= 65 → {inRange}");
Console.WriteLine($"age < 18 || age > 65 → {isChildOrSenior}");
Console.WriteLine($"!(age == 25) → {!(age == 25)}");
Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 4. Короткое замыкание — защита от NullReferenceException.
// ---------------------------------------------------------------------
// Если первое условие false, второе НЕ вычисляется.
// Это спасает, когда объект может быть null.

string? input = null;   // "как будто ReadLine вернул null"

// БЕЗОПАСНО: если input == null, второе условие НЕ вычисляется.
bool hasContent = input != null && input.Length > 0;
Console.WriteLine("=== Блок 4. Короткое замыкание ===");
Console.WriteLine($"input = null");
Console.WriteLine($"input != null && input.Length > 0 → {hasContent}");
Console.WriteLine("(Если бы не короткое замыкание — NullReferenceException!)");

// Если бы использовали & (без замыкания) — упало бы:
// bool bad = input != null & input.Length > 0;   // ⚠️ NullReferenceException!
Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 5. if / else if / else — классификация возраста.
// ---------------------------------------------------------------------
// Проверяй специфичные условия первыми!

int ageForClass = 35;

Console.WriteLine("=== Блок 5. if / else if / else ===");
Console.WriteLine($"Возраст: {ageForClass}");

if (ageForClass < 0)
{
    Console.WriteLine("Ошибка: отрицательный возраст");
}
else if (ageForClass < 18)
{
    Console.WriteLine("Ребёнок");
}
else if (ageForClass < 65)
{
    Console.WriteLine("Взрослый");
}
else
{
    Console.WriteLine("Пенсионер");
}
Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 6. return в if — guard clauses.
// ---------------------------------------------------------------------
// Ранний выход: проверки на входе — отдельно, логика — наверху.
// Демонстрация на "виртуальном" методе (не реальном — просто показать идею).

Console.WriteLine("=== Блок 6. Guard clauses (return в if) ===");
Console.WriteLine("Пример: проверка возраста через TryParse + return.");
Console.WriteLine();

string ageInput = "not_a_number";
if (!int.TryParse(ageInput, out int parsedAge))
{
    Console.WriteLine($"  '{ageInput}' — не число. Выход.");
    // В реальном методе здесь был бы return;
}
else if (parsedAge < 0 || parsedAge > 150)
{
    Console.WriteLine($"  {parsedAge} — недопустимый возраст. Выход.");
}
else
{
    Console.WriteLine($"  Возраст {parsedAge} — ОК.");
}

// Ещё пример: имитация "метода" (просто блок с return).
Console.WriteLine();
Console.WriteLine("Имитация метода с ранним return:");
int score = -5;

if (score < 0 || score > 100)
{
    Console.WriteLine($"  Балл {score} вне [0, 100]. Выход из 'метода'.");
}
else
{
    Console.WriteLine($"  Балл {score} — OK.");
}
Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 7. Тернарный оператор ? :.
// ---------------------------------------------------------------------
Console.WriteLine("=== Блок 7. Тернарный оператор ? : ===");

int temperature = 22;
string weather = temperature > 25 ? "жарко" : "прохладно";
Console.WriteLine($"temperature = {temperature} → {weather}");

// В интерполяции:
int balance = 500;
Console.WriteLine($"Баланс: {balance} ₽ — {(balance > 0 ? "есть деньги" : "пусто")}");

// Простой выбор: чётное / нечётное
int n = 7;
Console.WriteLine($"{n} — {(n % 2 == 0 ? "чётное" : "нечётное")}");
Console.WriteLine();

// ---------------------------------------------------------------------

// ---------------------------------------------------------------------
// Блок 9. Итог.
// ---------------------------------------------------------------------
Console.WriteLine("=== Урок 9 завершён ===");
Console.WriteLine("if/else — основа логики. && / || — с коротким замыканием. ?: — для простых выборов.");
Console.WriteLine("Нажми Enter для выхода...");
Console.ReadLine();
    }  
}