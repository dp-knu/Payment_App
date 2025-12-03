using Payment_App;
using Payment_App.Interfaces;
using Xunit;

namespace Payment_App.Tests
{
    public class DirectPaymentTests
    {
        [Fact]
        public void DirectPayment_HasNoFee()
        {
            var payment = new DirectPayment(999);
            Assert.False(payment is IFeeCalculable);
        }

        [Fact]
        public void GetPaymentInfo_ContainsNoCommissionText()
        {
            var payment = new DirectPayment(1500);
            string info = payment.GetPaymentInfo();
            Assert.Contains("БЕЗ КОМІСІЇ", info);
            Assert.Contains("1500,00", info);
        }

        [Fact]
        public void Amount_IsCorrectlySet()
        {
            var payment = new DirectPayment(777);
            Assert.Equal(777, payment.Amount);
        }
    }
}