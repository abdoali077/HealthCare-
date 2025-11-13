using HealthCare.Api.Models.User;
using MailKit.Net.Smtp;
using MimeKit;
namespace HealthCare.Api.Services.AuthServices
{
    public class EmailService : IEmailService
    {
        private readonly ILogger<EmailService> _logger;
        private readonly IConfiguration _config;
        private readonly string _smtpServer;
        private readonly int _port;
        private readonly string _fromEmail;
        private readonly string _password;

        public EmailService(IConfiguration config, ILogger<EmailService> logger)
        {
            _config = config;
            _logger = logger;

            _smtpServer = _config["EmailSettings:SmtpServer"];
            _port = int.Parse(_config["EmailSettings:Port"]);
            _fromEmail = _config["EmailSettings:FromEmail"];
            _password = _config["EmailSettings:Password"];
        }

        public async Task SendEmailAsync(string to, string subject, string body)
        {
            try
            {
                var email = new MimeMessage();
                email.From.Add(MailboxAddress.Parse(_fromEmail));
                email.To.Add(MailboxAddress.Parse(to));
                email.Subject = subject;
                email.Body = new TextPart(MimeKit.Text.TextFormat.Html) { Text = body };

                using var smtp = new SmtpClient();
                await smtp.ConnectAsync(_smtpServer, _port, MailKit.Security.SecureSocketOptions.StartTls);
                await smtp.AuthenticateAsync(_fromEmail, _password);
                await smtp.SendAsync(email);
                await smtp.DisconnectAsync(true);

                _logger.LogInformation($"Email sent to {to} successfully.");
            }
            catch (System.Exception ex)
            {
                _logger.LogError(ex, $"Failed to send email to {to}: {ex.Message}");
                // التطبيق لن يسقط، يمكنك أيضاً إضافة retry logic إذا أحببت
            }
        }
            public async Task SendOtpEmailAsync(User user, string otp)
        {
            try
            {
                // قراءة قالب HTML
                var rootPath = Directory.GetCurrentDirectory();
                var templatePath = Path.Combine(rootPath, "wwwroot", "EmailTemplates", "OtpVerificationEmail.html");

                if (!File.Exists(templatePath))
                {
                    _logger.LogError($"OTP Email Template not found at path: {templatePath}");
                    throw new FileNotFoundException("OTP Email Template not found.", templatePath);
                }

                var emailTemplate = await File.ReadAllTextAsync(templatePath);

                // استبدال Placeholders بالقيم الحقيقية
                emailTemplate = emailTemplate
                    .Replace("{OtpCode}", otp)
                    .Replace("{Username}", user.UserName ?? user.Email ?? "User")
                    .Replace("{CurrentYear}", DateTime.UtcNow.Year.ToString());

                // إعداد الرسالة
                var email = new MimeMessage();
                email.From.Add(MailboxAddress.Parse(_fromEmail));
                email.To.Add(MailboxAddress.Parse(user.Email));
                email.Subject = "Your OTP Verification Code";
                email.Body = new TextPart(MimeKit.Text.TextFormat.Html) { Text = emailTemplate };

                // إرسال الرسالة
                using var smtp = new SmtpClient();
                await smtp.ConnectAsync(_smtpServer, _port, MailKit.Security.SecureSocketOptions.StartTls);
                await smtp.AuthenticateAsync(_fromEmail, _password);
                await smtp.SendAsync(email);
                await smtp.DisconnectAsync(true);

                _logger.LogInformation($"OTP email successfully sent to {user.Email}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Failed to send OTP email to {user.Email}: {ex.Message}");
                throw;
            }
        }
    }
    }

