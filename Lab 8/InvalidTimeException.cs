using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_8
{
    internal class InvalidTimeException : Exception
    {
        public InvalidTimeException()
        { }

        public InvalidTimeException(string message) : base(message)
        { }
    }
}
