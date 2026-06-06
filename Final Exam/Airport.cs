using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final_Exam
{
    internal class Airport
    {
        private string name;
        LinkedList<Plane> airport;

        public Airport()
        {
            name = "Unknown Airport";
        }
        public Airport(string n)
        {
            name = n;
        }

        public string getName()
        { return name; }

        public void depart(Plane p)
        {
            airport.Remove(p);
        }

        public void arrival(Plane p)
        {
            airport.AddLast(p);
        }

        public override string ToString()
        {
            string s = ("Airport" + name + " currently has the following planes:");
            LinkedListNode<Plane> current = airport.First;
            while(current != null)
            {
                s += ("\n" + current.getAirline() + current.getFlightNum());
            }

            return s;
        }

    }
}
