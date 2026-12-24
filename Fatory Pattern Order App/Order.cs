namespace OnlineStoreFactory;

// ── Physical Product ────────────────────────────────────────────────────────
public class PhysicalProductOrder : IOrder
{
    public string  OrderId         { get; }
    public string  DeliveryAddress { get; }
    public string  ItemName        { get; }
    public decimal Price           { get; }

    public PhysicalProductOrder(string orderId, string address,
                                string productName, decimal price)
    {
        OrderId         = orderId;
        DeliveryAddress = address;
        ItemName        = productName;
        Price           = price;
    }

    public decimal CalculateTotalPrice() => Price;          // extend with tax/shipping if needed

    public void DisplayDetails()
    {
        Console.WriteLine("┌─── Physical Product Order ───────────────┐");
        Console.WriteLine($"│  ID      : {OrderId}");
        Console.WriteLine($"│  Product : {ItemName}");
        Console.WriteLine($"│  Price   : {CalculateTotalPrice():C}");
        Console.WriteLine($"│  Address : {DeliveryAddress}");
        Console.WriteLine("└──────────────────────────────────────────┘");
    }
}

// ── Digital Product ─────────────────────────────────────────────────────────
public class DigitalProductOrder : IOrder
{
    public string  OrderId         { get; }
    public string  DeliveryAddress { get; }   // e-mail / account used as "address"
    public string  ItemName        { get; }
    public decimal Price           { get; }

    public DigitalProductOrder(string orderId, string deliveryEmail,
                               string productName, decimal price)
    {
        OrderId         = orderId;
        DeliveryAddress = deliveryEmail;
        ItemName        = productName;
        Price           = price;
    }

    public decimal CalculateTotalPrice() => Price;          // no shipping cost for digital goods

    public void DisplayDetails()
    {
        Console.WriteLine("┌─── Digital Product Order ────────────────┐");
        Console.WriteLine($"│  ID      : {OrderId}");
        Console.WriteLine($"│  Product : {ItemName}");
        Console.WriteLine($"│  Price   : {CalculateTotalPrice():C}");
        Console.WriteLine($"│  Email   : {DeliveryAddress}");
        Console.WriteLine("└──────────────────────────────────────────┘");
    }
}

// ── Service ─────────────────────────────────────────────────────────────────
public class ServiceOrder : IOrder
{
    public string  OrderId         { get; }
    public string  DeliveryAddress { get; }
    public string  ItemName        { get; }
    public decimal Price           { get; }

    public ServiceOrder(string orderId, string address,
                        string serviceName, decimal price)
    {
        OrderId         = orderId;
        DeliveryAddress = address;
        ItemName        = serviceName;
        Price           = price;
    }

    public decimal CalculateTotalPrice() => Price;

    public void DisplayDetails()
    {
        Console.WriteLine("┌─── Service Order ────────────────────────┐");
        Console.WriteLine($"│  ID      : {OrderId}");
        Console.WriteLine($"│  Service : {ItemName}");
        Console.WriteLine($"│  Price   : {CalculateTotalPrice():C}");
        Console.WriteLine($"│  Address : {DeliveryAddress}");
        Console.WriteLine("└──────────────────────────────────────────┘");
    }
}