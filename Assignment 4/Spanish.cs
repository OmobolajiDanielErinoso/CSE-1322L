using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_4
{
    internal class Spanish : Language
    {
        public override string make_guess()
        {
            return "Adivina un numero";
        }

        public override string too_low()
        {
            return "Demasiado bajo";
        }

        public override string too_high()
        {
            return "Demasiado alto";
        }

        public override string correct()
        {
            return "Correcto";
        }
    }
}
