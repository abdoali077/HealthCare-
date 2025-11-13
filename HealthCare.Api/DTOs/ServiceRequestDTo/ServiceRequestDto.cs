using HealthCare.Api.Enums;

namespace HealthCare.Api.DTOs.ServiceRequestDTo
{
    public class ServiceRequestDto
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public string UserFullName { get; set; }

        public string? NurseId { get; set; }
        public string? NurseFullName { get; set; }

        public int ServiceTypeId { get; set; }
        public string Address { get; set; }
        public decimal Price { get; set; }
        public ServiceRequestStatus Status { get; set; }
        public DateTime RequestedDateTime { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        // Optional rating
        public int? Rating { get; set; }
        public string? RatingComment { get; set; }
    }
}
