using BookAPI_repetition.Data;
using BookAPI_repetition.Interfaces;
using BookAPI_repetition.Models;
using Microsoft.EntityFrameworkCore;

namespace BookAPI_repetition.Persistence
{
    public class BookRepository : IBookRepository
    {
        private readonly BookContext _bookContext;

        public BookRepository(BookContext bookContext)
        {
            _bookContext = bookContext;
        }

        public async Task<Book> Add(Book book)
        {
            _bookContext.Books.Add(book);
            await _bookContext.SaveChangesAsync();
            return book;
        }

        public async Task<Book?> GetById(int id)
        {
            var bookToFind = await _bookContext.Books.FindAsync(id);

            return bookToFind;
        }

        public async Task<List<Book>> GetAll()
        {
            var bookList = await _bookContext.Books.ToListAsync();
            return bookList;
        }
        public async Task Update(Book book)
        {
            await _bookContext.SaveChangesAsync();
        }
        public async Task Delete(int id)
        {
            var bookToDelete = await _bookContext.Books.FindAsync(id);
            if (bookToDelete != null)
            {
                _bookContext.Books.Remove(bookToDelete);
                await _bookContext.SaveChangesAsync();
            }
        }
    }
}
