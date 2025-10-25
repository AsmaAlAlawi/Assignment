using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MakeenSalalahDay01.MakkenProblemSolution
{
    internal class sumEven
    {
        static void Main(string[] args)
        {

            int i, sum = 0;
            for (i = 1; i <= 100; i++)
            //for (int i = 1; i <= cur; i++)
            {
                sum += i;
                i += i;
            }
            Console.WriteLine("sum even numbers is :" + sum);
            Console.Write(sum);
        }
    }
}
