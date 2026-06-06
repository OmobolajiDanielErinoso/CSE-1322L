using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Schema;

namespace Assignment_4
{
    internal class Assignment4
    {
        public static bool wordContainsLetter(string word, char ch)
        {
            return word.Contains(ch);
        }

        public static bool wordContainsString(string word, string sub_str)
        {
            return word.Contains(sub_str);
        }

        public static void guessWordWithLetters(English obj, int length, string letters)
        {
            foreach (string word in obj.words)
            {
                int points = 0;

                if (word.Length == length) // first, checks for length of "word" in English object arraylist
                {
                    
                    for (int i = 0; i < letters.Length; i++) // second, checks that "word" contains every char in "letters"
                    {
                        if(word.Contains(letters[i]))
                        {
                            points++;
                        }    
                    }

                    if (points == letters.Length) // prints it out "word" after checking length and letter requirements
                    {
                        Console.WriteLine(word);
                    }

                }

            }    

        }

        public static void guessWordWithPattern(English obj, int length, string pattern)
        {
            foreach (string word in obj.words)
            {
                if(word.Contains(pattern))
                {
                    Console.WriteLine(word);
                }
            }
        }

        static void Main(string[] args)
        {
            English obj = new English();
            int length;
            int Int_input;
            string String_input;

            Console.WriteLine("How many letters are in the word?");
            length = int.Parse(Console.ReadLine());

            Console.WriteLine("Do you want me to look for letters or a pattern? \n1. Letters \n2. Pattern");
            Int_input = int.Parse(Console.ReadLine());

            Console.WriteLine("What letters are in the word?");
            String_input = Console.ReadLine();

            switch (Int_input)
            {
                case 1:
                    Console.WriteLine("It might be any of these...");
                    guessWordWithLetters(obj, length, String_input);
                    break;

                case 2:
                    Console.WriteLine("It might be any of these...");
                    guessWordWithPattern(obj, length, String_input);
                    break;
            }
        }
    }
}
