using HealthCare.Api.Enums;

namespace HealthCare.Api.DTOs.NurseDTo
{
    public class NurseDocumentDto
    {
        public int Id { get; set; }
        public DocumentType Type { get; set; }

        // Full URL للملف، null-safe
        public string FileUrl { get; set; } = string.Empty;

        public DocumentStatus Status { get; set; }
        public string RejectionReason { get; set; } = string.Empty;
        public DateTime UploadedAt { get; set; }
    }
}
