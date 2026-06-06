using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_6
{
    internal class Assignment6
    {
        static void Main(string[] args)
        {
            ConnectFour c4 = new ConnectFour();
            bool keepRunning = true;
            int choice;
            do
            {
                Console.WriteLine(c4);
                Console.WriteLine("Which column would " + c4.CurrentTurn() + " like to go in (7 to save, 8 to load, 9 to quit)");
                do
                {
                    choice = int.Parse(Console.ReadLine());
                    if (!(choice >= 0 && choice <= 9))
                    { Console.WriteLine("Invalid Input, try again"); }
                }
                while (!(choice >= 0 && choice <= 9));

                switch (choice)
                {
                    case 7:
                        c4.saveGame(); break;

                    case 8:
                        c4.loadGame(); break;

                    case 9:
                        keepRunning = false; break;

                    default:
                        c4.dropPiece(choice, c4.getToken()); break;
                }
            }
            while (keepRunning);
        }
    }
}
