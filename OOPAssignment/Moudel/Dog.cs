using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPAssig.Moudel
{
    internal class Dog : Animal
    {
        public Dog(string name) : base(name)
        {
            this.Name = name;
        }


        public override void MakeSound()
        {
            Console.WriteLine("Woof!");
        }
    }
}
