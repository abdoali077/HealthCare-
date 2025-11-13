using HealthCare.Api.Models.User;

namespace HealthCare.Api.Services.AuthServices
{
    public interface IEmailService
    {
        Task SendEmailAsync(string to, string subject, string body);
        Task SendOtpEmailAsync(User user, string otp);
    }
}
