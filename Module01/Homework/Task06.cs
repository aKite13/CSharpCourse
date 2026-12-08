namespace Module01.Homework;

public class Task06
{
    public static void Run()


    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        string productName = "Ноутбук";
        decimal price = 79999.99m;
        int quantityInStock = 15;
        double rating = 4.7;
        bool isAvailable = true;
        char currencySymbol = '₽';


        Console.Write("Как тебя зовут? ");
        string name = Console.ReadLine()!;
        Console.WriteLine($"Привет, {name}! Вот карточка товара:");
        Console.WriteLine($"Название: {productName} ");
        Console.WriteLine($"Цена: {price}{currencySymbol} ");
        Console.WriteLine($"На складе:  {quantityInStock} шт. ");
        Console.WriteLine($"Рейтинг: {rating} ");
        Console.WriteLine($"В наличии: {isAvailable} ");
        Console.WriteLine($"Валюта:  {currencySymbol} ");
        Console.WriteLine("Нажми любую клавишу для выхода...");
        Console.ReadKey(intercept: true);
    }
}