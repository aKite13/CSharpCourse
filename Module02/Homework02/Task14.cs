using System.Text;

namespace Module02.Homework02;

public static class Task14
{
    public static void Run()
    {
        Console.OutputEncoding = Encoding.UTF8;

        // Данные журнала (два параллельных массива)
        string[] students = { "Иван Петров", "Мария Сидорова", "Петр Иванов", "Ольга Смирнова", "Сергей Кузнецов" };
        int[] scores = { 4, 5, 3, 5, 2 };

        // Меню
        Console.WriteLine("Доступные команды: All, Find, Average, Best, Worst, Sort, Exit");
        Console.Write("Команда (All, Find, Average, Best, Worst, Sort, Exit): ");
        string input = Console.ReadLine()!.Trim();

        // Парсинг команды
        if (!Enum.TryParse<JournalCommand>(input, ignoreCase: true, out JournalCommand command)
            || !Enum.IsDefined(command))
        {
            Console.WriteLine("Ошибка: неизвестная команда.");
            Console.ReadKey(intercept: true);
            return;
        }

        // Обработка команды
        switch (command)
        {
            case JournalCommand.All:
                ShowAll(students, scores);
                break;

            case JournalCommand.Find:
                Console.Write("Имя для поиска: ");
                string name = Console.ReadLine()!.Trim();
                FindStudent(students, scores, name);
                break;

            case JournalCommand.Average:
                double average = AverageScore(scores);
                Console.WriteLine($"Средний балл: {average:F2}");
                break;

            case JournalCommand.Best:
                string best = FindBest(students, scores);
                Console.WriteLine($"Лучший студент: {best}");
                break;

            case JournalCommand.Worst:
                string worst = FindWorst(students, scores);
                Console.WriteLine($"Худший студент: {worst}");
                break;

            case JournalCommand.Sort:
                SortByScore(students, scores);
                break;

            case JournalCommand.Exit:
                Console.WriteLine("До свидания!");
                break;
        }

        Console.ReadKey(intercept: true);
    }

    // Показать всех студентов
    private static void ShowAll(string[] students, int[] scores)
    {
        Console.WriteLine("№   Студент               Оценка");
        Console.WriteLine("-----------------------------------");

        for (int i = 0; i < students.Length; i++)
        {
            Console.WriteLine($"{i + 1,-3} {students[i],-20} {scores[i]}");
        }
    }

    // Найти студента по имени (частичное совпадение)
    private static void FindStudent(string[] students, int[] scores, string name)
    {
        for (int i = 0; i < students.Length; i++)
        {
            if (students[i].Contains(name, StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine($"Найден: {students[i]} — оценка {scores[i]}");
                return;
            }
        }

        Console.WriteLine($"Студент '{name}' не найден.");
    }

    // Средний балл
    private static double AverageScore(int[] scores)
    {
        int total = 0;
        foreach (int score in scores)
        {
            total += score;
        }

        return (double)total / scores.Length;
    }

    // Лучший студент (первая максимальная оценка)
    private static string FindBest(string[] students, int[] scores)
    {
        int maxScore = scores[0];
        int maxIndex = 0;

        for (int i = 1; i < scores.Length; i++)
        {
            if (scores[i] > maxScore)
            {
                maxScore = scores[i];
                maxIndex = i;
            }
        }

        return $"{students[maxIndex]} (оценка {maxScore})";
    }

    // Худший студент (первая минимальная оценка)
    private static string FindWorst(string[] students, int[] scores)
    {
        int minScore = scores[0];
        int minIndex = 0;

        for (int i = 1; i < scores.Length; i++)
        {
            if (scores[i] < minScore)
            {
                minScore = scores[i];
                minIndex = i;
            }
        }

        return $"{students[minIndex]} (оценка {minScore})";
    }

    // Сортировка по оценкам (по возрастанию) с сохранением связи имя ↔ оценка
    private static void SortByScore(string[] students, int[] scores)
    {
        // Создаём копии, чтобы не менять исходные массивы
        string[] studentsCopy = (string[])students.Clone();
        int[] scoresCopy = (int[])scores.Clone();

        // Синхронная сортировка: оценки по возрастанию, студенты переставляются вместе с ними
        Array.Sort(scoresCopy, studentsCopy);

        Console.WriteLine("№   Студент               Оценка");
        Console.WriteLine("-----------------------------------");

        for (int i = 0; i < studentsCopy.Length; i++)
        {
            Console.WriteLine($"{i + 1,-3} {studentsCopy[i],-20} {scoresCopy[i]}");
        }
    }
}

// Перечисление команд журнала
enum JournalCommand
{
    All,
    Find,
    Average,
    Best,
    Worst,
    Sort,
    Exit
}