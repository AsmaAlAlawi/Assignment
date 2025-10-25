using OOPAssig.Moudel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPAssig
{
    internal class EmployeeManagementSystem
    {
        static void Main(string[] args)
        {
            /*Description:
Create a base class Employee:
- Name, Salary
- Method: CalculateBonus() — returns 10% of salary
Create 2 derived classes:
- Manager → 20% bonus
- Developer → 15% bonus
Create an HR class that takes a list of employees and prints their bonuses using polymorphism.
Extra:
- Use constructor chaining (base keyword)
- Validate salary is non-negative*/



            Employee emp1=new Employee("Ali", 800);
            Employee emp2 = new Employee("Asma", 60000m);
            Manager mgr1 = new Manager("Amal", 1000000m);
            Developer dev1 = new Developer("Ahmed", 7580000m);

            List<Employee> employees = new List<Employee> { emp1, emp2, mgr1, dev1 };

            HR hR = new HR(employees);
            hR.printBounuses(employees);
        }
    }
}
