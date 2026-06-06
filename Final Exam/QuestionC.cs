using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Final_Exam
{
    internal class QuestionC
    {
        public static void main(string[] args) {
            List<Airport> airports = new List<Airport>();
            string[] ks101route = { "ATL", "SFO" };
            string[] ks115route = { "CTL", "IAD", "ATL" };
            airports.Add(new Airport("ATL"));
            airports.Add(new Airport("CTL"));
            airports.Add(new Airport("IAD"));
            airports.Add(new Airport("SFO"));

            Plane ks101 = (new Plane("KSU Air", 101, ks101route, airports));
            Plane ks115 = (new Plane("KSU Air", 115, ks115route, airports));

            Thread t1 = new Thread(ks101.run);
            Thread t2 = new Thread(ks115.run);
            t1.Start(); t2.Start();
        }
    }
}
