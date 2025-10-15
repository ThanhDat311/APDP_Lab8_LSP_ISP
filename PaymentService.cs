using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LSP_ISP
{
    public class PaymentService
    {
        private readonly IPaymentMethob _paymentMethod;
        private readonly Ilogger _logger;
        private readonly INotifiler _notifiler;

        public PaymentService(IPaymentMethob paymentMethod, Ilogger logger, INotifiler notifiler)
        {
            _paymentMethod = paymentMethod;
            _logger = logger;
            _notifiler = notifiler;
        }

        public void ProcessPayment(decimal amount)
        {
            _paymentMethod.Pay(amount);
            _logger.Log($"Processed payment of {amount}");
            _notifiler.Notify($"Payment of {amount} processed successfully.");
        }
    }
}
