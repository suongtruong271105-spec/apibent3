using FontendRazorPage.Core.Services;
using FontendRazorPage.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FontendRazorPage.Pages.Features.Auth.Login
{
    public class IndexModel : PageModel
    {
        private readonly AuthService _authService;
        public IndexModel(AuthService authService) => _authService = authService;

        [BindProperty]
        public LoginViewModel Input { get; set; }

        public string Message { get; set; }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();

            var result = await _authService.LoginAsync(Input);
            Message = result?.Message;

            if (Message != null && Message.Contains("thành công"))
            {
                // Đăng nhập xong thì dẫn về trang Dictionary để demo tra từ
                return RedirectToPage("/Features/Dictionary/Index");
            }

            return Page();
        }
    }
}