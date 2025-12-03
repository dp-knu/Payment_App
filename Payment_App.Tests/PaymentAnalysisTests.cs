using Payment_App;
using Payment_App.Interfaces;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace Payment_App.Tests
{
    public class PaymentAnalysisTests
    {
        [Fact]
        public void TotalCashback_CalculatedOnlyForCreditCards()
        {
            var payments = new List<PaymentBase>
            {
                new CreditCardPayment(1000, "1111"),
                new CreditCardPayment(2000, "2222"),
                new PayPalPayment(500, "a@b.c"),
                new DirectPayment(10000)
            };

            var cashbackProviders = payments.OfType<ICashbackProvider>();
            double total = cashbackProviders.Sum(p => p.CalculateCashback(((PaymentBase)p).Amount));

            Assert.Equal(30.0, total); // 10 + 20
        }

        [Fact]
        public void TotalFees_IgnoresDirectPayment()
        {
            var payments = new List<PaymentBase>
            {
                new CreditCardPayment(1000, "1111"),
                new PayPalPayment(1000, "x@y.z"),
                new DirectPayment(5000)
            };

            var feeProviders = payments.OfType<IFeeCalculable>();
            double total = feeProviders.Sum(p => p.CalculateFee(((PaymentBase)p).Amount));

            Assert.Equal(55.0, total); // 20 + 35
        }
    }
}