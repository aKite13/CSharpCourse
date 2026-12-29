using System.Text;

namespace Module03.Theory03;

public class Lesson18
{
    public static void Run()
    {
    Console.OutputEncoding = Encoding.UTF8;
        
// =====================================================================
// УРОК 18. Модификаторы доступа: public и private.
//
// Демонстрация:
//   * private поля — недоступны снаружи
//   * public методы — контролируемый доступ
//   * Get/Set методы — доступ к private данным
//   * валидация в методах — защита целостности
//   * private вспомогательные методы
//   * ошибка компиляции при попытке доступа к private (в комментарии)
//
// Запуск: Shift+F10 (Run). НЕ интерактивная.
// ---------------------------------------------------------------------
// Блок 1. Класс с private полями и public методами.
// ---------------------------------------------------------------------
        Console.WriteLine("=== Блок 1. Инкапсулированный Player ===");

        Player p = new Player();
        p.SetName("Арагорн"); // через метод
        p.Heal(20); // защита от > 100

        Console.WriteLine($"Имя: {p.GetName()}");
        Console.WriteLine($"Здоровье: {p.GetHealth()}");
        Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 2. Валидация в методах — защита от «плохих» данных.
// ---------------------------------------------------------------------
        Console.WriteLine("=== Блок 2. Валидация ===");

        Console.WriteLine($"До атак: Health = {p.GetHealth()}");
        p.TakeDamage(30);
        Console.WriteLine($"После 30 урона: Health = {p.GetHealth()}");
        p.TakeDamage(500); // урон больше здоровья — обнулится
        Console.WriteLine($"После 500 урона: Health = {p.GetHealth()}  (не отрицательное!)");

// Попытка «отрицательного» урона — guard игнорирует
        p.TakeDamage(-50);
        Console.WriteLine($"После попытки отрицательного урона: Health = {p.GetHealth()}  (не изменилось)");
        Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 3. SetName с валидацией.
// ---------------------------------------------------------------------
        Console.WriteLine("=== Блок 3. SetName с валидацией ===");

        Player p2 = new Player();
        p2.SetName("Мария");
        Console.WriteLine($"Имя после SetName(\"Мария\"): {p2.GetName()}");

        p2.SetName(""); // пустое имя — guard
        Console.WriteLine($"После SetName(\"\"): {p2.GetName()}  (не изменилось)");

        p2.SetName("   "); // пробелы — guard
        Console.WriteLine($"После SetName(\"   \"): {p2.GetName()}  (не изменилось)");
        Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 4. Ошибка компиляции при попытке доступа к private.
// ---------------------------------------------------------------------
        Console.WriteLine("=== Блок 4. Защита на этапе компиляции ===");
        Console.WriteLine("p._health = -9999;       → ошибка CS0122 (inaccessible)");
        Console.WriteLine("p._name = \"\";           → ошибка CS0122");
        Console.WriteLine("p.IsValidName(\"x\");     → ошибка CS0122");
        Console.WriteLine("(эти строки не скомпилируются — private защищён)");
        Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 5. BankAccount с инкапсуляцией.
// ---------------------------------------------------------------------
        Console.WriteLine("=== Блок 5. BankAccount ===");

        BankAccount acc = new BankAccount();
        acc.SetOwner("Иван");
        acc.Deposit(1000m);
        acc.TryWithdraw(300m);
        acc.TryWithdraw(5000m); // недостаточно средств

        Console.WriteLine($"Владелец: {acc.GetOwner()}");
        Console.WriteLine($"Баланс: {acc.GetBalance():C}");
        Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 6. Private вспомогательные методы.
// ---------------------------------------------------------------------
        Console.WriteLine("=== Блок 6. Private вспомогательные методы ===");

        Order order = new Order();
        decimal total = order.CalculateTotal();
        Console.WriteLine($"Итог заказа: {total:C}");
        Console.WriteLine("(Subtotal/Tax/Discount — private, снаружи не видны)");
        Console.WriteLine();

// ---------------------------------------------------------------------
// Блок 7. Итог.
// ---------------------------------------------------------------------
        Console.WriteLine("=== Урок 18 завершён ===");
        Console.WriteLine("private поля + public методы = инкапсуляция.");
        Console.WriteLine("private поля — _camelCase. public — PascalCase.");
        Console.WriteLine("Валидация в методах — защита от «плохих» данных.");
        Console.WriteLine("Нажми Enter для выхода...");
        Console.ReadLine();
    }
// =====================================================================
// Класс Player — инкапсулированный.
// Поля private, доступ через методы Get/Set.
// =====================================================================

public class Player
{
    // --- PRIVATE поля — снаружи не видны ---
    private string _name = "Безымянный";
    private int _health = 100;

    // --- PUBLIC методы — контролируемый доступ ---

    public string GetName()
    {
        return _name;
    }

    public void SetName(string name)
    {
        // Валидация: пустое имя не принимаем
        if (string.IsNullOrWhiteSpace(name))
        {
            return;   // guard — имя не меняется
        }
        _name = name;
    }

    public int GetHealth()
    {
        return _health;
    }

    public void TakeDamage(int damage)
    {
        // Guard: отрицательный урон — игнорируем
        if (damage < 0)
        {
            return;
        }

        _health -= damage;

        // Защита от отрицательного здоровья
        if (_health < 0)
        {
            _health = 0;
        }
    }

    public void Heal(int amount)
    {
        if (amount < 0)
        {
            return;
        }

        _health += amount;

        // Защита от > 100
        if (_health > 100)
        {
            _health = 100;
        }
    }

    // --- PRIVATE вспомогательный метод — снаружи не виден ---
    private bool IsValidName(string name)
    {
        return !string.IsNullOrWhiteSpace(name);
    }
}

// =====================================================================
// Класс BankAccount — с инкапсуляцией.
// =====================================================================

public class BankAccount
{
    private string _owner = "";
    private decimal _balance = 0m;

    public string GetOwner()
    {
        return _owner;
    }

    public void SetOwner(string owner)
    {
        if (string.IsNullOrWhiteSpace(owner))
        {
            return;
        }
        _owner = owner;
    }

    public decimal GetBalance()
    {
        return _balance;
    }

    public void Deposit(decimal amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Сумма должна быть положительной.");
            return;
        }

        _balance += amount;
        Console.WriteLine($"Пополнение: +{amount}. Новый баланс: {_balance}");
    }

    public void TryWithdraw(decimal amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Сумма должна быть положительной.");
            return;
        }

        if (amount > _balance)
        {
            Console.WriteLine("Недостаточно средств.");
            return;
        }

        _balance -= amount;
        Console.WriteLine($"Снятие: -{amount}. Остаток: {_balance}");
    }
}

// =====================================================================
// Класс Order — с private вспомогательными методами.
// =====================================================================

public class Order
{
    public decimal CalculateTotal()
    {
        decimal subtotal = CalculateSubtotal();
        decimal tax = CalculateTax(subtotal);
        decimal discount = CalculateDiscount(subtotal);
        return subtotal + tax - discount;
    }

    // Private — снаружи не видны, только для декомпозиции
    private decimal CalculateSubtotal() => 1000m;
    private decimal CalculateTax(decimal subtotal) => subtotal * 0.2m;
    private decimal CalculateDiscount(decimal subtotal) => subtotal > 500 ? subtotal * 0.1m : 0m;
}
    }
