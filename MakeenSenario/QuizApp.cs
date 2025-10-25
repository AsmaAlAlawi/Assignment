using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MakeenSalalahDay02.MakeenSenario
{
    internal class QuizApp
    {
        //private static object correctAnswers;
        //private static int score;

        static void Main(string[] args)
        {

            string[] Quiz = new string[5];
            int Questions = 5;
            int UserScore;

            Console.WriteLine("Welcome test your knodwledge ");
            Console.WriteLine("");
            string multiple = "1/Which of the following keyword is used for including the namespaces in the program in C#? \n" +
                "2/Which of the following converts a type to a Boolean value, where possible in C#? \n " +
            "3/Which of the following converts a type to a small floating point number in C#? \n" +
            "4/ Which of the following converts a type to an unsigned big type in C#?\n " +
            "5/Which of the following method copies the reference to the memory location of an argument into the formal parameter?\n";
            Console.WriteLine(multiple);

            string[] option = new string[] {
                                         "A - imports", "B - using", "C - exports", "D - None of the above.",
                                         "A - ToBoolean", "B - ToSingle", "C - ToChar", "D - ToDateTime",
                                         "A - ToInt64", "B - ToSbyte", "C - ToSingle", "D - ToInt32",
                                         "A - ToType", "B - ToUInt16", "C - ToUInt32", "D - ToUInt64",
                                         "A - Value parameters", "B - Reference parameters", "C - Output parameters", "D - None of the above."
        };
            char[] correctAnswers = { 'B', 'A', 'C', 'D', 'B' };
                
            int score = 0;

            for (int i= 0; i<Questions; i++)
            {
                Console.WriteLine($"Question {i+1}:{multiple[i]}");

                for (int j = 0; j <= 5; j++)

                {
                    Console.WriteLine(option[i, j]);
                }
                Console.Write("Enter your answer (A, B, C, or D): ");
                string userInput= Console.ReadLine().ToUpper();

                while (userInput != "A" && userInput != "B" && userInput != "C" && userInput != "D")
                {
                    Console.Write("Invalid input. Please enter A, B, C, D: ");
                    userInput = Console.ReadLine().ToUpper();
                }
                if (userInput[0] == correctAnswers[i])
            {
                    Console.WriteLine("Correct!");
                    score++;
                }
            else
                {
                    Console.WriteLine($"Incorrect! The correct answer was {correctAnswers[i]}.");
                }
            }
            switch (score)
            {
                case 1:

                    for (int i = 0; i <= 5; i++)
                    {
                        for (int j = 0; j <= 5; j++)
                        {
                            Console.WriteLine("Excellent!");
                        }
                    }
                            break;
                case 2:
                    Console.WriteLine("Good!");
                    break;
                default:
                    Console.WriteLine("Try again!");
                    break;
            }
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }

    }
}