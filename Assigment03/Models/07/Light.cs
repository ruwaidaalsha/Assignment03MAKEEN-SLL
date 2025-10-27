using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment03.Models._07
{
    public class Light : Controller, IDevice
    {

         void IDevice.TurnOn()
        {
            Console.WriteLine("Light turn on");
        }

         void IDevice.TurnOff()
        {
            Console.WriteLine("Light turn off");
        }
         void IDevice.ShowStatus()
        {
            Console.WriteLine("Light is On at brightness 50%");
        }

       
    }

    }
