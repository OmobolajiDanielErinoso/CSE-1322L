using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final_Exam
{
    internal abstract class Media
    {
        private string title;
        private string creator;

        public Media()
        {
            title = "Unknown Title";
            creator = "Unknown Creator";

        }

        public void setTitle(string t)
        { title = t; }

        public void setCreator(string c)
        { creator = c; }

        public string getTitle() 
        { return title; }
        public string getCreator()
        { return creator; }
    }
}
