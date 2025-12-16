using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace MyWebApp.Services
{
    public class EmailService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<EmailService> _logger;

        public EmailService(IConfiguration configuration, ILogger<EmailService> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<bool> SendOtpEmailAsync(string toEmail, string otpCode)
        {
            try
            {
                var smtpHost = _configuration["SmtpSettings:Host"];
                var smtpPort = _configuration.GetValue<int>("SmtpSettings:Port");
                var smtpUsername = _configuration["SmtpSettings:Username"];
                var smtpPassword = _configuration["SmtpSettings:Password"];
                var fromEmail = _configuration["SmtpSettings:FromEmail"];
                var fromName = _configuration["SmtpSettings:FromName"] ?? "ระบบ OTP";

                if (string.IsNullOrEmpty(smtpHost) || string.IsNullOrEmpty(smtpUsername) || string.IsNullOrEmpty(smtpPassword))
                {
                    _logger.LogError("การตั้งค่า SMTP ไม่ครบถ้วน");
                    return false;
                }

                var message = new MimeMessage();
                message.From.Add(new MailboxAddress(fromName, fromEmail ?? smtpUsername));
                message.To.Add(new MailboxAddress("", toEmail));
                message.Subject = "รหัส OTP สำหรับยืนยันตัวตน";

                var bodyBuilder = new BodyBuilder
                {
                    HtmlBody = $@"
                    <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; padding: 20px;'>
                        <div style='background-color: #f8f9fa; border-radius: 8px; padding: 30px; text-align: center;'>
                            <h2 style='color: #333; margin-bottom: 20px;'>รหัส OTP สำหรับยืนยันตัวตน</h2>
                            <div style='background-color: #ffffff; border: 2px dashed #007bff; border-radius: 8px; padding: 20px; margin: 20px 0;'>
                                <p style='color: #666; margin-bottom: 10px; font-size: 14px;'>รหัส OTP ของคุณคือ:</p>
                                <p style='font-size: 32px; font-weight: bold; color: #007bff; letter-spacing: 5px; margin: 0;'>{otpCode}</p>
                            </div>
                            <p style='color: #666; font-size: 12px; margin-top: 20px;'>รหัสนี้จะหมดอายุใน 30 วินาที</p>
                            <p style='color: #999; font-size: 11px; margin-top: 10px;'>หากคุณไม่ได้เป็นผู้ขอรหัสนี้ กรุณาเพิกเฉยต่ออีเมลนี้</p>
                        </div>
                    </div>",
                    TextBody = $"รหัส OTP ของคุณคือ: {otpCode}\nรหัสนี้จะหมดอายุใน 30 วินาที"
                };

                message.Body = bodyBuilder.ToMessageBody();

                using (var client = new SmtpClient())
                {
                    await client.ConnectAsync(smtpHost, smtpPort, SecureSocketOptions.Auto);
                    await client.AuthenticateAsync(smtpUsername, smtpPassword);
                    await client.SendAsync(message);
                    await client.DisconnectAsync(true);
                }

                _logger.LogInformation($"ส่ง OTP ไปที่อีเมล {toEmail} สำเร็จ");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"เกิดข้อผิดพลาดในการส่งอีเมลไปที่ {toEmail}");
                return false;
            }
        }
    }
}

