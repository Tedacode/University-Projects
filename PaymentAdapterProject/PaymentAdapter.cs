// PaymentAdapter.cs
public class PaymentAdapter : IPaymentAdapter
{
    private readonly ExternalPaymentSystem _externalPaymentSystem;

    public PaymentAdapter()
    {
        _externalPaymentSystem = new ExternalPaymentSystem();
    }

    public bool ProcessPayment(PaymentDetails paymentDetails)
    {
        // Step 1: Convert application's PaymentDetails → ExternalPaymentRequest
        ExternalPaymentRequest externalRequest = ConvertToExternalRequest(paymentDetails);

        // Step 2: Communicate with the external payment system
        ExternalPaymentResponse externalResponse = _externalPaymentSystem.MakePayment(externalRequest);

        // Step 3: Convert ExternalPaymentResponse → bool (application's format)
        return ConvertToApplicationResponse(externalResponse);
    }

    // Converts PaymentDetails to the format expected by the external system
    private ExternalPaymentRequest ConvertToExternalRequest(PaymentDetails paymentDetails)
    {
        return new ExternalPaymentRequest
        {
            TransactionAmount = paymentDetails.Amount.ToString("F2"), // e.g. "100.00"
            MaskedCardNumber = MaskCardNumber(paymentDetails.CardNumber),
            Currency = "USD" // Default currency; could be extended
        };
    }

    // Converts the external system's response to a simple bool
    private bool ConvertToApplicationResponse(ExternalPaymentResponse response)
    {
        return response.StatusCode == 200;
    }

    // Masks all but the last 4 digits of the card number for security
    private string MaskCardNumber(string cardNumber)
    {
        string digitsOnly = cardNumber.Replace(" ", "");
        if (digitsOnly.Length < 4)
            return cardNumber;

        string lastFour = digitsOnly.Substring(digitsOnly.Length - 4);
        return "**** **** **** " + lastFour;
    }
}