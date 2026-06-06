using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_7
{
    internal class Lab7B
    {
        public static string repeatNTimes(string s, int i)
        {
            if (i == 0)
            { return ""; }

            return s + repeatNTimes(s, i - 1);
        }

        public static bool isReverse(string s1, string s2)
        {
            /*if (s1[0] == s2[s2.Length - 1])
            {
                s1 = s1.Remove(0, 1);
                s2 = s2.Remove(s2.Length - 1);

                if(s1.Length == 1 && s2.Length == 1)
                {
                    if (s1[0] == s2[s2.Length - 1])
                    { return true; }

                    else
                    { return false; }
                }
                return isReverse(s1, s2);
                
            }
            else
            { return false; }*/
            // The above commented code is just another way I wrote the method that also works

            if ((s1.Length == 1) && (s2.Length == 1))
            {
                if (s1[0] == s2[0])
                { return true; }

                else
                { return false; }
            }

            if (s1[0] == s2[s2.Length - 1])
            {
                return isReverse(s1.Remove(0, 1), s2.Remove(s2.Length - 1));
            }

            else
            { return false; }
        }

        public static void Main(string[] args)
        {
            string s1, s2;
            Console.WriteLine(repeatNTimes("I must study recursion until it makes sense\n ", 100));

            Console.WriteLine("\nEnter the first string");
            s1 = Console.ReadLine();
            Console.WriteLine("Enter the second string");
            s2 = Console.ReadLine();

            if (isReverse(s1, s2))
            {
                Console.WriteLine(s1 + " is the reverse of " + s2);
            }
            else
            {
                Console.WriteLine(s1 + " is not the reverse of " + s2);
            }
        }
    }
}
