namespace PaymentStrategy;

public interface IPaymentStrategy
{
    string MethodName { get; }
    void Pay(decimal amount);
}