using OOPAssig.Moudel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPAssig
{
    internal class ECommerceOrderSystem
    {
        static void Main(string[] args)
        {

            Product product1 = new Product();
            Console.WriteLine($"Product 1 (Default): {product1.Name}, {product1.Price:C}, {product1.Quantity}");
            // Product product1 = new Product("Refrigerator", 1200.50m, 10);
            Product product2 = new Product("Washing Machine", 800.75m, 5);
        }
    }
}
