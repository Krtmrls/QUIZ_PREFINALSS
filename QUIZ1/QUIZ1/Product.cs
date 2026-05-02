using System;
using System.Collections.Generic;
using System.Text;

namespace QUIZ1
{
    public struct Product
    {
        public string Code;
        public string Description;
        public double Price;

        
        public Product(string code, string description, double price)
        {
            Code = code;
            Description = description;
            Price = price;
        }
    }
}
