using System.ComponentModel.DataAnnotations;

namespace HealthCare.Api.DTOs.NurseDTo
{
    public class CreateOrUpdateNurseProfileDto
    {
        [Required]
        public string LicenseNumber { get; set; }

        [Required]
        public string Qualifications { get; set; }

        [Required]
        public string Specialties { get; set; }

        public string Bio { get; set; }

        // Optional Profile Image
        public string? ProfileImageUrl { get; set; }
    }
}
