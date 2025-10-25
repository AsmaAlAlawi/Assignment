using OOPAssig.Moudel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPAssig
{
    internal class VehicleSystem
    {
        static void Main(string[] args)
        {
            Vehicle car = new Vehicle("Toyota", "Camry", 2020);
            Vehicle truck = new Vehicle("Honda", " ", 2019);

            car.DisplayInfo();
            truck.DisplayInfo();
        }
    }
}
