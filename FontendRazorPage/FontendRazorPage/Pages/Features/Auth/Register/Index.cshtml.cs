using FontendRazorPage.Core.Services;
using FontendRazorPage.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FontendRazorPage.Pages.Features.Auth.Register
{
    public class IndexModel : PageModel
    {
        private readonly AuthService _authService;
        public IndexModel(AuthService authService) => _authService = authService;

        [BindProperty]
        public RegisterViewModel Input { get; set; }

        [BindProperty]
        public string OtpInput { get; set; }

        [BindProperty]
        public int Step { get; set; } = 1; // Step 1: Nhập info, Step 2: Nhập OTP

        public string Message { get; set; }

        public async Task<IActionResult> OnPostSendOtpAsync()
        {
            if (string.IsNullOrEmpty(Input.Email))
            {
                Message = "Vui lòng nhập Email trước!";
                return Page();
            }

            var result = await _authService.SendOtpAsync(Input.Email);
            Message = result;
            Step = 2; // Chuyển sang bước nhập OTP
            return Page();
        }

        public async Task<IActionResult> OnPostRegisterAsync()
        {
            if (Input.Password != Input.ConfirmPassword)
            {
                Message = "Mật khẩu không khớp!";
                Step = 2;
                return Page();
            }

            var result = await _authService.VerifyAndRegisterAsync(Input, OtpInput);
            Message = result?.Message;

            if (Message != null && Message.Contains("thành công"))
            {
                Step = 3; // Đăng ký xong

            }
            else
            {
                Step = 2; // Lỗi thì ở lại bước OTP
            }

            return Page();
        }
    }
}