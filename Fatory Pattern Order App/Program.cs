using OnlineStoreFactory;

var factory = new OrderFactory();
var orders  = new List<IOrder>();       // keep placed orders in memory

bool running = true;
while (running)
{
    Console.WriteLine("\n1. Order a physical product");
    Console.WriteLine("2. Order a digital product");
    Console.WriteLine("3. Order a service");
    Console.WriteLine("4. View all orders");
    Console.WriteLine("5. Exit the application");
    Console.Write("\nChoose an option: ");

    switch (Console.ReadLine())
    {
        case "1":
            orders.Add(PlaceOrder(OrderType.Physical, "product name", "delivery address"));
            Console.WriteLine("\n✔  Physical product order has been placed.");
            break;

        case "2":
            orders.Add(PlaceOrder(OrderType.Digital, "product name", "email address"));
            Console.WriteLine("\n✔  Digital product order has been placed.");
            break;

        case "3":
            orders.Add(PlaceOrder(OrderType.Service, "service name", "service address"));
            Console.WriteLine("\n✔  Service order has been placed.");
            break;

        case "4":
            if (orders.Count == 0)
            {
                Console.WriteLine("\nNo orders placed yet.");
            }
            else
            {
                Console.WriteLine($"\n── {orders.Count} order(s) ──────────────────────────");
                foreach (var o in orders) o.DisplayDetails();
            }
            break;

        case "5":
            running = false;
            Console.WriteLine("\nThank you for using our application!");
            break;

        default:
            Console.WriteLine("\nInvalid option. Please try again.");
            break;
    }
}

// ── Local helper: collect common inputs ─────────────────────────────────────
IOrder PlaceOrder(OrderType type, string itemLabel, string addressLabel)
{
    Console.Write("Enter order ID: ");
    string id = Console.ReadLine() ?? "N/A";

    Console.Write($"Enter {addressLabel}: ");
    string address = Console.ReadLine() ?? "N/A";

    Console.Write($"Enter {itemLabel}: ");
    string item = Console.ReadLine() ?? "N/A";

    Console.Write($"Enter {itemLabel} price: ");
    decimal.TryParse(Console.ReadLine(), out decimal price);

    return factory.CreateOrder(type, id, address, item, price);
}