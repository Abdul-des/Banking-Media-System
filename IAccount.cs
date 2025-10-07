using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APDPA2
{
    public interface IAccount
    {
        void deposit(double money);
        bool withdraw(double money);
    }
}
