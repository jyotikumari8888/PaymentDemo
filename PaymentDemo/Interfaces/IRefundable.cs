using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentDemo.Interfaces
{
    internal interface IRefundable
    {
        void Refund(decimal amount);
    }
}
