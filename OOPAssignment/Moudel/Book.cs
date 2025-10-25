using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPAssig.Moudel
{
    public class Book
    {
        public string title;
        public string author;
        public int year;
        public decimal isbn;
        //public int Years;
        public const int PRINT = 1985;
        public string PrintBookInfo(int years)
        {
            if (years > PRINT)
            {
                return "Old Book";
            }
            else
            {
                return "New Book";
            }
        }
        public Book( string title, string author, int year, int ISBN)
        {
            Title = title;
            Author = author;
            Year = year;
            ISBN = ISBN;

        } 
        public string Title { get; set; }
        public string Author { get; set; }
        public int Year { get; set; }
        public int ISBN { get; set; }

        /*// Method to print book information
        public void PrintBookInfo() { 
           Console.WriteLine($"Title: {Title}, Author: {Author}, Year: {Year}, ISBN: {ISBN}");
        }

        public bool oldest(int years) 
        { 
            return year > years;
        }*/
    }
}
