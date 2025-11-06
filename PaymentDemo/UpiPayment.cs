using PaymentDemo.Interfaces;
using PaymentDemo.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentDemo
{
    public class UpiPayment : Payment, ILogger
    {
        public UpiPayment(decimal amount, string currency) : base(amount, currency) { }
        public override void ProcessPayment()
        {
            Console.WriteLine("Processing UPI payment...");
            System.Threading.Thread.Sleep(250);
            Console.WriteLine("Payment processed via UPI gateway.");
        }
        public void Log(string message)
        {
            Console.WriteLine($"[LOG] {message}");
        }
    }
}
