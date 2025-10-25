using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MakeenSalalahDay01.MakkenProblemSolution
{
    internal class Powers2
    {
        static void Main(string[] args)
        {
            Console.WriteLine("First 10 powers of 2 are:");

            for (int i = 0; i < 10; i++)
            {

                double powers2 = Math.Pow(2, i);
                Console.WriteLine($"{powers2}");
            }
        }
    }
}
