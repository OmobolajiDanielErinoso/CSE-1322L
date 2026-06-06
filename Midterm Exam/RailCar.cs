using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Midterm
{
    internal class RailCar
    {
        private int railCarID;
        private static int nextID = 5000;
        private List <Seat> seats = new List <Seat>();

        public void standardRailCar()
        {
            for ( int i = 0; i < 60; i++)
            {
                if (i < 20)
                { seats.Add(new EconomySeat()); }
                
                else
                { seats.Add(new PremiumSeat()); }
            }
        }

        public void economyRailCar()
        {
            for (int i = 0; i < 80; i++)
            {
                seats.Add(new EconomySeat()); ;
            }
        }

        public void premiumRailCar()
        {
            for(int i = 0; i < 50; i++)
            {
                seats.Add(new PremiumSeat());
            }
        }

        public RailCar()
        {
            railCarID = nextID++;
            standardRailCar();
        }

        public RailCar(string type_of_car)
        {
            railCarID = nextID++;

            if (type_of_car.Equals("Standard"))
            { standardRailCar(); }

            else if (type_of_car.Equals("Premium"))
            { premiumRailCar(); }

            else
            { economyRailCar(); }
        }

        public List<Seat> getSeats()
        { return seats; }
    }
}
