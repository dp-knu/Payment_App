using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Payment_App
{
    public abstract class PaymentBase
    {
        public double Amount { get; protected set; }
        public DateTime PaymentDate { get; init; } = DateTime.Now;

        protected PaymentBase(double amount)
        {
            if (amount <= 0) throw new ArgumentException("Сума має бути > 0");
            Amount = amount;
        }

        public abstract string GetPaymentInfo();
    }
}
