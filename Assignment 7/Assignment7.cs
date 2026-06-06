using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_7
{
    internal class Assignment7
    {
        public static string giveReverse(string s)
        {
            string[] parts = s.Split('x');
            string reverse = "";

            for (int i = parts.Length-1; i >= 0; i--)
            {
                reverse += parts[i] + "x";
            }
            return reverse.Remove(reverse.Length -1);
        }

        public static int findFactor (int target, Prime obj)
        {
            for (int i = 0; i < target; i++)
            {
                if (target % obj.getPrime(i) == 0)
                { return obj.getPrime(i);}
            }
            return -1;
        }
        static void Main(string[] args)
        {
            const int ten_thou = 10000;
            Prime Prime = new Prime(10000);
            Random rand = new Random();
            int target;
            int current_factor;
            string list_of_primes = "";

            do
            {
                target = rand.Next(ten_thou);
            }
            while (target > 2 && Prime.isPrime(target));

            Console.WriteLine("What primes make up " + target + "?");
            do
            {
                current_factor = findFactor(target, Prime);

                if (current_factor < 2)
                {
                    break;
                }

                else
                {
                    list_of_primes += (current_factor + "x");
                    target /= current_factor;
                }
            }
            while (true);
            list_of_primes = list_of_primes.Remove(list_of_primes.Length - 1);
            Console.WriteLine(giveReverse(list_of_primes));
        }
    }
}
