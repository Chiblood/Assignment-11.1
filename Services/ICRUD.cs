using Assignment_11._1.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_11._1.Services
{
    public interface ICRUD
    {
        #region Create/Add
        void AddBook(Book book);
        #endregion

        #region Read
        List<Book> GetBooks();
        Book GetBookById(int id);
        #endregion

        #region Update
        void UpdateBook(Book book);
        #endregion

        #region Delete
        void DeleteBook(int id);
        #endregion

    }
}
