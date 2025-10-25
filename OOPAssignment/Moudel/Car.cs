using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPAssig.Moudel
{
    public class Car : Vehicle
    {
        public int numberDoor { get; set; }

        public Car(string make, string model, int year) : base(make, model, year)
        {
            this.Make = make;
            this.Model = model;
            this.Year = year;
            this.numberDoor = numberDoor;
        }

        public  void DisplayInfo() {
            Console.WriteLine($" Car : {Year} {Make}{Model} Doors: {numberDoor}");
        }
    }
}
