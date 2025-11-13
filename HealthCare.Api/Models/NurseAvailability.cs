using System.ComponentModel.DataAnnotations;

namespace HealthCare.Api.Models
{
    /// <summary>
    /// يمثل شريحة زمنية متكررة أسبوعياً تم تعريفها من قِبل الممرضة.
    /// مثال: كل اثنين من 09:00 إلى 13:00.
    /// لاحقاً عند الحجز نتحقق أن الميعاد المطلوب يقع داخل شريحة متاحة وغير محجوزة.
    /// </summary>
    public class NurseAvailability
    {
        [Key]
        public int Id { get; set; }

        // FK إلى NurseProfile
        public int NurseProfileId { get; set; }
        public NurseProfile NurseProfile { get; set; }

        // يوم الأسبوع (0 = Sunday .. 6 = Saturday)
        public DayOfWeek DayOfWeek { get; set; }

        // وقت البداية والنهاية (TimeSpan لتسهيل الفحص)
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }

        // يوم محدد (اختياري) لتجاوز الروتين الأسبوعي
        public DateOnly? SpecificDate { get; set; }

        // تعليم إذا الشريحة محجوزة
        public bool IsBooked { get; set; } = false;

        // علامة للحجز الفوري أو تعطيل مؤقت
        public bool IsActive { get; set; } = true;

        // Created/Updated
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
