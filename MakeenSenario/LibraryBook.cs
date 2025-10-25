using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MakeenSalalahDay02.MakeenSenario
{
    internal class LibraryBook
    {
        static void Main(string[] args)
        {
            Console.WriteLine("\t\t\t Welcome to Makeen Library ");

            string[] books = { "Books available in the library:",
            "1/On the Origin of Species.\n", "2/On the Origin of Species\n",
                 "3/The Catcher In The Rye.\n", "4/The Bible.\n"};
            bool[] isBisBorrowed = new bool[4];
            int totalBooks = 4;

            do
            {
                Console.WriteLine("\t\t\t Welcome to Makeen Library ");

                Console.WriteLine("Enter number to Borrow a book");
                string userInput = Console.ReadLine();
                if (int.TryParse(userInput, out int bookNumber))
                {
                    if (bookNumber >= 1 && bookNumber <= totalBooks)
                    {
                        if (!isBisBorrowed[bookNumber - 1])
                        {
                            isBisBorrowed[bookNumber - 1] = true;
                            Console.WriteLine($"You have borrowed: {books[bookNumber]}");
                        }
                        else
                        {
                            Console.WriteLine("Sorry, this book is already borrowed.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Invalid book number. Please try again.");
                    }
                }
                else
                {
                    Console.WriteLine("Invalid input. Please enter a valid book number.");
                }
            } while (true);

            string books = "1/On the Origin of Species." + "2/The Catcher In The Rye." + "3/The Bible.";
            }
            
        }
    }
}
