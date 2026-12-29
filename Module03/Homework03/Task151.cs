namespace Module03.Homework03;

using System;

public class Task151
{
    // Вложенный класс Student. 
    // В реальных проектах его обычно выносят в отдельный файл Student.cs
    public class Student(string firstName, string lastName, string middleName, int age, string group)
    {
        // 1. Используем Свойства (Properties) вместо публичных полей.
        // Имена свойств пишутся с большой буквы (PascalCase).
        public Guid Id { get; set; } = Guid.NewGuid(); // Автоматически генерируем уникальный ID
        public string FirstName { get; set; } = firstName;
        public string LastName { get; set; } = lastName;
        public string MiddleName { get; set; } = middleName;
        public int Age { get; set; } = age;
        public string Group { get; set; } = group;

        // 2. Добавляем Конструктор. 
        // Он гарантирует, что при создании студента мы сразу передадим обязательные данные.

        public void Print()
        {
            Console.WriteLine("=== Информация о студенте ===");
            Console.WriteLine($"ID: {Id}");
            // Используем наш метод GetFullName для красивого вывода
            Console.WriteLine($"ФИО: {GetFullName()}");
            Console.WriteLine($"Возраст: {Age}");
            Console.WriteLine($"Группа: {Group}");
            Console.WriteLine("=============================\n");
        }

        public string GetFullName()
        {
            // Используем интерполяцию строк ($) для удобного форматирования
            return $"{LastName} {FirstName} {MiddleName}".Trim();
            // .Trim() уберет лишние пробелы, если, например, отчества нет (null или пустая строка)
        }
    }

    public static void Run()
    {
        Console.WriteLine("--- Запуск Task 151 ---\n");

        // 3. Создаем студента через конструктор, сразу передавая данные
        Student student1 = new Student(
            firstName: "Иван",
            lastName: "Иванов",
            middleName: "Иванович",
            age: 20,
            group: "ИВТ-101"
        );

        // Создаем второго студента для демонстрации уникальности ID
        Student student2 = new Student("Анна", "Петрова", "Сергеевна", 19, "ПИ-202");

        // 4. Вызываем методы объекта
        student1.Print();
        student2.Print();

        // Демонстрация работы метода GetFullName отдельно
        Console.WriteLine($"Краткое имя первого студента: {student1.GetFullName()}");
    }
}