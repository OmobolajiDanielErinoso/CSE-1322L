using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_6
{
    internal class FIbFormula
    {
        public int calculate_fib(int n)
        {
            double num;
            num = ((Math.Pow(((1 + Math.Sqrt(5)) / 2), n)) - ((Math.Pow((1 - Math.Sqrt(5)) / 2, n)))) /Math.Sqrt(5);
            return (int)num;
        }
    }
}
