using OOPAssig.Moudel;
using Stripe;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static OOPAssig.Moudel.Device;

namespace OOPAssig
{
    internal class SmartHomeDevice
    {
        static void Main(string[] args)
        {
            /*Description:
Create an interface IDevice with methods:
- TurnOn()
- TurnOff()
- ShowStatus()
Implement two classes:
- Light (on/off state, brightness level)
- Thermostat (on/off state, current temp)
Create a Controller class that accepts any IDevice and can operate it using its methods.*/


            IDevice light = new Light();
            IDevice thermostat = new Thermostat();
            
            controllar controller = new controllar(light);
            controllar thermoststcontroller = new controllar(thermostat);

                                                                                                                                                            
            Console.WriteLine("Operating Light Device:");
            controller.OperateDevice();

            Console.WriteLine("Operating Thermostat Device:");
            thermoststcontroller.OperateDevice();


        }
    }
}
