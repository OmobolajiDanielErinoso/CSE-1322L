using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_11
{
    internal class Node
    {
        private BlueRayDisk disk;
        public Node Next;

        public void setDisk(string t, string d, int yof, double c)
        {
            disk = new BlueRayDisk(t, d, yof, c);
        }

        public BlueRayDisk getDisk()
        { return disk; }
    }
}
