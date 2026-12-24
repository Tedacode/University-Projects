namespace PaymentStrategy;

public class PaymentContext
{
    // The active strategy — swappable at any time
    private IPaymentStrategy _strategy;

    public PaymentContext(IPaymentStrategy strategy) => _strategy = strategy;

    // Switch strategy at runtime
    public void SetStrategy(IPaymentStrategy strategy)
    {
        _strategy = strategy;
        Console.WriteLine($"\n  🔄 Payment method switched to: {_strategy.MethodName}\n");
    }

    // Delegate payment execution to the current strategy
    public void ExecutePayment(decimal amount) => _strategy.Pay(amount);
}