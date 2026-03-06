using Könyvkölcsönző.Models;

namespace Könyvkölcsönző.Services
{
    public interface IUserService
    {
        Task<User?> GetByUsernameAsync(string username);
        Task<User> RegisterAsync(string username, string email, string password, string role);
    }
}
