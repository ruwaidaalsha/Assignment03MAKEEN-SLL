using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment03.Models._03
{
    public class Truck : Vehicle
    {
        public Truck(string make, string model, int year, double LoadCapacity)
            : base(make, model, year)
        {
            loadCapacity = LoadCapacity;
        }
        public double loadCapacity { get; set; }
        public void TruckInfo()
        {
            VehicleInfo();
            Console.WriteLine($"load Capacity: {loadCapacity} tons");
        }
    }


}
