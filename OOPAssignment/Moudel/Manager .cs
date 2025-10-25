using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPAssig.Moudel
{
    public class Manager: Employee
    {
        public Manager(string name, decimal salary) : base(name, salary)
        {
        }
        public override decimal CalculateBonus()
        {
            return Salary * 0.20m;
        }
    }
    
    
}
