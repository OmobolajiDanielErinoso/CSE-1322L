using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_4
{
    internal class Checking : Account
    {
        public Checking() : base()
        {

        }

        public Checking(float amount) : base(amount)
        {
            
        }

        public override void Withdrawl(float amount)
        {
            base.Withdrawl(amount);
            if (get_balance() < 0)
            {
                Console.WriteLine("Charging an overdraft fee of $20 because account is below $0");
                base.Withdrawl(20);
            }
        }

        public override string ToString()
        {
            return "Your balance for checking " + get_account_number() + " is " + get_balance();
        }
    }
}
