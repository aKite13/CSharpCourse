namespace Module02.Homework02;

public class Task131
{

        public static void Run()
        {
            Console.WriteLine("===== ORDER MANAGEMENT =====");

            string customerName = "Alexander";
            decimal productPrice = 5700.59m;
            decimal discount = 500m;

            PrintCustomer(customerName);

            decimal finalPrice = CalculatePrice(productPrice, discount);

            PrintPrice(productPrice, discount, finalPrice);

            int orderNumber = GenerateOrderNumber(100);

            Console.WriteLine($"Order number: {orderNumber}");

            PrintOrderStatus("Processing");

            decimal accountBalance = 1000m;

            AddBalance(ref accountBalance, 500m);

            Console.WriteLine($"Account balance: {accountBalance:F2}");

            bool isValid = TryGetQuantity("5", out int quantity);

            if (isValid)
            {
                Console.WriteLine($"Order quantity: {quantity}");
            }
        }

        public static void PrintCustomer(string name)
        {
            Console.WriteLine($"Customer: {name}");
        }

        public static decimal CalculatePrice(decimal price, decimal discount)
        {
            return price - discount;
        }

        public static void PrintPrice(
            decimal originalPrice,
            decimal discount,
            decimal finalPrice)
        {
            Console.WriteLine($"Original price: {originalPrice:F2}");
            Console.WriteLine($"Discount: {discount:F2}");
            Console.WriteLine($"Final price: {finalPrice:F2}");
        }

        public static int GenerateOrderNumber(int startNumber)
        {
            return startNumber + 1;
        }

        public static void PrintOrderStatus(string status = "Created")
        {
            Console.WriteLine($"Order status: {status}");
        }

        public static void AddBalance(ref decimal balance, decimal amount)
        {
            balance += amount;
        }

        public static bool TryGetQuantity(string input, out int quantity)
        {
            return int.TryParse(input, out quantity);
        }
}
    
