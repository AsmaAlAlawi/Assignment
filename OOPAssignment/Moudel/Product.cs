using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPAssig.Moudel
{
    public class Product
    {
        public string Name { get; set; }
        public double Price { get; set; }
        public string Quantity { get; set; }

        public Product(string v)
        {
            Name = " ";
            Price = 0.0;
            Quantity = " ";
        }
        public Product(string name, double price, string quantity)
        {
            Name = name;
            Price = price;
            Quantity = quantity;
        }

        public Product()
        {
        }

        public override string ToString()
        {
            return $"Product Name: {Name}, Price: {Price}, Quantity: {Quantity}";
        }
    }

}
