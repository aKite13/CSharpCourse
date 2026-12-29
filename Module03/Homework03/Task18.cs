using System.Text;

namespace Module03.Homework03;

public static class Task18
{
    public static void Run()
    {
        Console.OutputEncoding = Encoding.UTF8;

        Counter counter = new Counter();
        counter.Increment();
        counter.Add(5);
        counter.Add(-10);
        counter.Reset();

        Console.ReadKey(intercept: true);
    }
}

public class Counter
{
    private int _value = 0;

    public void Increment()
    {
        _value++;
        Console.WriteLine($"Счётчик: {_value}");
    }

    public void Add(int amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Сумма должна быть положительной.");
            return;
        }

        _value += amount;
        Console.WriteLine($"Добавлено {amount}. Счётчик: {_value}");
    }

    public void Reset()
    {
        _value = 0;
        Console.WriteLine("Счётчик сброшен.");
    }
}