namespace Module02.Homework02;

public class MiniCalculator
{
    public static void Run()
    {
        Console.WriteLine("===== MINI CALCULATOR =====");

        // Получаем первое число.
        Console.Write("Enter first number: ");
        string? firstInput = Console.ReadLine();

        // Получаем второе число.
        Console.Write("Enter second number: ");
        string? secondInput = Console.ReadLine();

        // Получаем математический оператор.
        Console.Write("Enter operator (+, -, *, /): ");
        string? operationInput = Console.ReadLine();

        // Преобразуем первое число.
        bool firstSuccess = double.TryParse(
            firstInput,
            out double firstNumber
        );

        // Преобразуем второе число.
        bool secondSuccess = double.TryParse(
            secondInput,
            out double secondNumber
        );

        // Проверяем корректность ввода.
        if (!firstSuccess || !secondSuccess)
        {
            Console.WriteLine("Invalid number input.");
            return;
        }

        // Проверяем введённый оператор.
        if (operationInput == "+")
        {
            Console.WriteLine($"Result: {firstNumber + secondNumber}");
        }
        else if (operationInput == "-")
        {
            Console.WriteLine($"Result: {firstNumber - secondNumber}");
        }
        else if (operationInput == "*")
        {
            Console.WriteLine($"Result: {firstNumber * secondNumber}");
        }
        else if (operationInput == "/")
        {
            if (secondNumber == 0)
            {
                Console.WriteLine("Division by zero is not allowed.");
                return;
            }

            Console.WriteLine($"Result: {firstNumber / secondNumber}");
        }
        else
        {
            Console.WriteLine("Unknown operator.");
        }
    }
}