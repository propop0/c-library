using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lab_25_09.Interfaces;
using Lab_25_09.Models;

namespace Lab_25_09.Printers
{
    public class ConsolePrinter : IPrintable
    {
        public void Print(Book book)
        {
            Console.WriteLine(book.ToString());
        }
    }
}
