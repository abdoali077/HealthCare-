// HealthCare.Api.Models.Service/ServiceRequest.cs
using HealthCare.Api.Enums;
using UserModel = HealthCare.Api.Models.User;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HealthCare.Api.Models.Service
{
    public class ServiceRequest
    {
        [Key]
        public int Id { get; set; }

        // الـClient الذي أنشأ الطلب
        [Required]
        public string UserId { get; set; }
        public UserModel.User User { get; set; }

        // الممرضة المحددة (nullable)
        public string? NurseId { get; set; }
        public UserModel.User Nurse { get; set; }

        [Required]
        public int ServiceTypeId { get; set; } // ربط بخدمة محددة
        public ServiceType ServiceType { get; set; }  

        [Required]
        public DateTime RequestedDateTime { get; set; }

        [Required]
        [MaxLength(200)]
        public string Address { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        [Required]
        public ServiceRequestStatus Status { get; set; } = ServiceRequestStatus.PendingAdminApproval;

        public string? AdminDecisionId { get; set; } // FK لسجل Audit إذا تحب تربطه

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public string? AdminNotes { get; set; }
        public string? AdminId { get; set; }


        // تقييم الممرضة
        public int? Rating { get; set; } // 1-5
        public string? RatingComment { get; set; }

        // تاريخ إلغاء / ملاحظات
        public string? CancellationReason { get; set; }
    }
}
