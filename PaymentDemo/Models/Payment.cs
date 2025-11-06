using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentDemo.Models
{
    public abstract class Payment
    {
        public decimal Amount { get; set; }
        public string Currency { get; set; }
        public Guid TransactionId { get; private set; }

        protected Payment(decimal amount, string currency)
        {
            Amount = amount;
            Currency = currency;
            TransactionId = Guid.NewGuid();
        }

        public abstract void ProcessPayment();

        public virtual void PrintReceipt()
        {
            Console.WriteLine($"Receipt: {Amount} {Currency}, Transaction: {TransactionId}");
        }
    }
}
