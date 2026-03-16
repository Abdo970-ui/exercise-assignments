using System;
using System.Collections.Generic;
using System.Text;

namespace P02_SalesDatabase.P02_SalesDatabase.Models
{
    internal class Customer
    {
        public int CustomerId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public int CreditCardNumber {  get; set; }
        public int Sales { get; set; }

    }
}
