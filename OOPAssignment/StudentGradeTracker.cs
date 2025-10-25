using OOPAssig.Moudel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPAssig
{
    internal class StudentGradeTracker
    {
        static void Main(string[] args)
        {

            StudentGrade student1 = new StudentGrade("Asma", 1, 85.5);
            StudentGrade student2 = new StudentGrade("Ali", 2, 92.0);
            Console.WriteLine(student1);
            Console.WriteLine(student2);

            student1.AddGrade($"55", "90", "68");
            student2.AddGrade($"78", "88", "95");
        }
    }
}