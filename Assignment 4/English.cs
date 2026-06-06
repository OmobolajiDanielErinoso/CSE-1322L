using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_4
{
    internal class English : Language
    {
        public override string make_guess()
        {
            return "Guess a number";
        }

        public override string too_low()
        {
            return "Too Low";
        }

        public override string too_high()
        {
            return "Too High";
        }

        public override string correct()
        {
            return "Correct";
        }
    }
}
