using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment03.Models._08
{
    public class Developer:Employee
    {
        public Developer(string name, int salary) : base(name, salary)
        {
        }

       
        public override double CalculateBonus()
        {
            return Salary * 0.15;
        }
    }
}
