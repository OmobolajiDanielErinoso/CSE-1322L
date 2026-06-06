using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final_Exam
{
    internal class Book : Media
    {
       private string publisher;

        public Book() : base()
        {
            publisher = "Unknown Publisher";
        }

        public Book(string t, string c, string p)
        {
            setTitle(t);
            setCreator(c);
            publisher = p;
        }

        public string getPublisher()
        { return publisher; }
    }
}
