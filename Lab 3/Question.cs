using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3
{
    internal class Question
    {
       private string question_text;
       private string question_answer;
       private int difficulty;

        public Question(string text_input, string answer_input, int diff_input)
        {
            question_text = text_input;
            question_answer = answer_input;
            difficulty = diff_input;
        }

        public string getText()
        {
            return question_text;
        }

        public string getAnswer()
        {
            return question_answer;
        }
        public int getDiff()
        {
            return difficulty;
        }

        public void setDifficulty(int diff_input)
        {
            difficulty = diff_input;
        }

        public void setText(string text_input)
        {
            question_text = text_input;
        }

        public void setAnswer(string answer_input)
        {
            question_answer = answer_input;
        }
        ////////////////////////
    }
}
