using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_9
{
    internal class Lab9
    {
        static void Main(string[] args)
        {
            int lineNum = 0;
            string miscString1;
            string miscString2;

            Console.WriteLine("Please provide file name 1");
            miscString1 = Console.ReadLine();
            Console.WriteLine("Please provide file name 2");
            miscString2 = Console.ReadLine();
            Console.WriteLine();

            try
            {
                StreamReader sr1 = new StreamReader(miscString1);
                StreamReader sr2 = new StreamReader(miscString2);

                while (!sr1.EndOfStream || !sr2.EndOfStream)
                {
                    lineNum++;

                    if (!sr1.EndOfStream)
                    {
                        miscString1 = sr1.ReadLine();
                    }
                    else
                    {
                        { Console.WriteLine("\nFiles have different number of lines"); break; }
                    }

                    if (!sr2.EndOfStream)
                    {
                        miscString2 = sr2.ReadLine();
                    }
                    else
                    {
                        { Console.WriteLine("\nFiles have different number of lines"); break; }
                    }


                    if (!miscString1.Equals(miscString2))
                    {
                        Console.WriteLine("Line " + lineNum + "\n");
                        Console.WriteLine("< " + miscString1 + "\n");
                        Console.WriteLine("> " + miscString2 + "\n");
                    }
                }
                sr1.Close();
                sr2.Close();
            }
            catch (IOException e) { Console.WriteLine(e.Message); }
        }
    }
}
