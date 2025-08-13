using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using DataLayout.Model;

namespace BussinessLayer
{
    public interface IBussinessBook
    {
        string InsertBook(Book book);
        List<Book> GetBooksWith50();
    }
}
