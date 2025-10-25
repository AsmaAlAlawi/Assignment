using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MakeenSalalahDay01.MakkenProblemSolution
{
    internal class Reverse
    {
        static string reverseString(string rev)
        {

            char[] arr = rev.ToCharArray();
            Array.Reverse(arr);
            return new string(arr);
        }

        static void Main()
        {
            string rev = "Code Academy";
            Console.WriteLine(reverseString(rev));
        }
    }
}
