using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace MakeenSalalahDay01.MakkenSenario
{
    internal class parking
    {
        public static void Main(string[] args)
        {
            /*Description:
            Simulate a parking lot system with a limited number of slots.
            Guidelines:
            - Use an array slots[] of size 10 to store car license numbers.
            - Menu:
            1 → Park a Car
            2 → Remove a Car
            3 → View All Slots
            4 → Search for a Car
            5 → Exit
            - Prevent duplicate entries.
            - Validate empty or full slots.
            - Use loops to add/remove/search slots.*/

            string[,] slot = new string[3, 3];
            int TotalBarking = 10;
            int userInput;
            Console.WriteLine("\t \t \t\t * Welcome to the parking Lot system *");


            Console.WriteLine("Please enter your car data :");
            string Menu = "1. Show all solt: \n" +
                            "2. Enter your number park: \n" +
                            "3. Search empte barking \n" +
                            "4. Remove a car: \n" +
                            "5. Exit";
            Console.WriteLine(Menu);
            //string parkNo = Console.ReadLine();
            int leftBarking, rightBarking;

            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    slot[i, j] = $"Available{i + 1},{j + 1}";
                }
                do
                {
                    userInput = int.Parse(Console.ReadLine());
                    switch (userInput)
                    {
                        case 1:
                            for (int i = 0; i < 3; i++)
                            {
                                for (int j = 0; j < 3; j++)
                                {
                                    Console.Write($"{slot[i, j]}");
                                }
                                Console.WriteLine();
                            }
                            break;

                        case 2:
                            // Console.WriteLine("\t \t \t\t * Welcome to the parking Slot system *");
                            Console.WriteLine("Please fill the form to :");
                            Console.Write("Enter your car license: ");
                            Console.WriteLine("Enter number barking: ");
                            leftBarking = int.Parse(Console.ReadLine());
                            rightBarking = int.Parse(Console.ReadLine());
                            string carLicense = Console.ReadLine();
                            slot[leftBarking - 1, rightBarking - 1] = "Empty";
                            TotalBarking--;
                            for (int i = 0; i < 3; i++)
                            {
                                for (int j = 0; j < 3; j++)
                                {
                                    Console.Write($"{slot[i, j]}");
                                }
                                Console.WriteLine();
                            }
                            break;
                        case 3:
                            Console.WriteLine("Please fill the form to :");
                            Console.Write("Enter number parking to delete it: ");
                            Console.WriteLine("Enter number barking: ");
                            leftBarking = int.Parse(Console.ReadLine());
                            rightBarking = int.Parse(Console.ReadLine());
                            //string carLicense = Console.ReadLine();
                            slot[leftBarking - 1, rightBarking - 1] = $"Available({leftBarking},{rightBarking})";
                            TotalBarking--;
                            for (int i = 0; i < 3; i++)
                            {
                                for (int j = 0; j < 3; j++)
                                {
                                    Console.Write($"{slot[i, j]}");
                                }
                                Console.WriteLine();
                            }
                            break;
                        case 4:
                            Console.WriteLine($"Number of all parking now is{TotalBarking}:");
                            break;
                        //Console.WriteLine("Exiting the system. Thank you!");
                        //return;
                        default:
                            if (userInput != 10)

                                Console.WriteLine("Invalid option. Please select a valid option from the menu.");
                            break;

                    }
                }

                    }
        
            }    
        }
    } 
}