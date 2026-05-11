using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using BackEndAPI.DTOs;
using BackEndAPI.Interfaces;
using BackEndAPI.Models;

namespace BackEndAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthRepository _authRepo;
        private readonly IEmailService _emailService;
        private readonly IMemoryCache _cache; // Dùng để lưu mã OTP tạm thời

        public AuthController(IAuthRepository authRepo, IEmailService emailService, IMemoryCache cache)
        {
            _authRepo = authRepo;
            _emailService = emailService;
            _cache = cache;
        }

        // 1. API Gửi mã OTP
        [HttpPost("send-otp")]
        public async Task<IActionResult> SendOtp([FromBody] string email)
        {
            if (await _authRepo.CheckEmailExistsAsync(email))
                return BadRequest("Email đã được đăng ký!");

            // Tạo mã OTP 6 số ngẫu nhiên
            string otpCode = new Random().Next(100000, 999999).ToString();

            // Lưu OTP vào Cache trong 5 phút (Key là email)
            _cache.Set(email, otpCode, TimeSpan.FromMinutes(5));

            // Gửi Mail (Cập nhật lại nội dung email cho chuyên nghiệp)
            await _emailService.SendEmailAsync(email, "Mã xác nhận đăng ký", $"Mã OTP của bạn là: <b>{otpCode}</b>. Mã có hiệu lực trong 5 phút.");

            return Ok("Mã OTP đã được gửi đến email của bạn.");
        }

        // 2. API Xác nhận OTP và Tạo tài khoản
        [HttpPost("verify-and-register")]
        public async Task<IActionResult> VerifyAndRegister([FromBody] RegisterRequestDto dto, [FromQuery] string otp)
        {
            // 1. Kiểm tra OTP từ Cache
            if (!_cache.TryGetValue(dto.Email, out string savedOtp))
                return BadRequest("Mã OTP đã hết hạn hoặc không tồn tại.");

            if (savedOtp != otp)
                return BadRequest("Mã OTP không chính xác.");

            // 2. Tạo User (Lưu vào Database)
            var user = new User { FullName = dto.FullName, Email = dto.Email, PasswordHash = dto.Password }; // Đừng quên mã hóa pass nhé!
            await _authRepo.CreateUserAsync(user);

            // 3. Xóa OTP khỏi Cache
            _cache.Remove(dto.Email);

            // ---------------- THÊM MỚI Ở ĐÂY ----------------
            // 4. Gửi email chào mừng thành công
            string welcomeSubject = "Đăng ký thành công - Project English";
            string welcomeBody = $@"
        <div style='font-family: Arial; padding: 20px; border: 1px solid #ddd;'>
            <h2 style='color: #4CAF50;'>Chào mừng bạn đến với Project English!</h2>
            <p>Xin chào <b>{dto.Email}</b>,</p>
            <p>Tài khoản của bạn đã được xác thực và tạo thành công.</p>
            <p>Chúc bạn có những giờ phút học tiếng Anh hiệu quả!</p>
            <br>
            <small>Đội ngũ hỗ trợ Project English.</small>
        </div>";

            // Dùng lại cái hàm tổng quát vừa nãy để gửi
            // Dùng lại cái hàm tổng quát vừa nãy để gửi
            await _emailService.SendEmailAsync(dto.Email, welcomeSubject, welcomeBody);
            // ------------------------------------------------

            //return Ok("Đăng ký tài khoản thành công! Vui lòng kiểm tra email.");
            return Ok(new { message = "Đăng ký tài khoản thành công! Vui lòng kiểm tra email." });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto dto)
        {
            var user = await _authRepo.GetUserByEmailAsync(dto.Email);

            // Kiểm tra user có tồn tại và mật khẩu có khớp không
            if (user == null || user.PasswordHash != dto.Password)
            {
                // Trả về BadRequest hoặc Unauthorized kèm cấu trúc JSON rõ ràng
                return BadRequest(new { success = false, message = "Sai email hoặc mật khẩu!" });
            }

            // Trả về success = true để Frontend dễ xử lý logic
            return Ok(new { success = true, message = "Đăng nhập thành công!", email = user.Email });
        }
    }
}
