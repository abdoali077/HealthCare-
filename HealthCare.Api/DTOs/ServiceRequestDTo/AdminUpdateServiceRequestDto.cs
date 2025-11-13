using HealthCare.Api.Enums;
using System.ComponentModel.DataAnnotations;

namespace HealthCare.Api.DTOs.ServiceRequestDTo
{
    public class AdminUpdateServiceRequestDto
    {
        [Required]
        public ServiceRequestStatus NewStatus { get; set; } // Approve / Reject / Edit

        public string? Notes { get; set; } // سبب الرفض أو تعديل

        public decimal? NewPrice { get; set; }
        public DateTime? NewDateTime { get; set; }
    }
}
