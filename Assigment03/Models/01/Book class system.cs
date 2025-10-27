using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment03.Models._01
{
    internal class Book_class_system
    {


        public Book_class_system(string title, string author, int year, int iSBN)
        {
            this.Title = title;
            this.Author = author;
            this.Year = year;
            this.ISBN = iSBN;
        }

        public string Title { get; set; }
        public string Author { get; set; }
        public int Year { get; set; }
        public int ISBN { get; set; }


        public void PrintBookInfo()
        { 
        
            Console.WriteLine($"The is:{Title} The Author: {Author} Year of publish: {Year} :  {ISBN}");
        }

        public  bool OlderThanSpecific()
        {
            if ( Year < 2000)
            {
                return true;
            }
            else
                { return false; }

        }


    }
}


