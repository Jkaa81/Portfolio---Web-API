using BookAPI_repetition.DTOs;
using BookAPI_repetition.Models;

namespace BookAPI_repetition.Mappers
{
    public static class BookMapper
    {
        public static BookDTO ToDto(Book book) => new()
        {
            Id = book.Id,
            Title = book.Title,
            Year = book.Year,
            Author = book.Author
        };

        public static Book ToModel(CreateBookDto dto) => new()
        {
            Title = dto.Title,
            Year = dto.Year,
            Author = dto.Author
        };

        public static void Apply(UpdateBookDto dto, Book book)
        {
            book.Title = dto.Title;
            book.Year = dto.Year;
            book.Author = dto.Author;
        }
    }
}

