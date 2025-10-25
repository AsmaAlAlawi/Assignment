using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MakeenSalalahDay01.MakkenProblemSolution
{
    internal class Prime
    {
        public static void Main(string[] args)

        {

            int number = 0;

            Console.Write("Enter a number to check if prime or not :");

            if (number <= 1)
                if (number == 2)
              
                    if (number % 2 == 0)
                  
                    {
                        Console.WriteLine($" Number is not prime");

                    }
                    else
                    {
                        Console.WriteLine($"Number is Prime");

                    }
        }
    }
}
