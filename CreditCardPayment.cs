using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LSP_ISP
{
    public class CreditCardPayment: IPaymentMethob
    {
        public void Pay(decimal amount)
        {
            Console.WriteLine($"Processing credit card payment of {amount}");
        }
    }
}
