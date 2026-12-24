namespace OnlineStoreFactory;

public interface IOrder
{
    string OrderId          { get; }
    string DeliveryAddress  { get; }
    string ItemName         { get; }
    decimal Price           { get; }

    void    DisplayDetails();
    decimal CalculateTotalPrice();
}