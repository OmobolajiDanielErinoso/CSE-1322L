using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_4
{
    internal class Lab4
    {
        static void Main(string[] args)
        {
            Checking checking = new Checking();
            Savings savings = new Savings();
            bool keepRunning = true;
            int input;
            float amount;

            do
            {
                Console.WriteLine("1. Withdraw from Checking");
                Console.WriteLine("2. Withdraw from Savings");
                Console.WriteLine("3. Deposit to Checking");
                Console.WriteLine("4. Deposit to Savings");
                Console.WriteLine("5. Balance of Checking");
                Console.WriteLine("6. Balance of Savings");
                Console.WriteLine("7. Award Interest to Savings now");
                Console.WriteLine("8. Quit");
                input = int.Parse(Console.ReadLine());

                switch (input)
                {
                    case 1:
                        Console.WriteLine("How much would you like to withdraw from Checking?");
                        amount = float.Parse(Console.ReadLine());
                        checking.Withdrawl(amount); break;

                    case 2:
                        Console.WriteLine("How much would you like to withdraw from Savings?");
                        amount = float.Parse(Console.ReadLine());
                        savings.Withdrawl(amount); break;

                    case 3:
                        Console.WriteLine("How much would you like to deposit into Checking?");
                        amount = float.Parse(Console.ReadLine());
                        checking.Deposit(amount); break;

                    case 4:
                        Console.WriteLine("How much would you like to deposit into Savings?");
                        amount = float.Parse(Console.ReadLine());
                        savings.Deposit(amount); break;

                    case 5:
                        Console.WriteLine(checking); break;

                    case 6:
                        Console.WriteLine(savings); break;

                    case 7:
                        savings.interest_increase(); break;

                    case 8:
                        keepRunning = false; break;
                }
            }
            while (keepRunning);
        }
    }
}
