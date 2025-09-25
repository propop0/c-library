using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lab_25_09.Models;

namespace Lab_25_09
{
    public class BookFileLogger
    {
        private readonly string _logPath;

        public BookFileLogger(string logPath)
        {
            _logPath = logPath;
        }

        public void OnBookAdded(object sender, BookEventArgs e)
        {
            File.AppendAllText(_logPath, $"Книга додана: {e.Book.Title}{Environment.NewLine}");
        }
    }
}
