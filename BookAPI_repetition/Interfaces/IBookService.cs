using BookAPI_repetition.DTOs;

namespace BookAPI_repetition.Interfaces
{
    public interface IBookService
    {
        Task<BookDTO?> GetById(int id);
        Task<List<BookDTO>> GetAll();
        Task<BookDTO> Add(CreateBookDto createBookDto);
        Task<bool> Update(int id, UpdateBookDto bookToUpdateDTO);
        Task Delete(int id);
    }
}
