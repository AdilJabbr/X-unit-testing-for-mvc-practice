using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibraryForXUnitTest
{
    public interface ICalculatorService
    {
        public int Add (int x, int y);
        public int Multiply(int x, int y);
    }
}
