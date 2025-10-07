using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Threading.Tasks;

namespace APDPA2
{
    internal class Current : BankAccount 
    {

        public Current (string accNum, string name, double balance) 
            : base(accNum, name, balance)
        {

        }

        public string whoAmI()
        {
            return "current account for " + getName();
        }

    }
}
