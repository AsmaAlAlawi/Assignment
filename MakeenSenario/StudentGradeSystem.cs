using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MakeenSalalahDay02.MakeenSenario
{
    internal class StudentGradeSystem
    {
        private static int percentage;

        static void Main(string[] args)
        {
            /*Description:
           Create an app to manage students and their grades.
           Guidelines:
          -Use arrays: students[], grades[]
          -Menu:
          1 → Add Student
          2 → Update Grade
          3 → View All Students and Grades
          4 → Show Average, Highest, and Lowest Grades
          5 → Exit
          - Validate that grade is between 0 and 100.
          - Use loops to search, update, and calculate stats.*/

            string[] students = { "Asma", "Ahmed", "Ali", "Abdullah" };
            double[] grades = { 85.5, 90.0, 78.5, 88.0 };
            Console.WriteLine("\t\t\t Welcome to Student Grade Management System ");
            int grade = int .Parse (Console.ReadLine());


            switch (grades)
            {
                case 1:
                    
                    Console.WriteLine("Enter student name to add:");
                    string newStudent = Console.ReadLine();
                    
                    for (int i = 0; i < students.Length; i++)
                    {
                        if (students[i] == null)
                        {
                            students[i] = newStudent;
                            Console.WriteLine($"Student {newStudent} added.");
                            break;
                        }
                    }
                    break;
                case 2:
                    Console.WriteLine("Enter student grade:");
                    Console.WriteLine("Enter grade (0-100):");
                    double newGrade = double.Parse(Console.ReadLine());
                    if (newGrade < 0 || newGrade > 100)
                    {
                        Console.WriteLine("Invalid grade. Must be between 0 and 100.");
                    }
                    else
                    {
                        double percentage = 0;
                        if (percentage <= 35)
                        {
                            Console.WriteLine("Grade is F");
                        }
                        else if (percentage >= 34 && percentage <= 39)
                        {
                            Console.WriteLine("Grade is D");
                        }
                        else if (percentage >= 40 && percentage <= 59)
                        {
                            Console.WriteLine("Grade is C");
                        }
                        else if (percentage >= 60 && percentage <= 69)
                        {
                            Console.WriteLine("Grade is B");
                        }
                        else if (percentage >= 70 && percentage <= 79)
                        {
                            Console.WriteLine("Grade is B+");
                        }
                        else if (percentage >= 80 && percentage <= 90)
                        {
                            Console.WriteLine("Grade is A");
                        }
                        else if (percentage >= 91)
                        {
                            Console.WriteLine("Grade is A+");
                        }
                    }
                            break;
                case 3:
                    Console.WriteLine("All Students and Grades:");
                    for (int i = 0; i < students.Length; i++)
                    {
                        Console.WriteLine($"{students[i]}: {grades[i]}");
                    }
                    break;
                case 4:
                    double average = grades.Average();
                    double highest = grades.Max();
                    double lowest = grades.Min();
                    Console.WriteLine($"Average Grade: {average}");
                    Console.WriteLine($"Highest Grade: {highest}");
                    Console.WriteLine($"Lowest Grade: {lowest}");
                    break;
                case 5:
                    Console.WriteLine("Exiting the system.");
                    return;
                default:
                    Console.WriteLine("Invalid choice. Please select a valid option.");
                    break;

            }
        }
    }
}