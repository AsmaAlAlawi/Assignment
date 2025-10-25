using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MakeenSalalahDay01.MakkenProblemSolution
{
    internal class Sort
    {
        static void Main(string[] args)
        {
            int[] arr = { 5, 1, 8, 9 };
            Array.Sort(arr);
            foreach (int i in arr)
            {
                Console.WriteLine(i);
            }
        }
    }
}
