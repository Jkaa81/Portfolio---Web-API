using BookAPI_repetition.DTOs;
using BookAPI_repetition.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BookAPI_repetition.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly IBookService _bookService;
        public BooksController(IBookService bookService)
        {
            _bookService = bookService;
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<BookDTO>> GetBookById(int id)
        {
            if (id <= 0)
            {
                return BadRequest("Id must be greater than 0");
            }
            var dto = await _bookService.GetById(id);
            return dto == null ? NotFound() : Ok(dto);
        }

        [HttpGet]
        public async Task<ActionResult<List<BookDTO>>> GetAllBooks()
        {
            var allBookViewModels = await _bookService.GetAll();
            return Ok(allBookViewModels);
        }

        [HttpPost]
        public async Task<ActionResult<BookDTO>> AddBook(CreateBookDto createBookDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }

            var addedBook = await _bookService.Add(createBookDto);
            return CreatedAtAction(nameof(GetBookById), new { id = addedBook.Id }, addedBook);

        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult> UpdateBook(int id, UpdateBookDto dto)
        {
            if (id <= 0)
                return BadRequest();

            var ok = await _bookService.Update(id, dto);

            return ok ? NoContent() : NotFound();
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult> DeleteBook(int id)
        {
            if (id <= 0) return BadRequest();

            var dto = await _bookService.GetById(id);

            if (dto == null) return NotFound();

            else
            {
                await _bookService.Delete(id);
                return Ok(dto);
            }
        }
    }
}
