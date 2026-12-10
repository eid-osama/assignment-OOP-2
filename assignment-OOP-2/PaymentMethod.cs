using System;
using System.Collections.Generic;
using System.Text;

namespace assignment_OOP_2
{
    public class PaymentMethod
    {
        public decimal Balance { get; protected set; }

        public PaymentMethod(decimal balance)
        {
            Balance = balance;
        }

        public virtual bool Charge(decimal amount)
        {
            if (amount > Balance)
                return false;

            Balance -= amount;
            return true;
        }
    }
}
