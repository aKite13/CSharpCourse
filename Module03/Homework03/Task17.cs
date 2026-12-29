using System.Text;

namespace Module03.Homework03;

public static class Task17
{
    public static void Run()
    {
        Console.OutputEncoding = Encoding.UTF8;

        BankAccount account = new BankAccount();
        account.Owner = "Иван";
        account.Balance = 1000m;

        Console.WriteLine($"Счёт: {account.Owner}, баланс: {account.Balance:C}");
        Console.WriteLine();

        account.Deposit(500m);
        Console.WriteLine();

        account.TryWithdraw(300m);
        Console.WriteLine();

        account.TryWithdraw(5000m);
        Console.WriteLine();

        account.Deposit(-10m);
        Console.WriteLine();

        Console.WriteLine($"До BadWithdraw: Balance = {account.Balance}");
        account.BadWithdraw(account.Balance);
        Console.WriteLine($"После BadWithdraw: Balance = {account.Balance}  ← НЕ изменилось!");

        Console.ReadKey(intercept: true);
    }
}

public class BankAccount
{
    public string Owner = "";
    public decimal Balance = 0;

    public void Deposit(decimal amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Сумма должна быть положительной.");
            return;
        }

        decimal newBalance = Balance + amount;
        Balance = newBalance;

        Console.WriteLine($"Пополнение: +{amount:C}. Новый баланс: {Balance:C}");
    }

    public void TryWithdraw(decimal amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Сумма должна быть положительной.");
            return;
        }

        if (amount > Balance)
        {
            Console.WriteLine("Недостаточно средств.");
            return;
        }

        decimal remaining = Balance - amount;
        Balance = remaining;

        Console.WriteLine($"Снятие: -{amount:C}. Остаток: {Balance:C}");
    }

    public void BadWithdraw(decimal balance)
    {
        balance -= 100;

        Console.WriteLine($"BadWithdraw: параметр Balance = {balance} (поле НЕ изменилось)");
    }
}