using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPAssig.Moudel
{
    public class SmartHome
    {

    }

    public interface IDevice
    {
        void TurnOn();
        void TurnOff();
        void ShowStatus();
    }
    public class Device : IDevice
    {
        public bool ON;
        public int brightness;
        public bool OOF;

        public void ShowStatus()
        {
            Console.WriteLine($"Device is on: {ON}, Temperature: {temperature}°C");

        }

        public void TurnOff()
        {
            OOF = false;
            Console.WriteLine("The device is turned off.");
        }

        public void TurnOn()
        {
            ON = true;
            Console.WriteLine("The device is turned on.");
        }

        public class Thermostat : IDevice
        {
            public bool ON;
            public int temperature;

            public bool OFF;

            public Thermostat()
            {
                ON = true;
                temperature = 20;

                OFF = false;
                temperature = 0;

            } 
            public class Controller
            {
                private IDevice device;
                public Controller(IDevice device)
                {
                    this.device = device;
                }
                public void OperateDevice()
                {
                    device.TurnOn();
                    device.ShowStatus();
                    device.TurnOff();
                }
            }




        }
    }
}
