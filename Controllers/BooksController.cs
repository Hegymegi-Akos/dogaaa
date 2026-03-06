using Microsoft.AspNetCore.Mvc;
using Könyvkölcsönzõ.Models;
using Könyvkölcsönzõ.Services;

namespace Könyvkölcsönzõ.Controllers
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

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Book book)
        {
            var created = await _bookService.CreateAsync(book.Title, book.Author);
            return Ok(created);
        }

        [HttpPut("{id}/borrow")]
        public async Task<IActionResult> Borrow(int id, [FromBody] BorrowRequest request)
        {
            var book = await _bookService.BorrowAsync(id, request.UserId);
            if (book == null)
                return NotFound("A könyv nem található.");

            return Ok(book);
        }

        [HttpGet("borrowed")]
        public async Task<IActionResult> GetBorrowed()
        {
            var borrowedBooks = await _bookService.GetBorrowedBooksAsync();
            return Ok(borrowedBooks);
        }
    }
}
