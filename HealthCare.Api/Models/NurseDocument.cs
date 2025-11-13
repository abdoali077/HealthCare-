using HealthCare.Api.Enums;
using System.Xml.Linq;

namespace HealthCare.Api.Models
{
    public class NurseDocument
    {
        public int Id { get; set; }
        public int NurseProfileId { get; set; }
        public DocumentType Type { get; set; }
        public string FilePath { get; set; }
        public DocumentStatus Status { get; set; } = DocumentStatus.PendingVerification;
        public string RejectionReason { get; set; }
        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

        // Navigation property
        public NurseProfile NurseProfile { get; set; }
    }
}
