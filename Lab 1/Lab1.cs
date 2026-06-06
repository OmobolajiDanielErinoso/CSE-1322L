using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab1
{
    internal class Lab1
    {
        public static void Print2D(char[,] array)
        {
            for (int i = 0; i < 4; i++)
            {
                for (int k = 0; k < 13; k++)
                {
                    Console.Write(array[i, k]);
                }
                Console.WriteLine();
            }
        }

        public static char[,] make_foward()
        {
            char[,] pixel = new char[4, 13];
            pixel[0, 0] = ' ';
            pixel[0, 1] = ' ';
            pixel[0, 2] = '_';
            pixel[0, 3] = '_';
            pixel[0, 4] = '_';
            pixel[0, 5] = '_';
            pixel[0, 6] = '_';
            pixel[0, 7] = '_';
            pixel[0, 8] = ' ';
            pixel[0, 9] = ' ';
            pixel[0, 10] = ' ';
            pixel[0, 11] = ' ';
            pixel[0, 12] = ' ';
            pixel[1, 0] = ' ';
            pixel[1, 1] = '/';
            pixel[1, 2] = '|';
            pixel[1, 3] = '_';
            pixel[1, 4] = '|';
            pixel[1, 5] = '|';
            pixel[1, 6] = '_';
            pixel[1, 7] = '\\';
            pixel[1, 8] = '\'';
            pixel[1, 9] = '.';
            pixel[1, 10] = '_';
            pixel[1, 11] = '_';
            pixel[1, 12] = ' ';
            pixel[2, 0] = '(';
            pixel[2, 1] = ' ';
            pixel[2, 2] = ' ';
            pixel[2, 3] = ' ';
            pixel[2, 4] = '_';
            pixel[2, 5] = ' ';
            pixel[2, 6] = ' ';
            pixel[2, 7] = ' ';
            pixel[2, 8] = ' ';
            pixel[2, 9] = '_';
            pixel[2, 10] = ' ';
            pixel[2, 11] = '_';
            pixel[2, 12] = '\\';
            pixel[3, 0] = '=';
            pixel[3, 1] = '\'';
            pixel[3, 2] = '-';
            pixel[3, 3] = '(';
            pixel[3, 4] = '_';
            pixel[3, 5] = ')';
            pixel[3, 6] = '-';
            pixel[3, 7] = '-';
            pixel[3, 8] = '(';
            pixel[3, 9] = '_';
            pixel[3, 10] = ')';
            pixel[3, 11] = '-';
            pixel[3, 12] = '\'';
            return pixel;
        }

        public static char[,] make_mirror(char[,] original, int r, int c)
        {
            char[,] mirror = new char[r, c]; // assigns cars to mirror in reverse

            for (int i = 0; i < 4; i++)
            {
                c = 12;
                for (int k = 0; k < 13; k++)
                {
                    switch (original[i, c])
                    {
                        case '(':
                            mirror[i, k] = ')'; break;

                        case ')':
                            mirror[i, k] = '('; break;

                        case '/':
                            mirror[i, k] = '\\'; break;

                        case '\\':
                            mirror[i, k] = '/'; break;

                        default:
                            mirror[i, k] = original[i, c]; break;

                    }// end of switch 
                    c--;

                } // end of inner for loop
            } // end of outer for loop
            return mirror;
        }


        public static void Main(string[] args)
        {
            char[,] cars = new char[4, 13];
            cars = make_foward();
            Print2D(cars);

            char[,] mirror = new char[4, 13];
            mirror = make_mirror(cars, 4, 13);
            Print2D(mirror);

            for (int i = 0; i < 4; i++)
            {
                for (int k = 0; k < 26; k++)
                {
                    if (k < 13)
                    {
                        Console.Write(cars[i,k]);
                    }
                    else
                    {
                        Console.Write(mirror[i, k - 13]);
                    }
                }
                Console.WriteLine();
            }

            //////////////////////////////////////
        }
    }
}
