using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_6
{
    internal class Lab6
    {
        static void Main(string[] args)
        {
            FibIteration fib = new FibIteration();
            FIbFormula formula = new FIbFormula();
            Console.WriteLine(fib.calculate_fib(10));
            Console.WriteLine(formula.calculate_fib(10));
        }
    }
}
