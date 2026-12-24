// ExternalPaymentRequest.cs — External system's data format
public class ExternalPaymentRequest
{
    public string TransactionAmount { get; set; }  // External system uses string
    public string MaskedCardNumber { get; set; }   // External system uses masked format
    public string Currency { get; set; }
}

// ExternalPaymentResponse.cs — External system's response format
public class ExternalPaymentResponse
{
    public int StatusCode { get; set; }   // 200 = success, anything else = failure
    public string Message { get; set; }
}

// ExternalPaymentSystem.cs — The incompatible external system
public class ExternalPaymentSystem
{
    public ExternalPaymentResponse MakePayment(ExternalPaymentRequest request)
    {
        // Simulates calling the external payment API
        Console.WriteLine($"[ExternalSystem] Processing payment of {request.TransactionAmount} {request.Currency}");
        Console.WriteLine($"[ExternalSystem] Card: {request.MaskedCardNumber}");

        // Simulate a successful response
        return new ExternalPaymentResponse
        {
            StatusCode = 200,
            Message = "Transaction approved."
        };
    }
}
