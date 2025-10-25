using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPAssig.Moudel
{
    public class Employee
    {
        public string Name { get; set; }
        public decimal Salary { get; set; }





        public Employee(string name, decimal salary)
        {
            name = Name;
            salary = Salary;
        }
        public virtual decimal CalculateBonus()
        {
            return Salary = Salary * 0.10m;
        }

        public class HR
        {
            private List<Employee> employees;
            public HR(List<Employee> employees)
            {
                this.employees = employees;
            }
            public void printBounuses()
            {
                foreach (Employee employee in employees)
                {
                    Console.WriteLine($"{employee.Name} Bounus:{employee.CalculateBonus()}");
                }
            }

        }
    }
}
