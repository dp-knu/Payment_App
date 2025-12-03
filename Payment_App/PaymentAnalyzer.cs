using Payment_App.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Payment_App
{
    public static class PaymentAnalyzer
    {
        // Поліморфізм №1 – працюємо через інтерфейс
        public static double GetTotalCashback(IEnumerable<ICashbackProvider> payments)
            => payments.Sum(p => p.CalculateCashback(p is PaymentBase pb ? pb.Amount : 0));

        // Поліморфізм №2
        public static double GetTotalFees(IEnumerable<IFeeCalculable> payments)
            => payments.Sum(p => p.CalculateFee(p is PaymentBase pb ? pb.Amount : 0));
    }
}
