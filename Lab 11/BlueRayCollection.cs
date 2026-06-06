using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_11
{
    internal class BlueRayCollection
    {
        private Node head = null;

        public void add(string t, string d, int yof, double c)
        {
            Node newNode = new Node();
            newNode.setDisk(t, d, yof, c);

            if (head == null)
            {
                head = newNode;
            }

            else
            {
                Node Temp = head;
                bool keepRunning = true;
                do
                {
                    if (Temp.Next == null)
                    {
                        Temp.Next = newNode;
                        keepRunning = false;
                    }

                    else
                    {
                        Temp = Temp.Next;
                    }
                }
                while (keepRunning);
            }
        }

        public void show_all()
        {
            if (head == null)
            { Console.WriteLine("There are no disks in collection.\n"); }

            else
            {
                bool keepRunning = true;
                Node temp = head;
                do
                {
                    Console.WriteLine(temp.getDisk());

                    if (temp.Next == null)
                    {
                        keepRunning = false;
                        Console.WriteLine();
                    }

                    else
                    {
                        temp = temp.Next;
                    }
                }
                while (keepRunning);
            }

        }
    }
}
