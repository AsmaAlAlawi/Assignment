using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace OOPAssig.Moudel
{
    public class StudentGrade
    {
        private object grade;

        public StudentGrade(string name, int id, double listGrade) 
        {
            Name = name;
            Id = id;
            ListGrade = listGrade;
        }

        public string Name { get; set; }
        public int Id { get; set; }
        public double ListGrade { get; set; }
        public const decimal AddGrade = 100;
        public static string AddGrade(int grade, string v, string v1)
        {
            if (grade>=0 && grade <= 100)
            {
                return $"Grade added successfully: {grade}";
            }
            else
            {
                Console.WriteLine("Grade must be between 0 and 100.");
            }


        }
        public double Average()
        {
            if (grade.Count == 0)
                return 0;
            double total = 0;
            foreach (var grade in grades)
            {
                total += grade;
            }
            return total / grades.Count;
            double average = grade.Average();
            
        }

        internal void AddGrade(string v1, string v2, string v3)
        {
            throw new NotImplementedException();
        }

    }
}
