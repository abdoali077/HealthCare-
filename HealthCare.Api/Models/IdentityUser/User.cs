using HealthCare.Api.Models.User;
using Microsoft.AspNetCore.Identity;

namespace HealthCare.Api.Models.User
{
    // User class يرث من IdentityUser لتسهيل استخدام ASP.NET Core Identity
    public class User : IdentityUser
    {
        public string FullName { get; set; }               // اسم المستخدم الكامل
        public string Address { get; set; }                // العنوان
        public bool IsEmailConfirmed { get; set; }         // لتأكيد الايميل
        public bool IsApproved { get; set; }
        public string ProfileImagePath { get; set; }       // صورة البروفايل
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public string Role { get; set; }                   // Client, Nurse, Admin
        public ICollection<RefreshToken> RefreshTokens { get; set; }  // لتخزين التوكنات
    }
}
