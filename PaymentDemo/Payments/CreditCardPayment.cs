using PaymentDemo.Interfaces;
using PaymentDemo.Models;


namespace PaymentDemo.Payments
{
    public class CreditCardPayment : Payment,ILogger,IRefundable
    {
        public CreditCardPayment(decimal amount, string currency)
            : base(amount, currency) { }

        public override void ProcessPayment()
        {
            Console.WriteLine("Processing credit card payment...");
            // Simulate gateway work
            System.Threading.Thread.Sleep(400);
            Console.WriteLine("Payment processed by credit card gateway.");
        }
        public void Refund(decimal amount)
        {
            Console.WriteLine($"Refunding {amount} {Currency} to credit card.");
        }

        public void Log(string message)
        {
            Console.WriteLine($"[LOG] {message}");
        }
    }
}
