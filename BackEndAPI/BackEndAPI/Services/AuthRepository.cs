using BackEndAPI.Interfaces;
using BackEndAPI.Models;

namespace BackEndAPI.Services
{
    public class AuthRepository : IAuthRepository
    {
        private static List<User> _users = new List<User>();

        // 1. Kiểm tra email tồn tại chưa (Tạm thời luôn báo là chưa có để bạn dễ đăng ký)
        public async Task<bool> CheckEmailExistsAsync(string email)
        {
            return await Task.FromResult(false);
        }

        // 2. Tạo User mới (Tạm thời trả về chính cái user đó để báo thành công)
        public async Task<User> CreateUserAsync(User user)
        {
            // Sau này chỗ này sẽ là: _context.Users.Add(user); await _context.SaveChangesAsync();
            user.Id = _users.Count + 1;
            user.CreatedAt = DateTime.Now;

            _users.Add(user);
            return await Task.FromResult(user);
        }

        // 3. Lấy User theo Email (Tạm thời trả về null)
        public async Task<User?> GetUserByEmailAsync(string email)
        {
            var user = _users.FirstOrDefault(u => u.Email.ToLower() == email.ToLower());
            return await Task.FromResult(user);
        }
    }
}
