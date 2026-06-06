using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_8
{
    internal class TimeFormatException : Exception
    {
        public TimeFormatException() { }

        public TimeFormatException(string message) : base(message)
        { }
    }
}
