using HealthCare.Api.Enums;
using System.ComponentModel.DataAnnotations;

namespace HealthCare.Api.DTOs.ServiceRequestDTo
{
    public class NurseUpdateRequestDto
    {
        [Required]
        public ServiceRequestStatus NewStatus { get; set; } // Assigned / NurseDeclined

        public string? Notes { get; set; }
    }
}
