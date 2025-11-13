using System.ComponentModel.DataAnnotations;

namespace HealthCare.Api.Models
{
    /// <summary>
    /// نوع الخدمة التي تقدمها الممرضة (مثال: Home Injection, Wound Care).
    /// ServiceType مستقل لأن العميل سيبحث بناءً عليه.
    /// </summary>
    public class ServiceType
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(150)]
        public string Name { get; set; }

        [MaxLength(1000)]
        public string? Description { get; set; }

        // Navigation: list of nurse-services (many-to-many)
        public ICollection<NurseServiceType> NurseServiceTypes { get; set; } = new List<NurseServiceType>();
    }
}
