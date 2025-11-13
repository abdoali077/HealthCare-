using HealthCare.Api.Enums;
using System.ComponentModel.DataAnnotations;

namespace HealthCare.Api.DTOs.ServiceRequestDTo
{
    public class NurseVisitUpdateDto
    {
        [Required]
        public ServiceRequestStatus NewStatus { get; set; } // InProgress / Completed
        public string? Notes { get; set; }
    }
}
