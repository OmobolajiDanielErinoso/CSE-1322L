using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_7
{
    internal class Prime
    {
        LinkedList <int> prime_numbers = new LinkedList<int> ();

        public Prime(int max)
        {
            bool[] numbers = new bool[max];
            int cutoff_number = (int)Math.Sqrt(max);
            for (int i = 0; i < max; i++)
            { numbers[i] = true; }

            for (int i = 2; i < max; i++)
            {
                if (numbers[i] == false)
                { continue; }

                for (int j = i+1; j < max; j++)
                {
                    if (j % i == 0)
                    { numbers[j] = false; }
                }

                if (i == cutoff_number)
                { break; }
            }

            for (int i = 2; i < max; i++)
            {
                if (numbers[i] == true)
                { prime_numbers.AddLast(i); }
            }
        }

        public bool isPrime(int target)
        {
            foreach (int i in prime_numbers)
            {
                if (i == target)
                { return true; }
            }
            return false;
        }

        public int getPrime(int pos)
        {
            try
            {
                return prime_numbers.ElementAt(pos);
            }
            catch (Exception e) { Console.WriteLine(e.Message); return -1; }
        }

        public LinkedList<int> getPrimeNumbers()
        { return prime_numbers; }
    }
}
