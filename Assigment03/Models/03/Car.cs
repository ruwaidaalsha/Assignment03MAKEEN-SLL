using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment03.Models._03
{
    public class Car: Vehicle   
    {
        public Car(string make, string model, int year, int numberOfDoors)
            : base(make, model, year)
        {
            NumberOfDoors = numberOfDoors;
        }
        public int NumberOfDoors { get; set; }
        public void CarInfo()
        {
            VehicleInfo();
            Console.WriteLine($"Number of Doors: {NumberOfDoors}");
        }

    }
}
