namespace FontendRazorPage.Models
{
    public class RegisterViewModel
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string ConfirmPassword { get; set; } // Thêm để so khớp mật khẩu
    }

    public class LoginViewModel
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }

    public class AuthApiResponse
    {
        public string Message { get; set; }
        public string? Email { get; set; }
        public bool Success { get; internal set; }
    }
}
