using DataLayout.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayout
{
    public interface IBookRepository
    {
        bool InsertBook(Book book);
        List<Book> GetAllBooks();
    }
}
