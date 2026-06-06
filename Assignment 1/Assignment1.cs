using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment1
{
    internal class Assignment1
    {
        public static void FinalMoneyStatus(Notes tw, Notes t, Notes f, Notes o, Coins q, Coins d, Coins n, Coins p)
        {
            float total_w = q.getTotalWeight() + d.getTotalWeight() + n.getTotalWeight() + p.getTotalWeight();
            float total_val = tw.getTotalValue() + t.getTotalValue() + f.getTotalValue() + o.getTotalValue() + q.getTotalValue() + d.getTotalValue() + n.getTotalValue() + p.getTotalValue();
            Console.WriteLine("I have $" + total_val + " left, it's total weight is " + total_w + "oz");
        }

        public static void MoneyStatus(Notes tw, Notes t, Notes f, Notes o, Coins q, Coins d, Coins n, Coins p)
        {
            float total_w = q.getTotalWeight() + d.getTotalWeight() + n.getTotalWeight() + p.getTotalWeight();
            float total_val = tw.getTotalValue() + t.getTotalValue() + f.getTotalValue() + o.getTotalValue() + q.getTotalValue() + d.getTotalValue() + n.getTotalValue() + p.getTotalValue();
            Console.WriteLine("Total Money is $" + total_val + " total weight is " + total_w + "oz");
        }

        static void Main(string[] args)
        {
            bool keepRunning = true;
            float input_f;

            Notes twenties = new Notes(20);
            Notes tens = new Notes(10);
            Notes fives = new Notes(5);
            Notes ones = new Notes(1);

            Coins quarters = new Coins(0.25f, 0.2f);
            Coins dimes = new Coins(0.10f, 0.08f);
            Coins nickels = new Coins(0.05f, 0.176f);
            Coins pennies = new Coins(0.01f, 0.088f);
  
            dimes.increaseQuantity(41);
            nickels.increaseQuantity(17);
            pennies.increaseQuantity(132);

            ones.increaseQuantity(33);
            fives.increaseQuantity(12);
            tens.increaseQuantity(2);
            twenties.increaseQuantity(5);

            Console.WriteLine(twenties.ToString());
            Console.WriteLine(tens.ToString());
            Console.WriteLine(fives.ToString());
            Console.WriteLine(ones.ToString());

            Console.WriteLine(quarters.ToString());
            Console.WriteLine(dimes.ToString());
            Console.WriteLine(nickels.ToString());
            Console.WriteLine(pennies.ToString());
            MoneyStatus(twenties,tens,fives,ones,quarters,dimes,nickels,pennies);

            Console.WriteLine("How much do you need?");
            input_f = float.Parse(Console.ReadLine());

            do
            {
                if (input_f >= 20 && twenties.getQuantityOnHand() > 0)
                {
                    input_f -= twenties.getDenomination(); twenties.decreaseQuantity(1);
                    Console.WriteLine("Give them a $20 note");
                }

                else if (input_f >= 10 && tens.getQuantityOnHand() > 0)
                {
                    input_f -= tens.getDenomination(); tens.decreaseQuantity(1);
                    Console.WriteLine("Give them a $10 note");
                }

                else if (input_f >= 5 && fives.getQuantityOnHand() > 0)
                {
                    input_f -= fives.getDenomination(); fives.decreaseQuantity(1);
                    Console.WriteLine("Give them a $5 note");
                }

                else if (input_f >= 1 && ones.getQuantityOnHand() > 0)
                {
                    input_f -= ones.getDenomination(); ones.decreaseQuantity(1);
                    Console.WriteLine("Give them a $1 note");
                }

                else if (input_f >= .25 && quarters.getQuantityOnHand() > 0)
                {
                    input_f -= quarters.getDenomination(); quarters.decreaseQuantity(1);
                    Console.WriteLine("Give them a quarter" );
                }

                else if (input_f >= .10 && dimes.getQuantityOnHand() > 0)
                {
                    input_f -= dimes.getDenomination(); dimes.decreaseQuantity(1);
                    Console.WriteLine("Give them a dime");
                }

                else if (input_f >= .05 && nickels.getQuantityOnHand() > 0)
                {
                    input_f -= nickels.getDenomination(); nickels.decreaseQuantity(1);
                    Console.WriteLine("Give them a nickel");
                }

                else if (input_f >= .01 && pennies.getQuantityOnHand() > 0)
                {
                    input_f -= pennies.getDenomination(); pennies.decreaseQuantity(1);
                    Console.WriteLine("Give them a penny");
                }

                else
                {
                    keepRunning = false;
                }
            }
            while (keepRunning);

            if(input_f >= 0.001)
            {
                Console.WriteLine("I don't have enough money. I still owe you $" + input_f.ToString("F2"));
                FinalMoneyStatus(twenties, tens, fives, ones, quarters, dimes, nickels, pennies);
            }
            
            else
            {
                FinalMoneyStatus(twenties, tens, fives, ones, quarters, dimes, nickels, pennies);
            }

            /////////////////////
        }
    }
}
