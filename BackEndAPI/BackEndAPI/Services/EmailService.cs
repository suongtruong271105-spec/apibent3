using BackEndAPI.Interfaces;
using System.Net;
using System.Net.Mail;


namespace BackEndAPI.Services
{
    public class EmailService : IEmailService
    {
        
        public async Task SendEmailAsync(string toEmail, string subject, string body)
        {
                var fromEmail = "support.vankhoi@gmail.com"; // Thay bằng email của bạn
                var appPassword = "cxgoihxyriokvpkt";     // Thay bằng App Password của Google

            var smtpClient = new SmtpClient("smtp.gmail.com") //Thiết lập kết nối với máy chủ Google qua địa chỉ
            {
                Port = 587,
                Credentials = new NetworkCredential(fromEmail, appPassword),
                EnableSsl = true,
            };

            var mailMessage = new MailMessage
            {
                From = new MailAddress(fromEmail, "Project English Support"),
                Subject = subject, // Sử dụng tham số truyền vào
                Body = body,       // Sử dụng tham số truyền vào
                IsBodyHtml = true,
            };
            mailMessage.To.Add(toEmail);

            await smtpClient.SendMailAsync(mailMessage);
        }
    }
}
