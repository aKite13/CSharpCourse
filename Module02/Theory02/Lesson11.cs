namespace Module02.Theory02;
using System.Text;
public class Lesson11
{
    public static void Run()
    {
// =====================================================================
// УРОК 11. Циклы: for, while, do-while, foreach, break, continue.
//
// Демонстрация:
//   * for — счётчик (прямой, обратный, шаг 2)
//   * while — условие до тела
//   * do-while — тело хотя бы раз
//   * foreach — по строке (char)
//   * break / continue
//   * вложенные циклы (таблица умножения)
//   * типичные ошибки (в комментариях)
//
// Запуск: Shift+F10 (Run). НЕ интерактивная (без ReadLine).
// =====================================================================



Console.OutputEncoding = Encoding.UTF8;

// ---------------------------------------------------------------------
// Блок 1. for — прямой счёт.
// ---------------------------------------------------------------------
Console.WriteLine("=== Блок 1. for (прямой счёт) ===");

for (int i = 1; i <= 5; i++)
{
    Console.Write($"{i} ");
}
Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 2. for — обратный счёт и шаг 2.
// ---------------------------------------------------------------------
Console.WriteLine("=== Блок 2. for (обратный и шаг 2) ===");

Console.Write("Обратный (5..1): ");
for (int i = 5; i >= 1; i--)
{
    Console.Write($"{i} ");
}
Console.WriteLine();

Console.Write("Шаг 2 (0..10): ");
for (int i = 0; i <= 10; i += 2)
{
    Console.Write($"{i} ");
}
Console.WriteLine();
Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 3. while — условие до тела.
// ---------------------------------------------------------------------
Console.WriteLine("=== Блок 3. while ===");

int counter = 0;
while (counter < 3)
{
    Console.WriteLine($"counter = {counter}");
    counter++;
}

// Если условие сразу false — тело НЕ выполнится:
int never = 100;
while (never < 0)
{
    Console.WriteLine("Никогда не выполнится");
}
Console.WriteLine("(while с false — тело не выполнилось)");
Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 4. do-while — тело хотя бы раз.
// ---------------------------------------------------------------------
Console.WriteLine("=== Блок 4. do-while ===");

int doCounter = 100;
do
{
    Console.WriteLine($"Выполнилось один раз: doCounter = {doCounter}");
    doCounter++;
}
while (doCounter < 0);   // false, но тело УЖЕ выполнилось

// Имитация "меню" — показываем 3 "выбора"
string[] notAllowed = null!;   // массивов ещё не проходили — просто заглушка (не используется)

int choice = 0;
do
{
    Console.WriteLine($"Меню (итерация {choice + 1}): выбор {choice}");
    choice++;
}
while (choice < 3);
Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 5. foreach по строке (char).
// ---------------------------------------------------------------------
Console.WriteLine("=== Блок 5. foreach по строке ===");

string text = "Привет";
foreach (char c in text)
{
    Console.Write($"[{c}] ");
}
Console.WriteLine();

// Эквивалент через for (для сравнения):
for (int i = 0; i < text.Length; i++)
{
    Console.Write($"[{text[i]}] ");
}
Console.WriteLine();
Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 6. break — выход из цикла.
// ---------------------------------------------------------------------
Console.WriteLine("=== Блок 6. break ===");

for (int i = 0; i < 10; i++)
{
    if (i == 5)
    {
        Console.WriteLine($"break на i={i}");
        break;
    }
    Console.Write($"{i} ");
}
Console.WriteLine();
Console.WriteLine();

for (int i = 1; i <= 3; i++)
{
    for (int j = 1; j <= 5; j++)
    {
        if (j == 3)
        {
            break;
        }

        Console.WriteLine($"i = {i}, j = {j}");
    }
}

// ---------------------------------------------------------------------
// Блок 7. continue — пропуск итерации.
// ---------------------------------------------------------------------
Console.WriteLine("=== Блок 7. continue ===");

Console.Write("Только нечётные (0..9): ");
for (int i = 0; i < 10; i++)
{
    if (i % 2 == 0)
    {
        continue;   // пропускаем чётные
    }
    Console.Write($"{i} ");
}
Console.WriteLine();
Console.WriteLine();

for (int i = 1; i <= 3; i++)
{
    for (int j = 1; j <= 3; j++)
    {
        if (j == 2)
        {
            continue;
        }

        Console.WriteLine($"i = {i}, j = {j}");
    }
}

// ---------------------------------------------------------------------
// Блок 8. Вложенные циклы — таблица умножения.
// ---------------------------------------------------------------------
Console.WriteLine("=== Блок 8. Вложенные циклы: таблица умножения ===");

for (int i = 1; i <= 3; i++)
{
    for (int j = 1; j <= 3; j++)
    {
        Console.Write($"{i}*{j}={i * j}  ");
    }
    Console.WriteLine();
}
Console.WriteLine();

for (int i = 1; i <= 5; i++)
{
    for (int j = 1; j <= 5; j++)
    {
        Console.Write($"{i * j,4}");
    }

    Console.WriteLine();
}

// ---------------------------------------------------------------------
// Блок 9. Практическое: подсчёт гласных в строке.
// ---------------------------------------------------------------------
Console.WriteLine("=== Блок 9. Подсчёт гласных ===");

string phrase = "Привет, мир!";
int vowels = 0;

foreach (char c in phrase)
{
    char lower = char.ToLower(c);
    if (lower == 'а' || lower == 'е' || lower == 'и' || lower == 'о' || lower == 'у' ||
        lower == 'a' || lower == 'e' || lower == 'i' || lower == 'o' || lower == 'u')
    {
        vowels++;
    }
}

Console.WriteLine($"\"{phrase}\" — гласных: {vowels}");
Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 10. while (true) + break — "бесконечный" цикл.
// ---------------------------------------------------------------------
Console.WriteLine("=== Блок 10. while (true) + break ===");

int iteration = 0;
while (true)
{
    iteration++;
    Console.WriteLine($"Итерация {iteration}");
    
    if (iteration >= 3)
    {
        Console.WriteLine("break — выходим");
        break;
    }
}
Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 11. Типичные ошибки (в комментариях).
// ---------------------------------------------------------------------
Console.WriteLine("=== Блок 11. Типичные ошибки ===");

// 11.1. Вечный цикл — забыл i++:
// int i = 0;
// while (i < 10) { Console.WriteLine(i); }  // i всегда 0 → бесконечность

// 11.2. <= vs < :
Console.Write("for (i=0; i<5; i++) — 5 раз: ");
for (int i = 0; i < 5; i++) Console.Write($"{i} ");
Console.WriteLine();

Console.Write("for (i=0; i<=5; i++) — 6 раз: ");
for (int i = 0; i <= 5; i++) Console.Write($"{i} ");
Console.WriteLine();

// 11.3. Неправильное направление:
// for (int i = 10; i < 5; i++) — никогда не выполнится
Console.WriteLine("(for с 10; i < 5 — тело не выполнится)");

// 11.4. break во вложенном — выходит только из внутреннего:
Console.WriteLine("Вложенные с break только во внутреннем:");
for (int i = 0; i < 3; i++)
{
    for (int j = 0; j < 3; j++)
    {
        if (j == 1) break;
        Console.Write($"({i},{j}) ");
    }
}
Console.WriteLine(" ← вышли только из внутреннего, i продолжает");

// 11.5. "Флаг" для выхода из обоих:
Console.WriteLine("Вложенные с флагом:");
bool stop = false;
for (int i = 0; i < 3 && !stop; i++)
{
    for (int j = 0; j < 3; j++)
    {
        if (i == 1 && j == 1)
        {
            stop = true;
            break;
        }
        Console.Write($"({i},{j}) ");
    }
}
Console.WriteLine(" ← вышли из обоих через флаг");

Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 12. Итог.
// ---------------------------------------------------------------------
Console.WriteLine("=== Урок 11 завершён ===");
Console.WriteLine("for — счётчик. while — условие. do-while — меню. foreach — коллекция.");
Console.WriteLine("break — выход. continue — пропуск. Вечный цикл — забыл обновление.");
Console.WriteLine("Нажми Enter для выхода...");
Console.ReadLine();
    }
}