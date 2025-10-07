using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APDPA2
{
     public class BankAccount : IAccount
     {
        private string accNum, name;
        private double balance;
        BankAccount ba1;
        public double getBalance()
        {
            return balance;
        }

        public BankAccount(string accNum, string name, double balance)
        {
            this.accNum = accNum;
            this.name = name;
            this.balance = balance;
        }

        public string getName()
        {
            return name;
        }

        public void deposit(double money)
        {
         if (money>0)
              balance = balance + money;
            
            
        }

        public bool withdraw(double money)
        {
            if (money > balance)
            {
                return false;
            }
            else
            {
                balance = balance - money;
                return true;
            }
        }//withdraw

        public bool transfer(double money, IAccount obj)
        {
            if (withdraw(money))
            {
                obj.deposit(money);
                return true;
            }
            else
            {
                return false;
            }
        }//transfer

        //deposit
        //withdraw
        //statement
        //transfer


     }
}
