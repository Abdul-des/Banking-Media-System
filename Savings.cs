using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APDPA2
{
    internal class Savings : BankAccount
    {
        public Savings(string accNum, string name, double balance)
            : base(accNum, name, balance)
        {

        }

        public string whoAmI()
        {
            return "savings account for " + getName();
        }

    }
}
