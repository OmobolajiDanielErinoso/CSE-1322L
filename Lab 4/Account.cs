using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_4
{
    internal class Account
    {
        private int account_number;
        private float balance;
        private static int nxt_acc_number = 10001;

        public Account()
        {
            account_number = nxt_acc_number++;
            balance = 0;
        }

        public Account(float bal)
        {
            account_number = nxt_acc_number++;
            balance = bal;
        }

        public int get_account_number()
        {
            return account_number;
        }

        public float get_balance()
        {
            return balance;
        }

        public void set_balance(float new_bal)
        {
            balance = new_bal;
        }

        public virtual void Withdrawl(float amount)
        {
            balance -= amount;
        }

        public virtual void Deposit(float amount)
        {
            balance += amount;
        }
    }
}
