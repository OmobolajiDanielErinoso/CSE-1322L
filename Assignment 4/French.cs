using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_4
{
    internal class French : Language
    {
        public override string make_guess()
        {
            return "Devinez un nombre";
        }

        public override string too_low()
        {
            return "Trop bas";
        }

        public override string too_high()
        {
            return "Trop haut";
        }

        public override string correct()
        {
            return "Correct";
        }
    }
}
