using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lab_25_09.Interfaces;
using Lab_25_09.Models;

namespace Lab_25_09.Services.BookSorters
{
    public class AuthorSorter : IBookSorter
    {
        public void Sort(List<Book> books)
        {
            var sorted = books.OrderBy(b => b.Author).ToList();
            books.Clear();
            books.AddRange(sorted);
        }
    }
}
