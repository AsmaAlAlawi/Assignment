using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MakeenSalalahDay02.MakkenProblemSolution
{
    internal class Fibonacci
    {
        static void Main()
        {
            int number = 15;
            int a = 0, b = 1;

            Console.WriteLine("First 15 Fibonacci numbers:");
            Console.Write(a + " " + b + " ");

            for (int i = 3; i <= number; i++)
            {
                int next = a + b;
                Console.Write(next + " ");
                a = b;
                b = next;
            }

            Console.WriteLine();
        }
    
}
}
