using System;
using PaymentDemo.Payments;
using PaymentDemo.Interfaces;

namespace PaymentDemo
{
    class Program
    {
        static void Main(string[] args)
        {
            var payment1 = new CreditCardPayment(5000m, "INR");
            payment1.ProcessPayment();
            payment1.PrintReceipt();

            if (payment1 is IRefundable refundable)
                refundable.Refund(2000m);

            if (payment1 is ILogger logger1)
                logger1.Log("Credit card payment completed.");

            Console.WriteLine();

            var payment2 = new UpiPayment(1500m, "INR");
            payment2.ProcessPayment();
            payment2.PrintReceipt();

            if (payment2 is ILogger logger2)
                logger2.Log("UPI payment completed.");

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
