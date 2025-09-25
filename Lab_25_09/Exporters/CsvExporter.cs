using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lab_25_09.Interfaces;
using Lab_25_09.Models;

namespace Lab_25_09.Exporters
{
    public class CsvExporter : IExportable
    {
        private readonly string _filePath;

        public CsvExporter(string filePath)
        {
            _filePath = filePath;
        }

        public void Export(List<Book> books)
        {
            var lines = books.Select(b => $"{b.Title},{b.Author},{b.Year},{b.Genre}");
            File.WriteAllLines(_filePath, lines);
            Console.WriteLine($"Книги експортовано у файл {_filePath}");
        }
    }
}
