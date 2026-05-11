using BackEndAPI.Models;

namespace BackEndAPI.Interfaces
{
    public interface IAuthRepository
    {
        Task<bool> CheckEmailExistsAsync(string email);
        Task<User> CreateUserAsync(User user);
        Task<User?> GetUserByEmailAsync(string email);
    }
}
