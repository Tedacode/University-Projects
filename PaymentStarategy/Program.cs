using PaymentStrategy;

bool running = true;
PaymentContext? context = null;

Console.WriteLine("╔══════════════════════════════════╗");
Console.WriteLine("║     E-Commerce Payment System    ║");
Console.WriteLine("╚══════════════════════════════════╝\n");

while (running)
{
    Console.WriteLine("Select a payment method:");
    Console.WriteLine("  1. Credit Card");
    Console.WriteLine("  2. PayPal");
    Console.WriteLine("  3. Cryptocurrency");
    Console.WriteLine("  4. Exit");
    Console.Write("\nChoose an option: ");

    switch (Console.ReadLine())
    {
        case "1":
            Console.Write("Enter card number: ");
            string card = Console.ReadLine() ?? "0000000000000000";
            context = new PaymentContext(new CreditCardPayment(card));
            ProcessPayment(context);
            break;

        case "2":
            Console.Write("Enter PayPal email: ");
            string email = Console.ReadLine() ?? "user@paypal.com";
            context = new PaymentContext(new PayPalPayment(email));
            ProcessPayment(context);
            break;

        case "3":
            Console.Write("Enter wallet address: ");
            string wallet = Console.ReadLine() ?? "0xABC123";
            context = new PaymentContext(new CryptoPayment(wallet));
            ProcessPayment(context);
            break;

        case "4":
            running = false;
            Console.WriteLine("\n👋 Thank you for shopping with us!");
            break;

        default:
            Console.WriteLine("\n❌ Invalid option. Try again.\n");
            break;
    }
}

// ── Helper: ask for amount and execute payment ────────────────────────────────
static void ProcessPayment(PaymentContext context)
{
    Console.Write("Enter amount to pay: $");
    decimal.TryParse(Console.ReadLine(), out decimal amount);
    Console.WriteLine();
    context.ExecutePayment(amount);
    Console.WriteLine("\n✅ Payment successful!\n");
    Console.WriteLine(new string('─', 40) + "\n");
}