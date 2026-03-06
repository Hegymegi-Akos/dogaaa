using Könyvkölcsönző.Models;

namespace Könyvkölcsönző.Services
{
    public interface IBookService
    {
        Task<Book> CreateAsync(string title, string author);
        Task<Book?> BorrowAsync(int bookId, int userId);
        Task<List<object>> GetBorrowedBooksAsync();
    }
}
