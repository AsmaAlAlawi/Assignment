using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MakeenSalalahDay01.MakkenProblemSolution
{
    internal class Vowel
    {
        static void Main(string[] args)
        {
            int vow, l, i;
            vow = 0;
            Console.WriteLine("Enter your worlds");
            string inputString = Console.ReadLine();
            int Count = CountVowels(inputString);
            Console.WriteLine($"Number of vowels: {Count}");
            }

            static int CountVowels(string str)
            {
                int count = 0;
                string vowels = "aeiouAEIOU";

                foreach (char c in str)
                {
                    if (vowels.Contains(c))
                    {
                        count++;
                    }
                }

                return count;
            }
        }
    }
    