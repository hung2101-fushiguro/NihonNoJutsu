using Microsoft.AspNetCore.Identity;
using System.Net.Mail;
using System.Net;
using KanjiMaster.Infrastructure.Data;

namespace KanjiMaster.Web.Services
{
    public class CustomEmailSender : IEmailSender<ApplicationUser>
    {
        // 1. Khai báo ấn chú để đọc cấu hình
        private readonly IConfiguration _config;

        // 2. Nhận sức mạnh từ Lõi hệ thống truyền vào
        public CustomEmailSender(IConfiguration config)
        {
            _config = config;
        }

        public async Task SendConfirmationLinkAsync(ApplicationUser user, string email, string confirmationLink)
        {
            await SendEmailAsync(email, "[KanjiMaster] Xác nhận Lãnh Địa",
                $"Hãy kích hoạt ấn chú của bạn bằng cách click vào đây: <a href='{confirmationLink}'>KÍCH HOẠT</a>");
        }

        public async Task SendPasswordResetCodeAsync(ApplicationUser user, string email, string resetCode)
        {
            var encodedCode = System.Uri.EscapeDataString(resetCode);

            // 3. TỰ ĐỘNG LẤY TỌA ĐỘ: Đọc từ appsettings.json. Nếu không có thì lấy mặc định.
            var baseUrl = _config["FrontendUrl"] ?? "https://localhost:7092";

            var resetLink = $"{baseUrl}/resetPassword?email={email}&code={encodedCode}";

            await SendEmailAsync(email, "[KanjiMaster] Khôi phục Chú Ngữ",
                $"Hãy thiết lập lại mật khẩu bằng cách click vào kết giới này: <br/><br/> <a href='{resetLink}' style='background-color: #9D00FF; color: white; padding: 10px 20px; text-decoration: none; border-radius: 5px; font-weight: bold;'>TIẾN VÀO KHÔI PHỤC</a>");
        }

        public async Task SendPasswordResetLinkAsync(ApplicationUser user, string email, string resetLink)
        {
            await SendEmailAsync(email, "[KanjiMaster] Khôi phục Chú Ngữ",
                $"Hãy thiết lập lại mật khẩu bằng cách click vào đây: <a href='{resetLink}'>KHÔI PHỤC</a>");
        }

        private async Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            var mail = new MailMessage();
            mail.From = new MailAddress("joonheung2101@gmail.com", "日本の呪術"); // Nhớ giữ nguyên email thật của cậu
            mail.To.Add(email);
            mail.Subject = subject;
            mail.Body = htmlMessage;
            mail.IsBodyHtml = true;

            using var smtp = new SmtpClient("smtp.gmail.com", 587);
            smtp.Credentials = new NetworkCredential("joonheung2101@gmail.com", "autw nozj mibp asjs"); // Giữ nguyên chú ngữ 16 chữ cái
            smtp.EnableSsl = true;

            await smtp.SendMailAsync(mail);
        }
    }
}