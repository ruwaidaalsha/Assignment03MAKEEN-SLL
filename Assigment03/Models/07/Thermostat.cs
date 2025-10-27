using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment03.Models._07
{
    public class Thermostat: Controller,IDevice
    {
         void IDevice.TurnOn()
        {
            Console.WriteLine("Temperature is 22 °C");
        }
         void IDevice.TurnOff()
        {
            Console.WriteLine("Off");
        }
          void IDevice.ShowStatus()
        {
            Console.WriteLine("Thermostat is On \n- Current Temp: 16°C");
        }

    }
}
