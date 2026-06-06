using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Midterm
{
    internal class EconomySeat : Seat
    {
        private string color;

        public EconomySeat() : base()
        {
            color = "red";
            setCost(10);
        }

    }
}
