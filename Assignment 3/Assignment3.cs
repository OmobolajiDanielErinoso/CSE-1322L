using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_3
{
    internal class Assignment3
    {
        public static Pokemon spawn()
        {
            Random random = new Random();
            int level = random.Next(1, 21);
            int pokemon_selector = random.Next(0, 4);
            Pokemon container;
            
            if (pokemon_selector == 1 )
            {
                container = new Bulbasaur(level);
                Console.WriteLine("You encounter " + container);
                return container;
            }

            else if (pokemon_selector == 2 )
            {
                container = new Charmander(level);
                Console.WriteLine("You encounter " + container);
                return container;
            }
            
            else
            {
                container = new Caterpie(level);
                Console.WriteLine("You encounter " + container);
                return container;
            }

        } // end of spawn()

        public static float throwBall()
        {
            float ballMultiplier = 0;
            float berryMultiplier;
            float curveMultiplier;
            string choice;
            
            Console.WriteLine("What type of ball do you wish to use? (Poke, Great, Ultra)");
            choice = Console.ReadLine();

            switch (choice)
            {
                case "Poke":
                    ballMultiplier = 1; break;

                case "Great":
                    ballMultiplier = 1.5f; break;

                case "Ultra":
                    ballMultiplier = 2; break;
            }

            Console.WriteLine("What berry do you wish to use? (None, Razz, SilverPinap, GoldenRazz");
            choice = Console.ReadLine();

            switch (choice)
            {

                case "Razz":
                    berryMultiplier = 1.5f; break;

                case "SilverPinap":
                    berryMultiplier = 1.8f; break;

                case "GoldenRazz":
                    berryMultiplier = 2; break;

                default:
                    berryMultiplier = 1; break;
            }

            Console.WriteLine("Is this a curveball? (Yes or No)");
            choice = Console.ReadLine();

            switch(choice)
            {
                case "Yes":
                    curveMultiplier = 1.7f; break;

                default:
                    curveMultiplier = 1; break;
            }

            return ballMultiplier * curveMultiplier * berryMultiplier;
        }

        static void Main(string[] args)
        {
            Random rand = new Random();
            Pokedex myDex = new Pokedex();
            Pokemon encounter;
            bool caught = false;
            bool keepRunning = true;
            double cpm = .49985844;
            double catchProbability;
            char input;
            double probvs;

            do
            {
                encounter = spawn();

                while (!caught)
                {
                    catchProbability = 1 - Math.Pow(1 - encounter.getBaseCatchRate() / (2 * cpm), throwBall());

                    if (rand.NextDouble() < catchProbability)
                    {
                        Console.WriteLine(encounter + " Caught");
                        myDex.addToDex(encounter);
                        caught = true;
                    }
                    else
                    {
                        Console.WriteLine("Oops " + encounter + " jumped out, try again!");
                    }
                } // end of catch loop

                Console.WriteLine("Continue Catching Pokemon? (Y or N)");
                input = char.Parse(Console.ReadLine());

                if (input == 'Y')
                { caught = false; }
                
                else
                { keepRunning = false; }
            }
            while (keepRunning);

            Console.WriteLine("You have the following pokemon:");
            Console.WriteLine(myDex);

            ///////////////////////////
        }
    }
}
