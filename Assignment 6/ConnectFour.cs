using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_6
{
    internal class ConnectFour
    {
        private char[,] board = new char[6,7];
        private string hasTurn;
        private char token;

        public ConnectFour()
        {
            for (int i = 0; i < 6; i++)
            {
                for(int j = 0; j < 7; j++)
                {
                    board[i,j] = ' ';
                }
            }

            hasTurn = "Red";
            token = 'R';
        }

        private void nextTurn()
        {
            if (hasTurn.Equals("Red"))
            {
                hasTurn = "Yellow";
                token = 'Y';
            }
            
            else if (hasTurn.Equals("Yellow"))
            {
                hasTurn = "Red";
                token = 'R';

            }
        }

        public int nextAvailablePosition(int column)
        {
            for (int i = 5; i >= 0; i--)
            {
                if (board[i, column] == ' ')
                { return i; }
            }
            return -1;
        }

        public void dropPiece(int column, char token)
        {
            try
            {
                if (nextAvailablePosition(column) == -1)
                {
                    throw new ColumnFullException("This column is full");
                }
                else
                {
                    board[nextAvailablePosition(column), column] = token;
                    nextTurn();
                }
            }
            catch (ColumnFullException e)
            { Console.WriteLine(e.Message); }
        }

        public override string ToString()
        {
            String to_return = "  0   1   2   3   4   5   6";


            for (int i = 0; i < 6; i++)
            {
                to_return += "\n-----------------------------\n";
                to_return += "| ";
                for (int j = 0; j < 7; j++)
                {
                    to_return += board[i, j] + " | ";
                }
            }
            to_return += "\n-----------------------------\n";
            return to_return;
        }

        public void saveGame()
        {
            string fileName;
            Console.WriteLine("Enter a file name");
            fileName = Console.ReadLine();
            fileName += ".txt";
            try
            {
                StreamWriter sw = new StreamWriter(fileName);

                for (int i = 0; i < 6; i++)
                {
                    for (int j = 0; j < 7; j++)
                    {
                        sw.Write(board[i, j] + ",");
                    }
                    sw.WriteLine();
                }
                sw.Flush();
                sw.Close();
            }
            catch (IOException e) { Console.WriteLine(e.Message); }

        }

        public void loadGame()
        {
            string fileName;
            string miscString;
            Console.WriteLine("Enter a file name");
            fileName = Console.ReadLine();
            fileName += ".txt";
            try
            {
                StreamReader sr = new StreamReader(fileName);

                for (int i = 0; i < 6; i++)
                {
                    miscString = sr.ReadLine();
                    string[] array = miscString.Split(',');

                    for (int j = 0; j < 7; j++)
                    {
                        board[i, j] = char.Parse(array[j]);
                    }
                }
                sr.Close();
            }
            catch (Exception e) { Console.WriteLine(e.Message);} // shouldn't generate ArrayOutOfBoundsException unless bad programming
        }

        public string CurrentTurn()
        {
            return hasTurn;
        }
        
        public char getToken()
        { return token; }

    }
}
