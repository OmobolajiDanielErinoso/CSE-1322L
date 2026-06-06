using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_2
{
    internal class StockItem
    {

        private string description;
        public int nextSequence = 0;
        private float price;
        private int quantity;
        private int ID;

        public StockItem()
        {
            description = " ";
            ID = nextSequence++;
            price = 0.00f;
            quantity = 0;
        }

        public StockItem(string descrip, float price_input, int quant)
        {
            description = descrip;
            ID = nextSequence++;
            price = price_input;
            quantity = quant;
        }

        public string getDescription()
        {
            return description;
        }

        public int getID()
        {
            return ID;
        }

        public float getPrice()
        {
            return price;
        }

        public void setPrice(float newPrice)
        {
            if (newPrice < 0)
            {
                Console.WriteLine("Error, Price cannot be lower than 0.00");
            }
            else
            {
                price = newPrice;
            }
        }

        public int getQuantity()
        {
            return quantity;
        }

        public void lowerQuantity(int quant)
        {
            if (quantity - quant < 0)
            {
                Console.WriteLine("Error, Quantity cannot be less than 0");
            }

            else
            {
                quantity = quantity - quant;
            }
        }

        public void raiseQuantity(int quant)
        {
            quantity = quantity + quant;
        }

        public override string ToString()
        {
            return "Item number: " + ID + " is " + description + " has price $" + price + " we currently have " + quantity + " in stock";
        }
        ////////////////////////////
    }
}
