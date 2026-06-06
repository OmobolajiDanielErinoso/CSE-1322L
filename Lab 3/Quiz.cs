using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3
{
    internal class Quiz
    {
        private List<Question> questions_list = new List<Question>();

        public void add_question()
        {
            string new_text;
            string new_answer;
            int new_diff;

            Console.WriteLine("What is the question Text?");
            new_text = Console.ReadLine();
            Console.WriteLine("What is the answer?");
            new_answer = Console.ReadLine();
            Console.WriteLine("How Difficult (1-3)?");
            new_diff = int.Parse(Console.ReadLine());

            Question quizQuestion;
            questions_list.Add(quizQuestion = new Question(new_text, new_answer, new_diff));
        }

        public void remove_question()
        {
            int i = 0;
            Console.WriteLine("Choose the question to remove?");
            foreach (Question item in questions_list)
            {
                Console.WriteLine(i++ + ". " + item.getText());
            }
            i = int.Parse(Console.ReadLine());

            questions_list.RemoveAt(i);
        }

        public void modify_question()
        {
            string new_text;
            string new_answer;
            int new_diff;

            int i = 0;
            Console.WriteLine("Choose the question to modify?");
            foreach (Question item in questions_list)
            {
                Console.WriteLine(i++ + ". " + item.getText());
            }
            i = int.Parse(Console.ReadLine());
            questions_list.RemoveAt(i);


            Console.WriteLine("What is the question Text?");
            new_text = Console.ReadLine();
            Console.WriteLine("What is the answer?");
            new_answer = Console.ReadLine();
            Console.WriteLine("How Difficult (1-3)?");
            new_diff = int.Parse(Console.ReadLine());
            Question quizQuestion;
            questions_list.Add(quizQuestion = new Question(new_text, new_answer, new_diff));

        }

        public void give_quiz()
        {
            string answer_input;
            int points = 0;
            for (int i = 0; i < questions_list.Count; i++)
            {
                Console.WriteLine(questions_list[i].getText());
                answer_input = Console.ReadLine();

                if (answer_input.Equals(questions_list[i].getAnswer()))
                {
                    Console.WriteLine("Correct");
                    points++;
                }
                else
                {
                    Console.WriteLine("Incorrect");
                }
            }
            Console.WriteLine("You got " + points + " out of " + questions_list.Count);
        }
        ///////////////////
    }
}
