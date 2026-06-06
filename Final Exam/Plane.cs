using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Final_Exam
{
    internal class Plane
    {
        private string airline;
        private int flightNumber;
        private string[] route;
        private List<Airport> allAirPorts;

        public Plane(string a, int fn, string[] r, List<Airport> aal)
        {
            airline = a;
            flightNumber = fn;
            route = r;
            allAirPorts = aal;
        }

        public string getAirline()
        { return airline; }

        public int getFlightNum()
        { return flightNumber; }

        public void run()
        {
            do
            {
                string currentCity;
                string nextCity;
                for (int i = 0; i < route.Length - 1; i++)
                {
                    if (i == route.Length - 1)
                    {
                        currentCity = route[i];
                        nextCity = route[0];
                        Console.WriteLine("Flight " + airline + flightNumber + " is flying from " + currentCity + " to " + nextCity);

                        for (int j = 0; j < allAirPorts.Count; j++)
                        {
                            if (allAirPorts[j].getName().Equals(currentCity))
                            {
                                allAirPorts[j].depart(this);
                                Console.WriteLine(allAirPorts[j]);
                            }
                        }

                        for (int j = 0; j < allAirPorts.Count; j++)
                        {
                            if (allAirPorts[j].getName().Equals(nextCity))
                            {
                                currentCity = nextCity;
                                allAirPorts[j].arrival(this); break;
                                Console.WriteLine(allAirPorts[j]);
                            }
                        }
                    }
                    else
                    {
                        currentCity = route[i];
                        nextCity = route[i + 1];
                        Console.WriteLine("Flight " + airline + flightNumber + " is flying from " + currentCity + " to " + nextCity);

                        for (int j = 0; j < allAirPorts.Count; j++)
                        {
                            if (allAirPorts[j].getName().Equals(currentCity))
                            {
                                allAirPorts[j].depart(this);
                                Console.WriteLine(allAirPorts[j]);
                            }
                        }

                        for (int j = 0; j < allAirPorts.Count; j++)
                        {
                            if (allAirPorts[j].getName().Equals(nextCity))
                            {
                                currentCity = nextCity;
                                allAirPorts[j].arrival(this); break;
                                Console.WriteLine(allAirPorts[j]);
                            }
                        }
                    }
                }
                Thread.Sleep(2000);
            }
            while (true);
        }
    }
}
