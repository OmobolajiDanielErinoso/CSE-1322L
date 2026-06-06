using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final_Exam
{
    internal class QuestionB
    {
        public static void printBinary(int i)
        {
            if (i <= 0)
            { return; }
            
            else
            { printBinary(i / 2); }

            Console.Write((i%2));
        }
        public static void main(string[] args){
            int temp;
            try
            {
                StreamReader sr = new StreamReader("numbers.txt");
                while (!sr.EndOfStream)
                {
                    temp = int.Parse(sr.ReadLine());
                    Console.WriteLine(temp + " in binary is ");
                    printBinary(temp);
                    Console.WriteLine("");
                }
            }
            catch (Exception e) { Console.WriteLine(e.Message); }
        }
    }
}
