using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lab_25_09.Exporters;
using Lab_25_09.Interfaces;
using Lab_25_09.Models;
using Lab_25_09.Printers;
using Lab_25_09.Repositories;
using Lab_25_09.Services.BookSorters;

namespace Lab_25_09
{
    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            var library = new Library();

            library.BookAdded += (s, e) =>
                Console.WriteLine($"Книга додана: {e.Book.Title}");

            var fileLogger = new BookFileLogger("books.log");
            library.BookAdded += fileLogger.OnBookAdded;

            library.AddBook(new Book("Кобзар", "Тарас Шевченко", 1840, "Поезія"));
            library.AddBook(new Book("Зелена Миля", "Кінг", 1996, "Фікшн"));
            library.AddBook(new Book("1984", "Джордж Орвелл", 1949, "Антиутопія"));

            Console.WriteLine("\n--- Усі книги ---");
            foreach (var b in library.GetAllBooks())
                Console.WriteLine(b);

            Console.WriteLine("\n--- Книги жанру Роман ---");
            foreach (var b in library.FindBooks(b => b.Genre == "Фікшн"))
                Console.WriteLine(b);

            Console.WriteLine("\n--- Книги відсортовані за роком ---");
            var sorter = new YearSorter();
            var books = new List<Book>(library.GetAllBooks()); 
            sorter.Sort(books);
            foreach (var b in books)
                Console.WriteLine(b);

            IPrintable printer = new ConsolePrinter();
            Console.WriteLine("\n--- Вивід через IPrintable ---");
            foreach (var b in library.GetAllBooks())
                printer.Print(b);

            IExportable exporter = new CsvExporter("books.csv");
            exporter.Export(new List<Book>(library.GetAllBooks()));

            Console.WriteLine("\nПрограма завершена.");
        }
    }
}
