using System.ComponentModel.DataAnnotations;

namespace HealthCare.Api.DTOs.ServiceRequestDTo
{
    public class ClientRateNurseDto
    {
        [Required]
        [Range(1, 5)]
        public int Rating { get; set; }

        public string? Comment { get; set; }
    }
}
