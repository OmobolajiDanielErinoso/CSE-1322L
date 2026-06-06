using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment1
{
    internal class Notes
    {
        private int quantityOnHand;
        private int denomination;

        public Notes(int d)
        { 
          denomination = d;
          quantityOnHand = 0;
        }

        public float getDenomination()
        {
            return denomination;
        }

        public float getTotalValue()
        {
            return quantityOnHand * denomination;
        }

        public void increaseQuantity(int quant)
        {
            quantityOnHand += quant;
        }

        public void decreaseQuantity(int quant)
        {
            if (quantityOnHand - quant < 0)
            {
                quantityOnHand = 0;
            }

            else
            {
                quantityOnHand -= quant;
            }
        }

        public int getQuantityOnHand()
        {
            return quantityOnHand;
        }

        public string printPretty(float amount)
        {
            return ("$" + amount.ToString("F2"));
        }

        public override string ToString()
        {
            return (printPretty(getTotalValue()) + " in " + printPretty(denomination) + " notes");
        }
    }
}
