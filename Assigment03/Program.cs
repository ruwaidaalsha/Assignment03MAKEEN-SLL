using Assigment03.Models;
using Assigment03.Models._01;
using Assigment03.Models._02;
using Assigment03.Models._03;
using Assigment03.Models._04;
using Assigment03.Models._05;
using Assigment03.Models._06;
using Assigment03.Models._07;
using Assigment03.Models._08;
using System.Diagnostics;
using System.Xml.Linq;

namespace Assigment03
{
    public class Program
    {
        static void Main(string[] args)
        {
            //1Q
            //Book_class_system b1 = new Book_class_system("The Great Gatsby", "F. Scott Fitzgerald", 1925, 3273565);
            //b1.PrintBookInfo();

            //Console.WriteLine(b1.OlderThanSpecific());
            //--------------------------------

            //Q2
            //Student_Grade_Tracker s1 = new Student_Grade_Tracker("Sara", 12345, new double[] { 85.5, 90.0, 78 });

            //   s1.addGrade();



            // double average = s1.calculateAverage();
            // Console.WriteLine($"Average Grade: {average}");

            // s1.PrintStudentReport();
            //------------------------------

            //Q3
            //Truck truck = new Truck("Ford", "F-150", 2024, 2.5);

            //      truck.TruckInfo();

            //Console.WriteLine("==================================");

            //Car car = new Car("Toyota", "Camry", 2022,4);

            //car.CarInfo();  
            //-------------------------------------------------------------

            //Q4

            //var product = new Product();

            //product.DisplayInfo("Shirt", 55);


            //Product Shirt = new Product("Shirt", 300, 5);
            //Product Shoes = new Product("Shoes", 50, 10);


            //Order order = new Order("001");

            //order.AddProduct(Shirt);
            //order.AddProduct(Shoes);


            //decimal total = order.TotalCost();
            //Console.WriteLine($"Total Cost: {total}");



            //-------------------------------------------------------------------
            //Q5
            //Animale Name=new Cat();
            //Name.AnimaleSound();

            //Console.WriteLine("========================================");

            //Animale Name2 = new Dog();
            //Name.AnimaleSound();
            //Console.WriteLine("========================================");

            //Animale Name3 = new Cow();
            //Name.AnimaleSound();

            //----------------------------------------------------------------------
            //Q6


            //BankAcc acc1 = new BankAcc("Sara", 1000);
            //BankAcc acc2 = new BankAcc("Ahmed", 500);


            //acc1.Deposit(200);
            //acc1.Withdraw(150);

            //acc2.Deposit(300);
            //acc2.Withdraw(1000); 


            //acc1.PrintInfo();
            //acc2.PrintInfo();

            //-------------------------------------------------------------------------------
            //Q7




            //Controller controller = new Controller();

            //Light RoomLight = new Light();
            //Thermostat LivingRoom = new Thermostat();

            //Console.WriteLine("Room Light:");
            //controller.Operate(RoomLight);

            //Console.WriteLine("****************************");

            //Console.WriteLine("Living Room Tepm");
            //Console.WriteLine("Temp Turn On:");
            //controller.Operate(LivingRoom);

            //------------------------------------------------------------------------
            //Q8
            List<Employee> employees = new List<Employee>
        {
                   new Employee("Salma", 500),
            new Manger("Ahmed", 2000),
            new Developer("Mona", 1500),
            


        };

            HR hr = new HR();

          
            hr.PrintAllBonuses(employees);



        }
    }
}
