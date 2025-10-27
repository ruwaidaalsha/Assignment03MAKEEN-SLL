using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment03.Models._08
{
    public class Manger:Employee
    {
        public Manger(string name, int salary) : base(name, salary)
        {

        }

        public  double CalculateBonus()
        {
            return Salary * 0.20; 
        }
    }
}
