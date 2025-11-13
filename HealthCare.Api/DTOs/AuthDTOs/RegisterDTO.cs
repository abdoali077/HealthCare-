namespace HealthCare.Api.DTOs.AuthDTOs
{
    public class RegisterDTO
    {
        public string FullName { get; set; }
        public string Email { get; set; } = null!;
        public string Password { get; set; }
        public string Role { get; set; } // Client or Nurse
        public string Address { get; set; }
    }
}
