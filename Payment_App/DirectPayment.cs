using Payment_App.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Payment_App
{
    public class DirectPayment : PaymentBase, IPayable
    {
        public DirectPayment(double amount) : base(amount) { }

        public string ProcessPayment() => $"Прямий платіж без комісії – {Amount:F2} грн";

        public override string GetPaymentInfo() => ProcessPayment();
    }
}
