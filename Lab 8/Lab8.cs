using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_8
{
    internal class Program
    {

        public static int SecondsConverter(string time)
        {
            int hours = 0;
            int minutes = 0;
            int seconds = 0;
            string[] check = time.Split(new Char[] { ':' }, 3);

            for (int i = 0; i < check.Length - 1; i++)
            {

                if (i == 0)
                {
                    if (int.Parse(check[i]) > 24)
                    {
                        throw new InvalidTimeException("Hour must be below 24");
                    }

                    else if (int.Parse(check[i]) < 0)
                    {
                        throw new InvalidTimeException("Hour must be equal or greater than 0");
                    }
                }

                else if (i == 1)
                {
                    if (int.Parse(check[i]) > 59)
                    {

                        throw new InvalidTimeException("Minutes must be less than 60");
                    }

                    else if (int.Parse(check[i]) < 0)
                    {
                        throw new InvalidTimeException("Minutes must be equal or greater than 0");
                    }
                }

                else if (i == 2)
                {
                    if (int.Parse(check[i]) > 59)
                    {
                        throw new InvalidTimeException("Seconds must be less than 60"); 
                    }

                    else if (int.Parse(check[i]) < 0)
                    {
                        throw new InvalidTimeException("Seconds must be equal or greater than 0");
                    }
                }
            }

            hours = int.Parse(check[0]);
            minutes = int.Parse(check[1]);
            seconds = int.Parse(check[2]);

            return (hours * 60 * 60) + (minutes * 60) + (seconds);
        }
        public static void TimeFormatCheck(string time) // should throw TimeFormatException when if statements are true, or there are non-number chars in the string provided 
        {
            bool ThereAreNumbers = false;
            char[] numbers = { '0', '1', '2', '3', '4', '5', '6', '7', '8', '9' };

            if (time.Length != 8) // 8 is how long the string should be according given format
            { throw new TimeFormatException("Enter a valid time 1"); }

            else if (time[2] != ':' || time[5] != ':') // characters 2 and 5 should be  a ":"
            { throw new TimeFormatException("Enter a valid time 2"); }

            else // checks to see if every character except 2 and 5 are numbers
            {
                for (int i = 0; i < time.Length - 1; i++)
                {
                    ThereAreNumbers = false;
                    if (i == 2 || i == 5)
                    { continue; }

                    else
                    for (int k = 0; k < numbers.Length -1; k++)
                    {
                        if (time[i].Equals(numbers[k]))
                        { ThereAreNumbers = true;  break; }
                    }                    
                }
                
                if (!ThereAreNumbers)
                { throw new TimeFormatException("Enter a valid time 3"); }
            }
        }
        static void Main(string[] args)
        {
            string time_1;
            string time_2;
            int time_1_converted;
            int time_2_converted;

            try
            {
                Console.WriteLine("Enter time 1 in 24hr format as follow (HH:MM:SS)");
                time_1 = Console.ReadLine();
                TimeFormatCheck(time_1);
                time_1_converted = SecondsConverter(time_1);

                Console.WriteLine("Enter time 2 in 24hr format as follow (HH:MM:SS)");
                time_2 = Console.ReadLine();
                TimeFormatCheck(time_2);
                time_2_converted = SecondsConverter(time_2);

                if (time_1_converted < time_2_converted)
                {
                    Console.WriteLine("Difference in seconds: " + (time_2_converted - time_1_converted));
                }
                else
                {
                    Console.WriteLine("Difference in seconds: " + (time_1_converted - time_2_converted));
                }
            }
            catch (Exception e)
            { Console.WriteLine(e.Message); }
        }
    }
}
