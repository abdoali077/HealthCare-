using HealthCare.Api.Enums;
using System;
using System.Collections.Generic;

namespace HealthCare.Api.Models
{
    public class NurseProfile
    {
        public int Id { get; set; }
        public string UserId { get; set; }                 // FK to User/IdentityUser
        public string FullName { get; set; }              // الاسم الكامل للممرضة
        public string City { get; set; }                  // المدينة
        public string LicenseNumber { get; set; }
        public string Qualifications { get; set; }        // JSON string for simplicity
        public string Specialties { get; set; }           // JSON or comma-separated
        public string Bio { get; set; }
        public string ProfileImagePath { get; set; }      // صورة البروفايل
        public double? AvgRating { get; set; }            // متوسط تقييم الممرضة
        public double? LocationLat { get; set; }
        public double? LocationLon { get; set; }

        public VerificationStatus Status { get; set; } = VerificationStatus.PendingVerification;
        public string RejectionReason { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public ICollection<NurseDocument> Documents { get; set; } = new List<NurseDocument>();
        public ICollection<NurseServiceType> NurseServiceTypes { get; set; } = new List<NurseServiceType>();
        public ICollection<NurseAvailability> Availabilities { get; set; } = new List<NurseAvailability>();
    }
}
