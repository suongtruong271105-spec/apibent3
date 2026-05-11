namespace BackEndAPI.DTOs
{
    public class RegisterRequestDto
    {
        public string FullName { get; set; } = string.Empty; // Thêm trường này
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class LoginRequestDto
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
