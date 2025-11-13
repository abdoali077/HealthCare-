using HealthCare.Api.DTOs.NurseAvailability;
using HealthCare.Api.DTOs.NurseServiceDTo;
using HealthCare.Api.Enums;

namespace HealthCare.Api.DTOs.NurseDTo
{
    public class NurseProfileDto
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public string LicenseNumber { get; set; }
        public string Qualifications { get; set; }
        public string Specialties { get; set; }
        public string Bio { get; set; }

        // Full URL, null-safe
        public string ProfileImageUrl { get; set; } = string.Empty;

        public VerificationStatus Status { get; set; }
        public string RejectionReason { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        // Documents with full URLs
        public List<NurseDocumentDto> Documents { get; set; } = new();
        // التوافر (Availability)
        public List<NurseAvailabilityDto> Availabilities { get; set; } = new();

        // الخدمات (Services)
        public List<NurseServiceInfoDto> Services { get; set; } = new();
    }
}
