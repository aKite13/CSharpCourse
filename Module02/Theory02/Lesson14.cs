
namespace Module02.Theory02;
using System.Text;
public class Lesson14
{
    public static void Run()
    {
// =====================================================================
// УРОК 14. Массивы — на реальных сценариях (списки имён, городов, фильмов).
//
// Фокус НЕ на математике — на строках и реальных данных.
//
// Демонстрация:
//   * объявление, индексы, Length
//   * for и foreach
//   * Array.Sort, Reverse, IndexOf, Find, FindAll, Clear, ConvertAll
//   * string.Join для вывода
//   * массивы строк (список городов, фильмов)
//   * многомерный массив (таблица)
//   * типичные ошибки (в комментариях)
//
// Запуск: Shift+F10 (Run). Не интерактивная (без ReadLine).
// =====================================================================
// ---------------------------------------------------------------------
// Блок 1. Объявление и индексы.
// ---------------------------------------------------------------------
Console.WriteLine("=== Блок 1. Объявление и индексы ===");

string[] cities = { "Москва", "Киев", "Одесса", "Львов" };
Console.WriteLine($"Количество городов: {cities.Length}");
Console.WriteLine($"Первый: {cities[0]}");
Console.WriteLine($"Последний: {cities[cities.Length - 1]}");
Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 2. for — с индексом (нумерованный список).
// ---------------------------------------------------------------------
Console.WriteLine("=== Блок 2. for — нумерованный список ===");

for (int i = 0; i < cities.Length; i++)
{
    Console.WriteLine($"{i + 1}. {cities[i]}");
}
Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 3. foreach — без индекса (только чтение).
// ---------------------------------------------------------------------
Console.WriteLine("=== Блок 3. foreach — простой перебор ===");

foreach (string city in cities)
{
    Console.Write($"[{city}] ");
}
Console.WriteLine();
Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 4. string.Join — склеить в строку.
// ---------------------------------------------------------------------
Console.WriteLine("=== Блок 4. string.Join ===");
Console.WriteLine(string.Join(", ", cities));
Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 5. Поиск — IndexOf и Contains (через Exists).
// ---------------------------------------------------------------------
Console.WriteLine("=== Блок 5. Поиск ===");

string searchCity = "Киев";
int index = Array.IndexOf(cities, searchCity);
if (index >= 0)
{
    Console.WriteLine($"'{searchCity}' найден на позиции {index + 1}");
}
else
{
    Console.WriteLine($"'{searchCity}' не найден");
}

string searchCity2 = "Париж";
int index2 = Array.IndexOf(cities, searchCity2);
Console.WriteLine($"'{searchCity2}' найден? {(index2 >= 0 ? "да" : "нет")}");
Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 6. Array.Sort и Reverse — сортировка.
// ---------------------------------------------------------------------
Console.WriteLine("=== Блок 6. Sort и Reverse ===");

string[] citiesCopy = (string[])cities.Clone();   // копия, чтобы не портить оригинал
Console.WriteLine($"До сортировки:    {string.Join(", ", citiesCopy)}");

Array.Sort(citiesCopy);
Console.WriteLine($"После Sort:       {string.Join(", ", citiesCopy)}");

Array.Reverse(citiesCopy);
Console.WriteLine($"После Reverse:    {string.Join(", ", citiesCopy)}");
Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 7. FindAll — фильтр (города на "М" и "К").
// ---------------------------------------------------------------------
Console.WriteLine("=== Блок 7. FindAll — фильтр ===");

string[] onM = Array.FindAll(cities, c => c.StartsWith("М"));
Console.WriteLine($"На 'М': {string.Join(", ", onM)}");

string[] onK = Array.FindAll(cities, c => c.StartsWith("К"));
Console.WriteLine($"На 'К': {string.Join(", ", onK)}");

string[] shortNames = Array.FindAll(cities, c => c.Length <= 4);
Console.WriteLine($"Короткие (<=4): {string.Join(", ", shortNames)}");
Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 8. ConvertAll — преобразовать все (ToUpper).
// ---------------------------------------------------------------------
Console.WriteLine("=== Блок 8. ConvertAll ===");

string[] upperCities = Array.ConvertAll(cities, c => c.ToUpper());
Console.WriteLine($"UPPER: {string.Join(", ", upperCities)}");
Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 9. Сравнение массивов — SequenceEqual.
// ---------------------------------------------------------------------
Console.WriteLine("=== Блок 9. SequenceEqual ===");

string[] a = { "A", "B", "C" };
string[] b = { "A", "B", "C" };
string[] c = { "A", "B", "D" };

Console.WriteLine($"a == b (ссылки):       {a == b}  ← false (разные объекты)");
Console.WriteLine($"a.SequenceEqual(b):    {a.SequenceEqual(b)}  ← true (содержимое)");
Console.WriteLine($"a.SequenceEqual(c):    {a.SequenceEqual(c)}  ← false");
Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 10. Реальный сценарий — список фильмов.
// ---------------------------------------------------------------------
Console.WriteLine("=== Блок 10. Список фильмов ===");

string[] movieTitles = { "Матрица", "Начало", "Интерстеллар", "Тёмный рыцарь", "Престиж" };
string[] movieDirectors = { "Вачовски", "Нолан", "Нолан", "Нолан", "Нолан" };
int[] movieYears = { 1999, 2010, 2014, 2008, 2006 };

// Вывод таблицей (выравнивание через PadRight).
Console.WriteLine($"{"Название",-20} {"Режиссёр",-15} {"Год",6}");
Console.WriteLine(new string('-', 45));
for (int i = 0; i < movieTitles.Length; i++)
{
    Console.WriteLine($"{movieTitles[i],-20} {movieDirectors[i],-15} {movieYears[i],6}");
}

// Фильтр: фильмы Нолана.
string[] nolanMovies = Array.FindAll(movieDirectors, d => d == "Нолан");
// ⚠️ FindAll по directors вернёт только директоров — не то, что нужно.
// Для поиска СООТВЕТСТВУЮЩИХ названий — используем цикл.
Console.WriteLine();
Console.Write("Фильмы Нолана: ");
for (int i = 0; i < movieTitles.Length; i++)
{
    if (movieDirectors[i] == "Нолан")
    {
        Console.Write($"{movieTitles[i]} ({movieYears[i]})  ");
    }
}
Console.WriteLine();
Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 11. Двумерный массив — «рассадка» (строки × столбцы).
// ---------------------------------------------------------------------
Console.WriteLine("=== Блок 11. Двумерный массив — рассадка ===");

string[,] seating =
{
    { "Иван",   "Мария",  "Петр" },
    { "Ольга",  "Сергей", "Анна" }
};

int rows = seating.GetLength(0);    // 2
int cols = seating.GetLength(1);    // 3

Console.WriteLine($"Строк: {rows}, Столбцов: {cols}");
for (int r = 0; r < rows; r++)
{
    for (int col = 0; col < cols; col++)
    {
        Console.Write($"{seating[r, col],-10}");
    }
    Console.WriteLine();
}
Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 12. Типичные ошибки (в комментариях).
// ---------------------------------------------------------------------
Console.WriteLine("=== Блок 12. Типичные ошибки ===");

// 12.1. IndexOutOfRangeException:
// string[] small = { "A", "B" };
// Console.WriteLine(small[5]);   // 💥 IndexOutOfRange

// 12.2. Забыл инициализировать string-массив:
string[] emptyNames = new string[3];
Console.WriteLine($"new string[3] → первый элемент: {(emptyNames[0] ?? "null")}  (null, не пустая строка)");

// 12.3. <= вместо < в for:
// for (int i = 0; i <= cities.Length; i++)   // ⚠️ последняя итерация — IndexOutOfRange

// 12.4. == для массивов — ссылки:
string[] x = { "A" };
string[] y = { "A" };
Console.WriteLine($"x == y → {x == y}  (false — разные объекты, используй SequenceEqual)");

// 12.5. foreach не даёт изменить:
// foreach (string c in cities) { c = c.ToUpper(); }   // ⚠️ ошибка компиляции
// Правильно:
for (int i = 0; i < citiesCopy.Length; i++)
{
    citiesCopy[i] = citiesCopy[i].ToUpper();
}
Console.WriteLine($"Изменённый через for: {string.Join(", ", citiesCopy)}");

// 12.6. Массив фиксированного размера — нельзя добавить элемент:
// cities[4] = "Париж";   // 💥 IndexOutOfRange (Length = 4)

Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 13. Итог.
// ---------------------------------------------------------------------
Console.WriteLine("=== Урок 14 завершён ===");
Console.WriteLine("Массив — фиксированный набор значений. Индексы с 0, Length — длина.");
Console.WriteLine("foreach — для чтения. for — для индекса и изменения. Array.* — готовые методы.");
Console.WriteLine("string.Join — для вывода списка. SequenceEqual — для сравнения содержимого.");
Console.WriteLine("Нажми Enter для выхода...");
Console.ReadLine();
    }
}