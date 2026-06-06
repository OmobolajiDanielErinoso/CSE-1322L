using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;

namespace Lab_10
{
    internal class Baby
    {
        private int time;
        private string name;

        public Baby()
        {
            name = "";
        }
        public Baby(string n)
        {
            Random rand = new Random();
            name = n;
            time = rand.Next(5000);
            rand.Next(5000);
        }

        public void Run()
        {
            try
            {
                Console.WriteLine("My name is " + name + " I am going to sleep for " + time + "ms");
                Thread.Sleep(time);
                Console.WriteLine("My name is " + name + ", I am awake, feed me!!! ");
            }
            catch (ThreadInterruptedException e) { }
        }


    }
}
