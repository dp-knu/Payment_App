using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Payment_App.Interfaces
{
    public interface IFeeCalculable
    {
        double CalculateFee(double amount);
    }
}
