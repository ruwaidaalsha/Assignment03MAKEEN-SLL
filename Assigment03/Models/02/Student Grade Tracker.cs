using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment03.Models._02
{
    public class Student_Grade_Tracker
    {
        string Name;
        int StudentID;
        double[] Grades;

        public Student_Grade_Tracker(string name, int studentID, double[] grades)
        {
            Name = name;
            StudentID = studentID;
            Grades = grades;
        }
        public void addGrade()
        {
          
            Console.WriteLine("Enter Add Grade:");
            double grade = Convert.ToDouble(Console.ReadLine());

            for (int i = 0; i < Grades.Length; i++)
            {


                Grades[i] += grade;
                Console.WriteLine($"Grade {grade} added.");


            }

        }
        public double calculateAverage()
        {
            double average = 0;
            double sum = 0;
            for (int i = 0; i < Grades.Length; i++)

            {
                sum += Grades[i];
            }
            average = sum / Grades.Length;
            return average;

        }
        public void PrintStudentReport()
        {
            Console.WriteLine("Student Report :");
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"Id: {StudentID}");
            Console.WriteLine($"Grade: {Grades}");
        }
    }




}
