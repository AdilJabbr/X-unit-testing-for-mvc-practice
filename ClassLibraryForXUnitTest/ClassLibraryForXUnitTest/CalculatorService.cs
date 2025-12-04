using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibraryForXUnitTest
{
    public class CalculatorService : ICalculatorService
    {
        public int Add(int x, int y)
        {
            return x + y;
        }

        public int Multiply(int x, int y)
        {
            if (x==0 || y==0)
            {
                throw new Exception("ur value cant be zero");
            }
            return x * y;
        }
    }
}
