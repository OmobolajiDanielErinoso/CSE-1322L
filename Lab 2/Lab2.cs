using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_2
{
    internal class Lab2
    {
        static void Main(string[] args) {
            bool keepRunning = true;
            int input; //  for miscellaneous use regarding int(s)
            float input_f; // for miscellaneous use regarding float(s)
            StockItem milk = new StockItem("1 Gallon of Milk", 3.60f, 15);
            StockItem bread = new StockItem("1 Loaf of Bread", 1.98f, 30);

            do
            {
                Console.WriteLine("1. Sold One Milk");
                Console.WriteLine("2. Sold One Bread");
                Console.WriteLine("3. Change price of Milk");
                Console.WriteLine("4. Change price of Bread");
                Console.WriteLine("5. Add Milk to inventory");
                Console.WriteLine("6. Add Bread to Inventory");
                Console.WriteLine("7. See Inventory");
                Console.WriteLine("8. Quit");
                input = Convert.ToInt32(Console.ReadLine());

                switch (input)
                {
                    case 1:
                        milk.lowerQuantity(1); break;

                    case 2:
                        bread.lowerQuantity(1); break;

                    case 3:
                        Console.WriteLine("What is the new price for milk");
                        input_f = float.Parse(Console.ReadLine());
                        milk.setPrice(input_f); break;

                    case 4:
                        Console.WriteLine("What is the new price for bread");
                        input_f = float.Parse(Console.ReadLine());
                        bread.setPrice(input_f); break;

                    case 5:
                        Console.WriteLine("How many milk did we get?");
                        input = int.Parse(Console.ReadLine());
                        milk.raiseQuantity(input); break;

                    case 6:
                        Console.WriteLine("How many bread did we get?");
                        input = int.Parse(Console.ReadLine());
                        bread.raiseQuantity(input); break;

                    case 7:
                        Console.WriteLine("\nMilk: " + milk.ToString());
                        Console.WriteLine("Bread: " + bread.ToString());
                        break;

                    case 8:
                        keepRunning = false; break;

                }
                Console.WriteLine(""); 
            }
            while (keepRunning);
            //////////////////////////////
        }
    }
}
