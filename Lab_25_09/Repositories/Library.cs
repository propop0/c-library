using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lab_25_09.Interfaces;
using Lab_25_09.Models;

namespace Lab_25_09.Repositories
{
    public class Library : ILibrary
    {
        private readonly List<Book> _books = new List<Book>();

        public event EventHandler<BookEventArgs> BookAdded;

        public void AddBook(Book book)
        {
            if (book == null) throw new ArgumentNullException(nameof(book));

            _books.Add(book);
            BookAdded?.Invoke(this, new BookEventArgs(book));
        }

        public IEnumerable<Book> FindBooks(Func<Book, bool> filter)
        {
            if (filter == null) throw new ArgumentNullException(nameof(filter));
            return _books.Where(filter);
        }

        public IReadOnlyList<Book> GetAllBooks() => _books.AsReadOnly();
    }
}
