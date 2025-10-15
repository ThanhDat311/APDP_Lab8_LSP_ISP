using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LSP_ISP
{
    public class EmailNotifiler: INotifiler
    {
        public void Notify(string message)
        {
            Console.WriteLine($"Sending email notification: {message}");
        }
    }
}
