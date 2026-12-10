using System;
using System.Collections.Generic;
using System.Text;

namespace assignment_OOP_2
{
    #region CreditCard

    public class CreditCard : PaymentMethod
    {
        public decimal CreditLimit { get; }

        public CreditCard(decimal balance, decimal creditLimit)
            : base(balance)
        {
            CreditLimit = creditLimit;
        }

        public override bool Charge(decimal amount)
        {
            if (Balance - amount < -CreditLimit)
                return false;

            Balance -= amount;
            return true;
        }
    }

    #endregion
}
