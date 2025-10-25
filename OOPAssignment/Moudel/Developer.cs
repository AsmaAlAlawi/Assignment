using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPAssig.Moudel
{
    public class Developer : Employee
    {
        public Developer(string name, decimal salary) : base(name, salary)
        {
        }

        public decimal Salary { get; private set; }

        public override decimal CalculateBonus()
        {
            return Salary * 0.15m;
        }
       
            
    }
}
    

