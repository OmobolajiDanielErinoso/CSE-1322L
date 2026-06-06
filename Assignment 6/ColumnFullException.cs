using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_6
{
    internal class ColumnFullException : Exception
    {
        public ColumnFullException() { }
        public ColumnFullException(string message) : base(message) { }
    }
}
