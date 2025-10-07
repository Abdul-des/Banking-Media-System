using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APDPA2
{
    internal class BankAccountFactory
    {
        public BankAccount getAccount(string accountType, string accNum, string name, double balance)
        {
            BankAccount newAcc = null;

            switch(accountType)
            {
                case "Current":
                    newAcc = new Current(accNum, name, balance);
                    break;
                case "Savings":
                    newAcc = new Savings(accNum, name, balance);
                    break;
            }

            return newAcc;
        }//getAccount



    }//class
}//NS
