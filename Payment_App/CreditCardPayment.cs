using Payment_App.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Payment_App
{
    public class CreditCardPayment : PaymentBase, IPayable, IFeeCalculable, ICashbackProvider
    {
        public string CardNumber { get; }

        public CreditCardPayment(double amount, string cardNumber) : base(amount)
        {
            CardNumber = MaskCardNumber(cardNumber);
        }

        private string MaskCardNumber(string card)
            => card.Length >= 4 ? "**** **** **** " + card[^4..] : "Невірний номер";

        public string ProcessPayment() => $"Оплачено карткою {CardNumber} – {Amount:F2} грн";

        public double CalculateFee(double amount) => amount * 0.02;    // 2%
        public double CalculateCashback(double amount) => amount * 0.01; // 1%

        public override string GetPaymentInfo() => ProcessPayment();
    }
}
