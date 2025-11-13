using HealthCare.Api.Enums;
using System.ComponentModel.DataAnnotations;

namespace HealthCare.Api.DTOs.ServiceRequestDTo
{
    public class UpdateServiceRequestStatusDto
    {
        [Required]
        public ServiceRequestStatus NewStatus { get; set; }

        public string? Notes { get; set; }

        public decimal? NewPrice { get; set; }
        public DateTime? NewDateTime { get; set; }
    }
}
