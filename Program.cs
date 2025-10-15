namespace LSP_ISP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IPaymentMethob payment= new CreditCardPayment();
            Ilogger logger = new ConsoleLogger();
            logger.Log("This is a log message.");
            Ilogger fileLogger = new FileLogger();
            fileLogger.Log("This is a file log message.");
            INotifiler emailNotifier = new EmailNotifiler();
            emailNotifier.Notify("This is an email notification.");

            PaymentService paymentService = new PaymentService(payment, logger, emailNotifier);
            paymentService.ProcessPayment(100.00m);
        }
    }
}
