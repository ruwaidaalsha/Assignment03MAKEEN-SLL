using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment03.Models._04
{
    public class Order
    {
        

        public string OrderNumber { get; set; }
        public List<Product> Products { get; set; }

        public Order(string orderNumber)
        {
            OrderNumber = orderNumber;
            Products = new List<Product>();
        }

        public void AddProduct(Product product)
        {
            Products.Add(product);
        }

        public decimal TotalCost()
        {
            decimal total = 0;
            foreach (var product in Products)
            {
                total += product.price;
            }
            return total;

        }
    }
}
