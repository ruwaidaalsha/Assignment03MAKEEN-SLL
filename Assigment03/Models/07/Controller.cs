using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment03.Models._07
{
    public  class Controller
    {
        

         public void Operate(IDevice device)
        {
            device.TurnOn();
            device.ShowStatus();
            device.TurnOff();

        }

    }

}
