using Payment_App;
using Xunit;

namespace Payment_App.Tests
{
    public class PayPalPaymentTests
    {
        [Fact]
        public void CalculateFee_ReturnsFixedPlus3Percent()
        {
            var payment = new PayPalPayment(1000, "user@example.com");
            double fee = payment.CalculateFee(1000);
            Assert.Equal(35.0, fee); // 5 + 30
        }

        [Fact]
        public void GetPaymentInfo_ContainsEmailAndAmount()
        {
            var payment = new PayPalPayment(2500, "test@paypal.com");
            string info = payment.GetPaymentInfo();
            Assert.Contains("test@paypal.com", info);
            Assert.Contains("2500,00", info);
        }
    }
}