using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Midterm
{
    internal class PremiumSeat : Seat, IReclinable
    {
        private string color;

        public PremiumSeat() :base()
        {
            color = "green";
            setCost(35);
        }

        public void recline()
        {
            Console.WriteLine("I'm reclining");
        }
    }
}
