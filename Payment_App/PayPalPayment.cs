using Payment_App.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Payment_App
{
    public class PayPalPayment : PaymentBase, IPayable, IFeeCalculable
    {
        public string Email { get; }

        public PayPalPayment(double amount, string email) : base(amount)
        {
            Email = email;
        }

        public string ProcessPayment() => $"Оплачено через PayPal ({Email}) – {Amount:F2} грн";

        public double CalculateFee(double amount) => 5.0 + amount * 0.03; // фікс + 3%

        public override string GetPaymentInfo() => ProcessPayment();
    }
}
