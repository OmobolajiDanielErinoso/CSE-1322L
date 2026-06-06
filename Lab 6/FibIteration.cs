using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_6
{
    internal class FibIteration : IFindFib
    {
        public int calculate_fib(int n)
        {
            int num1 = 0;
            int num2 = 1;
            int next_num = 0;
            for (int i = 0; i < n-1; i++)
            {
                if ((i % 2) == 0)
                {
                    next_num = num1 + num2;
                    num1 = next_num;
                }
                else
                {
                    next_num = num1 + num2;
                    num2 = next_num;
                }
            }
            return next_num;

        }
    }
}
