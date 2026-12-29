using System.Text;

namespace Module03.Homework03;

public static class TaskManagementSystem
{
    public static void Run()
    {
        Console.OutputEncoding = Encoding.UTF8;

        TaskItem t1 = new TaskItem("Купить молоко", "High");
        TaskItem t2 = new TaskItem("Позвонить маме");
        TaskItem t3 = new TaskItem("Закончить блок 1", "High");

        TaskManager manager = new TaskManager();
        manager.AddTask(t1);
        manager.AddTask(t2);
        manager.AddTask(t3);

        Console.WriteLine($"Задач: {manager.GetCount()}");
        manager.PrintAll();

        manager.MarkDoneByTitle("молоко");
        Console.WriteLine();
        Console.WriteLine("После отметки 'молоко':");
        manager.PrintAll();

        Console.WriteLine();
        Console.WriteLine($"Всего создано задач: {TaskItem.TotalCreated}");

        Console.ReadKey(intercept: true);
    }
}

public class TaskItem
{
    private static int _totalCreated;
    public static int TotalCreated => _totalCreated;

    private string _title = "Без названия";    // безопасный дефолт
    private string _priority = "Medium";

    public string Title
    {
        get => _title;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return;   // guard — оставить "Без названия"
            }
            _title = value.Trim();
        }
    }

    public string Priority
    {
        get => _priority;
        set
        {
            string normalized = value.Trim();
            _priority = normalized switch
            {
                "Low" or "Medium" or "High" => normalized,
                _ => "Medium"
            };
        }
    }

    public bool IsDone { get; private set; }

    public TaskItem(string title, string priority = "Medium")
    {
        Title = title;          // ← через свойство — валидация работает!
        Priority = priority;     // ← через свойство — валидация работает!
        _totalCreated++;
    }

    public void MarkDone() => IsDone = true;
    public void Reopen() => IsDone = false;

    public string GetInfo()
    {
        string status = IsDone ? "✓" : " ";
        return $"[{status}] {Title} ({Priority})";
    }
}

public class TaskManager
{
    private TaskItem[] _tasks = new TaskItem[10];
    private int _count;

    public void AddTask(TaskItem task)
    {
        if (_count >= _tasks.Length)
        {
            Console.WriteLine("Список полон.");
            return;
        }
        _tasks[_count] = task;
        _count++;
    }

    public void PrintAll()
    {
        for (int i = 0; i < _count; i++)
        {
            Console.WriteLine($"{i + 1}. {_tasks[i].GetInfo()}");
        }
    }

    public void MarkDoneByTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            Console.WriteLine("Задача не найдена.");
            return;
        }

        for (int i = 0; i < _count; i++)
        {
            if (_tasks[i].Title.Contains(title, StringComparison.OrdinalIgnoreCase))
            {
                _tasks[i].MarkDone();
                return;
            }
        }

        Console.WriteLine("Задача не найдена.");
    }

    public int GetCount() => _count;
}