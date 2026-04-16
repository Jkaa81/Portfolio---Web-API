using BookAPI_repetition.DTOs;
using BookAPI_repetition.Interfaces;
using BookAPI_repetition.Mappers;


namespace BookAPI_repetition.Services
{
    public class BookService : IBookService
    {
        private readonly IBookRepository _bookRepository;
        public BookService(IBookRepository bookRepository)
        {
            _bookRepository = bookRepository;
        }

        public async Task<BookDTO> Add(CreateBookDto createBookDto)
        {
            var book = BookMapper.ToModel(createBookDto);
            var createdBook = await _bookRepository.Add(book);
            var newBookDTO = BookMapper.ToDto(createdBook);
            return newBookDTO;
        }

        public async Task<BookDTO?> GetById(int id)
        {
            var book = await _bookRepository.GetById(id);

            return book == null ? null : BookMapper.ToDto(book);
        }

        public async Task<List<BookDTO>> GetAll()
        {
            var books = await _bookRepository.GetAll();

            return books
                .Select(BookMapper.ToDto)
                .ToList();
        }
        public async Task<bool> Update(int id, UpdateBookDto bookToUpdateDTO)
        {
            var book = await _bookRepository.GetById(id);

            if (book == null) return false;

            BookMapper.Apply(bookToUpdateDTO, book);

            await _bookRepository.Update(book);
            return true;

        }

        public async Task Delete(int id)
        {
            await _bookRepository.Delete(id);
        }
    }
}
