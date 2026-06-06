using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_11
{
    internal class BlueRayDisk
    {
        public string title;
        public string director;
        public int year_of_release;
        public double cost;

        public BlueRayDisk(string t, string d, int yof, double c)
        {
            title = t;
            director = d;
            year_of_release = yof;
            cost = c;
        }

        public override string ToString()
        {
            return "$" + cost + " " + year_of_release + " " + title + ", " + director;
        }
    }
}
