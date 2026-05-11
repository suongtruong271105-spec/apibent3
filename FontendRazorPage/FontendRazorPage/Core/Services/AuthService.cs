using FontendRazorPage.Models;
using System.Net.Http;

namespace FontendRazorPage.Core.Services
{
    public class AuthService
    {
        private readonly HttpClient _http;

        public AuthService(HttpClient http)
        {
            _http = http;
            _http.BaseAddress = new Uri("https://localhost:7209"); // URL Backend API
        }

        //public async Task<AuthApiResponse?> RegisterAsync(RegisterViewModel data)
        //{
        //    var response = await _http.PostAsJsonAsync("auth/register", data);
        //    return await response.Content.ReadFromJsonAsync<AuthApiResponse>();
        //}
        // Core/Services/AuthService.cs
        // Core/Services/AuthService.cs
        public async Task<string> SendOtpAsync(string email)
        {
            // Backend nhận string email trực tiếp từ Body
            var response = await _http.PostAsJsonAsync("api/auth/send-otp", email);//sd httpclient thực hiện lệnh p gửi 
            return await response.Content.ReadAsStringAsync();
        }

        public async Task<AuthApiResponse?> VerifyAndRegisterAsync(RegisterViewModel data, string otp)
        {
            var response = await _http.PostAsJsonAsync($"api/auth/verify-and-register?otp={otp}", data);

            if (response.IsSuccessStatusCode)
            {
                // Chỉ đọc JSON nếu thành công
                return await response.Content.ReadFromJsonAsync<AuthApiResponse>();
            }
            else
            {
                // Nếu lỗi (400, 404...), đọc nội dung lỗi dưới dạng chuỗi thường
                var errorText = await response.Content.ReadAsStringAsync();
                return new AuthApiResponse { Message = errorText };
            }
        }

        public async Task<AuthApiResponse> LoginAsync(LoginViewModel data)
        {
            var response = await _http.PostAsJsonAsync("api/auth/login", data);

            // Kiểm tra xem Backend có trả về mã thành công (200 OK) không
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<AuthApiResponse>();
            }

            // Nếu lỗi (Ví dụ: sai mật khẩu, hoặc server lỗi), trả về thông báo để không bị crash
            return new AuthApiResponse { Success = false, Message = "Đăng nhập thất bại hoặc Server không phản hồi." };
        }


    }
}
