using Payment_App;
using Xunit;

namespace Payment_App.Tests
{
    public class CreditCardPaymentTests
    {
        [Fact]
        public void CalculateFee_Returns2Percent()
        {
            var payment = new CreditCardPayment(1000, "1234567890123456");
            double fee = payment.CalculateFee(1000);
            Assert.Equal(20.0, fee);
        }

        [Fact]
        public void CalculateCashback_Returns1Percent()
        {
            var payment = new CreditCardPayment(1000, "1111222233334444");
            double cashback = payment.CalculateCashback(1000);
            Assert.Equal(10.0, cashback);
        }

        [Fact]
        public void GetPaymentInfo_ShowsMaskedCard()
        {
            var payment = new CreditCardPayment(500, "1234567890123456");
            string info = payment.GetPaymentInfo();
            Assert.Contains("**** **** **** 3456", info);
            Assert.Contains("500,00", info);
        }
    }
}