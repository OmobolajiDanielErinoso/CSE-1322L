using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_5
{
    internal class Lab5
    {
        static void Main(string[] args)
        {
            Item[] myCollection = new Item[5];
            char c_input;
            string s_input1;
            string s_input2;
            long l_input;

            for (int i = 0; i < myCollection.Length; i++)
            {
                Console.WriteLine("Please enter B for Book or P for Periodical");
                c_input = char.Parse(Console.ReadLine());

                switch (c_input)
                {
                    case 'B':
                        Console.WriteLine("Please enter the name of the Book");
                        s_input1 = Console.ReadLine();
                        Console.WriteLine("Please enter the Author of the Book");
                        s_input2 = Console.ReadLine();
                        Console.WriteLine("Please enter the ISBN of the Book");
                        l_input = long.Parse(Console.ReadLine());
                        myCollection[i] = new Book(s_input1, l_input, s_input2);
                        break;

                    case 'P':
                        Console.WriteLine("Please enter the name of the Periodical");
                        s_input1 = Console.ReadLine();
                        Console.WriteLine("Please enter the issue number");
                        l_input = long.Parse(Console.ReadLine());
                        myCollection[i] = new Periodical(s_input1, l_input);
                        break;
                } // end of switch
                
            }// end of for loop

            Console.WriteLine("\nYour Items:");
            foreach (Item i in myCollection)
            {
                Console.WriteLine(i.getListing() + "\n");
            }    
        }
    }
}
