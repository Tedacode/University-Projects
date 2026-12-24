namespace PaymentStrategy;

// ── 1. Credit Card ────────────────────────────────────────────────────────────
public class CreditCardPayment : IPaymentStrategy
{
    public string MethodName => "Credit Card";

    private readonly string _cardNumber;

    public CreditCardPayment(string cardNumber) => _cardNumber = cardNumber;

    public void Pay(decimal amount)
    {
        Console.WriteLine($"  💳 Paid {amount:C} via Credit Card");
        Console.WriteLine($"     Card ending in: ...{_cardNumber[^4..]}");
    }
}

// ── 2. PayPal ─────────────────────────────────────────────────────────────────
public class PayPalPayment : IPaymentStrategy
{
    public string MethodName => "PayPal";

    private readonly string _email;

    public PayPalPayment(string email) => _email = email;

    public void Pay(decimal amount)
    {
        Console.WriteLine($"  🅿️  Paid {amount:C} via PayPal");
        Console.WriteLine($"     Account: {_email}");
    }
}

// ── 3. Cryptocurrency ─────────────────────────────────────────────────────────
public class CryptoPayment : IPaymentStrategy
{
    public string MethodName => "Cryptocurrency";

    private readonly string _walletAddress;

    public CryptoPayment(string walletAddress) => _walletAddress = walletAddress;

    public void Pay(decimal amount)
    {
        Console.WriteLine($"  ₿  Paid {amount:C} via Cryptocurrency");
        Console.WriteLine($"     Wallet: {_walletAddress}");
    }
}