using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPAssig.Moudel
{
    public class Vehicle
    {
        public string Make {  get; set; }
        public string Model { get; set; }
        public int Year { get; set; }

        public Vehicle(string make, string model, int year)
        {
            this.Make = make;
            this.Model = model;
            this.Year = year;
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"Your car producted for you: {Make} {Model} {Year}");
        }

    }
}
