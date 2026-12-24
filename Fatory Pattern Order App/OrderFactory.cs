namespace OnlineStoreFactory;

public enum OrderType { Physical, Digital, Service }

public class OrderFactory
{
    // Single factory method — returns IOrder regardless of concrete type
    public IOrder CreateOrder(OrderType type, string orderId, string address,
                              string itemName, decimal price)
    {
        return type switch
        {
            OrderType.Physical => new PhysicalProductOrder(orderId, address, itemName, price),
            OrderType.Digital  => new DigitalProductOrder (orderId, address, itemName, price),
            OrderType.Service  => new ServiceOrder         (orderId, address, itemName, price),
            _                  => throw new ArgumentException("Unknown order type.")
        };
    }
}