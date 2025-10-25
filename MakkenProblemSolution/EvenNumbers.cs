using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MakeenSalalahDay01.MakkenProblemSolution
{
    internal class EvenNumbers
    {
         static void Main(string[] args)
        {
            
            Console.WriteLine("First 10 even numbers are:");

            for (int i = 0; i <= 10; i++)
            {
                if (i % 2 == 0)
                {
                    Console.WriteLine(i);
                }
              
            }
        }
    }
}
