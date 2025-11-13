using System.ComponentModel.DataAnnotations;

namespace HealthCare.Api.DTOs.ServiceRequestDTo
{
    public class CreateServiceRequestDto
    {
        public string? NurseId { get; set; } // optional

        [Required]
        public int ServiceTypeId { get; set; }

        [Required]
        public DateTime RequestedDateTime { get; set; }

        [Required]
        [MaxLength(200)]
        public string Address { get; set; }

        [Required]
        [Range(0, double.MaxValue)]
        public decimal Price { get; set; }
    }
}
