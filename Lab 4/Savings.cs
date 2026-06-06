using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_4
{
    internal class Savings : Account
    {
        private int deposit_number = 0;
        private float interest_rate = 0;
        
        public Savings() : base()
        {

        }

        public Savings(float amount) : base(amount)
        {

        }

        public override void Withdrawl(float amount)
        {
            base.Withdrawl(amount);
            if(get_balance() < 500)
            {
                Console.WriteLine("Charging a fee of $10 because you are below $500");
                base.Withdrawl(10);
            }
        }

        public override void Deposit(float amount)
        {
            deposit_number++;
            Console.WriteLine("This is deposit " + deposit_number + " to this account");
            base.Deposit(amount);
            if(deposit_number > 5)
            {
                Console.WriteLine("Charging a fee of $10");
                base.Withdrawl(10);
            }

        }

        public void interest_increase()
        {
            interest_rate += .015f;

            float current_bal = get_balance();
            float balance_to_be_gain = get_balance() * interest_rate;

            Console.WriteLine("Customer earned " + interest_rate*100 + " in interest");
            set_balance(current_bal + balance_to_be_gain);
        }

        public override string ToString()
        {
            return "Your balance for savings " + get_account_number() + " is " + get_balance();
        }
    }
}
