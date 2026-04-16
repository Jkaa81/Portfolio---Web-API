using BookAPI_repetition.Models;

namespace BookAPI_repetition.Interfaces
{
    public interface IBookRepository
    {
        Task<Book> Add(Book book);
        Task Delete(int id);
        Task<List<Book>> GetAll();
        Task<Book?> GetById(int id);
        Task Update(Book book);
    }
}