using Assigment03.Models._04;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment03.Models._08
{
    public class HR
    {
        public void PrintAllBonuses(List<Employee> employees)
        {
            Console.WriteLine(" Employee Bonuses \n");

            foreach (Employee emp in employees)
            {
                double bonus = emp.CalculateBonus();  
                Console.WriteLine($"Name: {emp.Name}, Salary: {emp.Salary}, Bonus: {bonus}");
            }

         
        }
    }
}

