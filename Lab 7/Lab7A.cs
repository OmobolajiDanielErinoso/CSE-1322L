using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_7
{
    internal class Lab7A
    {

        public static int recursive_multiply(int a, int b)
        {
            if (b == 0)
            { return 0; }

            return a + recursive_multiply(a, b - 1);
        }

        public static int recursive_div(int a, int b)
        {
            if (a < b)
            { return 0; }

            else if (b == 0)
            { return -1; }

            else if (a == b)
            { return 1; }

            a -= b;

            return 1 + recursive_div(a, b);
        }

        public static int recursive_mod(int a, int b)
        {
            if (a < b)
            { return a; }

            else if (b == 0)
            { return -1; }

            else if (a == b)
            { return 0; }

            a -= b;

            return recursive_mod(a, b);
        }


      /*  public static void Main(string[] args)
        {
            int input;
            int misc_Int;
            bool keepRunning = true;

            do
            {
                Console.WriteLine("0. Quit");
                Console.WriteLine("1. Multiply 2 numbers");
                Console.WriteLine("2. Div 2 numbers");
                Console.WriteLine("3. Mod 2 numbers");
                input = int.Parse(Console.ReadLine());

                switch (input)
                {
                    case 0:
                        keepRunning = false; break;

                    case 1:
                        Console.WriteLine("Enter first number");
                        misc_Int = int.Parse(Console.ReadLine());
                        Console.WriteLine("Enter second number");
                        input = int.Parse(Console.ReadLine());
                        Console.WriteLine("Answer: " + recursive_multiply(misc_Int, input));
                        break;

                    case 2:
                        Console.WriteLine("Enter first number");
                        misc_Int = int.Parse(Console.ReadLine());
                        Console.WriteLine("Enter second number");
                        input = int.Parse(Console.ReadLine());
                        Console.WriteLine("Answer: " + recursive_div(misc_Int, input));
                        break;

                    case 3:
                        Console.WriteLine("Enter first number");
                        misc_Int = int.Parse(Console.ReadLine());
                        Console.WriteLine("Enter second number");
                        input = int.Parse(Console.ReadLine());
                        Console.WriteLine("Answer: " + recursive_mod(misc_Int, input));
                        break;
                }
            }
            while (keepRunning);
        }*/
    }
}
