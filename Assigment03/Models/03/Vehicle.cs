using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment03.Models._03
{
    public class Vehicle
    {
        public Vehicle(string make, string model, int year)
        {
            Make = make;
            Model = model;
            Year = year;
        }

        public string Make { get; set; }
        public string Model { get; set; }
        public int Year { get; set; }


        public void VehicleInfo()
        {
            Console.WriteLine($"Vehicle Make: {Make}, Model: {Model}, Year: {Year}");
        }
        public void DisplayInfo(string make, string model, int year, int numberOfDoors)
        {  
            Console.WriteLine($"Car Information{VehicleInfo}");
            


        }
        public void DisplayInfo(string make, string model, int year, double LoadCapacity)
        {
            Console.WriteLine($"Truck Information{VehicleInfo}");
        }


    }
}
