using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lab_25_09.Models;

namespace Lab_25_09.Interfaces
{
    public interface ILibrary
    {
        event EventHandler<BookEventArgs> BookAdded;

        void AddBook(Book book);
        IEnumerable<Book> FindBooks(Func<Book, bool> filter);
        IReadOnlyList<Book> GetAllBooks();
    }
}
