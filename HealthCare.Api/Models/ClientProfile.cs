namespace HealthCare.Api.Models
{
    public class ClientProfile
    {
        public int Id { get; set; }
        public string UserId { get; set; }                 // FK to User
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public string ProfileImagePath { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
