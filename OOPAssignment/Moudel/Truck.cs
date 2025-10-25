using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPAssig.Moudel
{
    public class Truck : Vehicle
    {
        public double loadCapacity;

        public Truck(string make, string model, int year, double loadCapacity): base(make, model, year) 

        {
            this.loadCapacity = loadCapacity;
        }
    }
}
