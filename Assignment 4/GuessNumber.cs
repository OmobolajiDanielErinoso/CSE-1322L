using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_4
{
    internal class GuessNumber
    {
        public void play_game()
        {
            bool answerFound = false;
            int input;
            int answer;
            Random rand = new Random();
            answer = rand.Next(100);

            Console.WriteLine("Choose your language");
            Console.WriteLine("1. English");
            Console.WriteLine("2. Español");
            Console.WriteLine("3. Français");
            Console.WriteLine("4. 简体中文");
            input = int.Parse(Console.ReadLine());
            Language lang = new English();
            switch (input)
            {
                case 1:
                    lang = new English(); break;

                case 2:
                    lang = new Spanish(); break;

                case 3:
                    lang = new French(); break;

                case 4:
                    lang = new SimplifiedChinese(); break;
            }

            do
            {
                Console.WriteLine(lang.make_guess());
                input = int.Parse(Console.ReadLine());

                if (input < answer)
                { Console.WriteLine(lang.too_low()); }

                else if (input > answer)
                { Console.WriteLine(lang.too_high()); }

                else if (input == answer)
                {
                    Console.WriteLine(lang.correct());
                    answerFound = true;
                }
            }
            while (!answerFound);
        }
    }
}
