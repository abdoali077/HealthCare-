using System.ComponentModel.DataAnnotations;

namespace HealthCare.Api.DTOs.ClientDTo
{
    public class UpdateClientProfileDto
    {
        [Required]
        public string FullName { get; set; }

        [Required]
        public string PhoneNumber { get; set; }

        [Required]
        public string Address { get; set; }

        // Optional Profile Image
        public string? ProfileImageUrl { get; set; }
    }
}
