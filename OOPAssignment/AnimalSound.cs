using OOPAssig.Moudel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPAssig
{
    public class AnimalSound
    {
        public static void ListName(List<Animal> animals)
        {
            foreach (var animal in animals)
            {
                Console.WriteLine(animal.Name);
            }
        }
        static void Main(string[] args)
        {
            List<Animal> animals = new List<Animal>
        {
            new Cat("Cutest"),
            new Dog("Surly"),
            new Cow("Domestic")
        };

            ListName(animals);
        }
    }
}
