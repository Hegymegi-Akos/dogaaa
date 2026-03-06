using Microsoft.EntityFrameworkCore;
using Könyvkölcsönzõ.Models;

namespace Könyvkölcsönzõ.Services
{
    public class BookService : IBookService
    {
        private readonly AppDbContext _context;

        public BookService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Book> CreateAsync(string title, string author)
        {
            var book = new Book
            {
                Title = title,
                Author = author
            };

            _context.Books.Add(book);
            await _context.SaveChangesAsync();

            return book;
        }

        public async Task<Book?> BorrowAsync(int bookId, int userId)
        {
            var book = await _context.Books.FindAsync(bookId);
            if (book == null)
                return null;

            book.UserId = userId;
            await _context.SaveChangesAsync();

            return book;
        }

        public async Task<List<object>> GetBorrowedBooksAsync()
        {
            var borrowedBooks = await _context.Books
                .Where(b => b.UserId != null)
                .Include(b => b.User)
                .Select(b => new
                {
                    b.Title,
                    b.Author,
                    BorrowerName = b.User!.Username
                })
                .ToListAsync();

            return borrowedBooks.Cast<object>().ToList();
        }
    }
}
