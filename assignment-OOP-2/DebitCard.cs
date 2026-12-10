using System;
using System.Collections.Generic;
using System.Text;

namespace assignment_OOP_2
{
    public class DebitCard : PaymentMethod
    {
        public DebitCard(decimal balance) : base(balance)
        {
        }
    }
}
