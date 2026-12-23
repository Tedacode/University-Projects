// Program.cs
class Program
{
    static void Main(string[] args)
    {
        // Create an instance of the payment adapter
        IPaymentAdapter paymentAdapter = new PaymentAdapter();

        // Prepare payment data
        PaymentDetails paymentDetails = new PaymentDetails
        {
            Amount = 100,
            CardNumber = "1234 5678 9012 3456"
        };

        // Process payment using the adapter
        bool paymentResult = paymentAdapter.ProcessPayment(paymentDetails);

        // Handle payment result
        if (paymentResult)
        {
            Console.WriteLine("The payment has been successfully processed.");
        }
        else
        {
            Console.WriteLine("There was a problem processing the payment.");
        }
    }
}