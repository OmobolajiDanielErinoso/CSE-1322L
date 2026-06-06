using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Midterm
{
    internal class QuestionA
    {
        public static int sumArray(int[] a)
        {
            int sum = 0;

            foreach (int i in a)
            {
                sum += i;
            }

            return sum;
        }

        public static void printArray(int[] a)
        {
            for(int i = 0; i < a.Length; i++)
            {
                if(a[i] == a.Length - 1)
                { Console.Write(a[i] + "="); }

                else
                {
                    Console.Write(i + "+");
                }
            } 

        }

        public static void Main(string[] args){
            Random rand = new Random();
            int randNum = rand.Next(1, 7);
            int input;

            int[] array = new int[randNum];

            for (int i = 0; i < array.Length; i++)
            {
                array[i] = rand.Next(0, 25);
            }

            printArray(array);

            input = int.Parse(Console.ReadLine());

            if (input == sumArray(array))
            {
                Console.WriteLine("Correct");
            }
            else
            {
                Console.WriteLine("incorrect, the right answer was " + sumArray(array));
            }

        }
    }
}
