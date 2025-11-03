using Assignment_11._1.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_11._1.Services
{
    public class CRUD : ICRUD
    {
        private BookDbContext _context;
        public CRUD(BookDbContext context)
        {
            _context = context;
        }
        public void AddBook(Models.Book book)
        {
            _context.Books.Add(book);
            _context.SaveChanges();
        }
        public void DeleteBook(int id)
        {
            var book = _context.Books.Find(id);
            if (book != null)
            {
                _context.Books.Remove(book);
                _context.SaveChanges();
            }
        }
        public List<Models.Book> GetBooks()
        {
            return _context.Books.ToList();
        }
        public Models.Book GetBookById(int id)
        {
            return _context.Books.Find(id);
        }
        public void UpdateBook(Models.Book book)
        {
            _context.Books.Update(book);
            _context.SaveChanges();
        }
    }
}
