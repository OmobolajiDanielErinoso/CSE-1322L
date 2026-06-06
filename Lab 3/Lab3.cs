using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3
{
    internal class Lab3
    {
        static void Main(string[] args)
        {
            int Choice; // to be used only in menu selection
            int IntInput;
            String string_input;
            Quiz new_quiz = new Quiz();

            do
            {
                Console.WriteLine("1. Add a question to the quiz");
                Console.WriteLine("2. Remove a question from the quiz");
                Console.WriteLine("3. Modify a question in the quiz");
                Console.WriteLine("4. Take the quiz");
                Console.WriteLine("5. Quiz");
                Choice = int.Parse(Console.ReadLine());

                switch (Choice)
                {
                    case 1:
                        new_quiz.add_question(); break;

                    case 2:
                        new_quiz.remove_question(); break;

                    case 3:
                        new_quiz.modify_question(); break;

                    case 4:
                        new_quiz.give_quiz(); break;
                }
            }
            while (Choice != 5);
        }
    }
}
