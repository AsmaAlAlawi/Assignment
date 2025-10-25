using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MakeenSalalahDay02.MakeenSenario
{
    internal class InventorySystem
    {
        private static int addIndex;

        static void Main(string[] args)
        {
/*Description:
Simulate a mini inventory system where users can:
- View available products.
- Add quantity to a product.
- Sell a product (decrease quantity).
- Check stock of a product.
Guidelines:
- Use 2 arrays:
- products[] — e.g., "Apple", "Orange", "Milk"
- quantities[] — corresponding stock numbers
- Show a menu using switch:
1 → View All Products
2 → Add Stock
3 → Sell Product
4 → Check Product Quantity
5 → Exit
- Ask for the product name when adding/selling/checking.
- Use loops and conditions to find the product in the array and update quantity.*/
            string[] product = { "Apple", "Orange", "Milk" };
            int[] quantities = { 10, 5, 15 };
            Console.WriteLine("\t\t\t Welcome to Inventory Managment System ");

            while (true)
            {
                Console.WriteLine("\n Inventory Managment Syster");

                string menu = "1- Show Products \n" +
                    " 2- Add Stock  \n " +
                    " 3- Sell Product \n " +
                    "4- Check Product Quantity \n" +
                    "5- Exit";
                Console.WriteLine(menu);
                int choice = int.Parse(Console.ReadLine());
                switch (choice)
                {
                    case 1:
                        Console.WriteLine("All Products are:");
                        for (int i = 0; i < product.Length; i++)
                        {
                            Console.WriteLine($"{product[i]}: {quantities[i]}");
                        }
                        break;
                    case 2:
                        Console.WriteLine("Enter product name to add stock (0-2):");
                        string addN = Console.ReadLine();
                        int AddIndex = Array.IndexOf(product, addN);
                        if (AddIndex == -1)
                        {
                            Console.WriteLine("Product not found.");
                            break;
                        }
                        Console.WriteLine("Enter quantity to add:");
                        int addQuantity = int.Parse(Console.ReadLine());
                        quantities[AddIndex] += addQuantity;
                        Console.WriteLine("Stock updated.");
                        break;
                    case 3:
                        Console.WriteLine("Enter product to sell:");
                        int sellN = Console.ReadLine();
                        int sellIndex = Array.IndexOf(product, sellN);
                        if (sellIndex == -1)
                        {
                            Console.WriteLine("Product not found.");
                            break;
                        }

                        Console.WriteLine("Enter quantity to sell:");
                        int sellQuantity = int.Parse(Console.ReadLine());
                        if (quantities[sellIndex] >= sellQuantity)
                        {
                            quantities[sellIndex] -= sellQuantity;
                            Console.WriteLine("Product sold.");
                        }
                        else
                        {
                            Console.WriteLine("Insufficient stock.");
                        }
                        break;
                    case 4:
                        Console.WriteLine("Enter product to check quantity):");
                        int check = Console.ReadLine();
                        Console.WriteLine($"{product[check]} quantity: {quantities[check]}");
                        break;
                    case 5:
                        Console.WriteLine("Exiting Inventory Management System.");
                        return;
                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }


            }
        }
    }
}
