namespace Module01.Theory;

public class Les01
{
    public static void Run()
    {
// =====================================================================
// УРОК 5. Ввод и вывод: Console.WriteLine, Console.ReadLine, Write.
//
// Программа демонстрирует:
//   1. WriteLine vs Write
//   2. ReadLine (с "!" — null-forgiving, подробно в Уроке 12)
//   3. ReadKey
//   4. stdout vs stderr
//   5. Цвета, Title, Clear, Beep
//
// Запуск: Shift+F9 (Debug) или Shift+F10 (Run).
// ⚠️ Программа ИНТЕРАКТИВНАЯ — она будет ЖДАТЬ твой ввод.
// =====================================================================

// ---------------------------------------------------------------------
// Блок 1. WriteLine vs Write.
// ---------------------------------------------------------------------
// WriteLine — с переводом строки, Write — без.
// Смотри: "Hello" и " world" склеятся в одну строку, "!" — с WriteLine,
// поэтому после "!" будет перевод строки.

Console.WriteLine("=== Блок 1. WriteLine vs Write ===");
Console.Write("Hello");
Console.Write(" world");
Console.WriteLine("!");
Console.WriteLine("А это — уже новая строка.");
Console.WriteLine();   // пустая строка (перевод без текста)

// ---------------------------------------------------------------------
// Блок 2. ReadLine — читаем строку.
// ---------------------------------------------------------------------
// Console.Write (не WriteLine!) — чтобы приглашение и ввод были
// на ОДНОЙ строке. Пользователь вводит имя — курсор остаётся после ": ".
//
// ReadLine() возвращает string? (может быть null) — поэтому "!".
// В учёбе "!" достаточно; в реальном коде — обработка null (Урок 12).

Console.WriteLine("=== Блок 2. ReadLine ===");
Console.Write("Как тебя зовут? ");
string name = Console.ReadLine()!;

// Если пользователь ничего не ввёл и нажал Enter — ReadLine вернёт "".
// Разница между null и "" — в Уроке 12. Пока просто выводим.
Console.WriteLine("Привет, " + name + "!");
Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 3. ReadLine + интерполяция строк.
// ---------------------------------------------------------------------
// Символ новой строки \n
// Символ табуляции \t
//    \\	Вывести обратную косую черту
//    \"	Вывести двойную кавычку
//    \r	Возврат курсора в начало строки
// Интерполяция $"..." — это подстановка переменных в строку.
// Подробно — Урок 7, но мы уже видели её в уроках 1–4, так что пользуйся.
//
// Спросим город и выведем красиво.
Console.WriteLine("First line\nSecond line\nThird line");
Console.WriteLine("Name:\tAlexander");
Console.WriteLine("City:\tKharkiv");
Console.WriteLine("Country:\tUkraine");
Console.WriteLine("=== Блок 3. Приветствие с городом ===");
Console.Write("Из какого ты города? ");
string city = Console.ReadLine()!;
Console.WriteLine($"Классно! {name} из {city} — звучит гордо!");
Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 4. ReadKey — одно нажатие клавиши.
// ---------------------------------------------------------------------
// ReadKey() ждёт ОДНОГО нажатия (без Enter).
// По умолчанию — символ выводится на экран (эхо).
// ReadKey(intercept: true) — БЕЗ эха.

Console.WriteLine("=== Блок 4. ReadKey ===");
Console.Write("Нажми любую клавишу: ");
ConsoleKeyInfo key = Console.ReadKey();
Console.WriteLine();   // переводим строку после нажатия
Console.WriteLine($"Ты нажал: '{key.KeyChar}' (код: {key.Key})");
Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 5. stdout vs stderr.
// ---------------------------------------------------------------------
// Обычное сообщение — в stdout (Console.WriteLine).
// Ошибка — в stderr (Console.Error.WriteLine).
// В интерактивной консоли — визуально не отличаются. Но при
// перенаправлении в файл — разные потоки:
//     myapp.exe > out.txt     — только stdout в файл
//     myapp.exe 2> err.txt    — только stderr в файл
//     myapp.exe > out.txt 2>&1 — оба в файл

Console.WriteLine("=== Блок 5. stdout vs stderr ===");
Console.WriteLine("Это обычное сообщение (stdout).");
Console.Error.WriteLine("Это сообщение об ошибке (stderr).");
Console.WriteLine("(В интерактивной консоли оба видны; при перенаправлении — по-разному.)");
Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 6. Цвета — и ОБЯЗАТЕЛЬНЫЙ ResetColor.
// ---------------------------------------------------------------------
// ForegroundColor — цвет текста. BackgroundColor — фон.
// ⚠️ ВСЕГДА вызывай ResetColor() после — иначе ВЕСЬ дальнейший
// вывод будет того же цвета.

Console.WriteLine("=== Блок 6. Цвета ===");
Console.ForegroundColor = ConsoleColor.Red;
Console.WriteLine("Красный текст — как ошибка");
Console.ResetColor();

Console.ForegroundColor = ConsoleColor.Green;
Console.WriteLine("Зелёный текст — как успех");
Console.ResetColor();

Console.ForegroundColor = ConsoleColor.Yellow;
Console.BackgroundColor = ConsoleColor.DarkBlue;
Console.WriteLine("Жёлтый на тёмно-синем");
Console.ResetColor();

Console.WriteLine("Обычный цвет — ResetColor сработал.");
Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 7. Title, Beep, CursorVisible.
// ---------------------------------------------------------------------
// Title — заголовок окна (Windows). Не работает на Linux/macOS.
// Beep — звук (может не работать на некоторых системах).
// CursorVisible = false — скрыть курсор (для игр/CLI).

Console.Title = "Урок 5 — Ввод и вывод";
Console.WriteLine("=== Блок 7. Title, Beep, CursorVisible ===");
Console.WriteLine("(Заголовок окна изменён — посмотри наверх, если Windows.)");

Console.Beep(440, 200);   // 440 Гц, 200 мс
Console.WriteLine("(Должен был прозвучать короткий сигнал — не у всех работает.)");
Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 8. Пауза в конце — классика консольных приложений.
// ---------------------------------------------------------------------
// ReadKey — чтобы окно не закрылось, пока пользователь не нажмёт клавишу.
// Это ОБЫЧНАЯ практика для консольных программ, которые запускают
// двойным кликом (окно иначе закроется сразу после завершения).

Console.WriteLine("=== Урок 5 завершён ===");
Console.Write("Нажми любую клавишу для выхода...");
Console.ReadKey(intercept: true);   // intercept: true = без эха
Console.WriteLine();
    } 
}