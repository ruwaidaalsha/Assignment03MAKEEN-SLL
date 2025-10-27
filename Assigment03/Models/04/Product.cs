using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment03.Models._04
{
    public class Product
    {
        public Product()
            {
            Name = "Unknown";
            price = 0;
            Quantity= 0;    
            }
        public Product(string name, decimal price, int quantity)
        {
            Name = name;
            price = price;
            Quantity = quantity;
        }

        public string Name { get; set; }
        public int price { get; set; }
        public int Quantity { get; set; }

        public class  CalculateTotal()
        { 
        
        
        public int  getTotal (int price, int quantity)
        {
          return price * quantity;    
        }



        }
        public void DisplayInfo(string Name , int price)
        {
            Console.WriteLine($"- {Name}: {price:C}");
        }

    }
}
