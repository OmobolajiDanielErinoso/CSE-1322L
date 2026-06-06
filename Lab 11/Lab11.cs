using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_11
{
    internal class Lab11
    {
        static void Main(string[] args)
        {
            BlueRayCollection collection = new BlueRayCollection();
            int choice;
            bool keepRunning = true;
            string title;
            string director;
            int year;
            double cost;

            do
            {
                Console.WriteLine("0. Quit");
                Console.WriteLine("1. Add BlueRay to collection");
                Console.WriteLine("2. See collection");
                choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 0:
                        keepRunning = false; break;

                    case 1:
                        Console.WriteLine("What is the title?");
                        title = Console.ReadLine();
                        Console.WriteLine("Who is the director?");
                        director = Console.ReadLine();
                        Console.WriteLine("What is the year of release?");
                        year = int.Parse(Console.ReadLine());
                        Console.WriteLine("What is the cost?");
                        cost = double.Parse(Console.ReadLine());
                        collection.add(title, director, year, cost);
                        Console.WriteLine();
                        break;

                    case 2:
                        collection.show_all(); break;
                }
            }
            while (keepRunning);
        }
    }
}
