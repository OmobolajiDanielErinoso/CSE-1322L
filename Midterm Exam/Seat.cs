using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Midterm
{
    abstract internal class Seat
    {
        private int Cost;
        private bool isAvailable;
        private string passengerName;

        public Seat()
        {
            Cost = 15;
            isAvailable = true;
            passengerName = "Empty";
        }

        public Seat(int c, bool avail, string pN)
        {
            Cost = c;
            isAvailable = avail;
            passengerName = pN;
        }

        public void occupy(string pN)
        {
            passengerName = pN;
            isAvailable = false;
        }

        public int getCost()
        { return Cost; }

        public void setCost(int c)
        {
            Cost = c;
        }

        public bool getAvail()
        { return isAvailable; }

        public string getPassengerName()
        { return passengerName; }
    }
}
