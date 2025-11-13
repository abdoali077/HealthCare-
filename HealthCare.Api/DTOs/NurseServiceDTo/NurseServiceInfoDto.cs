namespace HealthCare.Api.DTOs.NurseServiceDTo
{
    public class NurseServiceInfoDto
    {
        public int NurseProfileId { get; set; }
        public string NurseUserId { get; set; } = string.Empty;
        public string NurseFullName { get; set; } = string.Empty;
        public IEnumerable<string> ServiceTypeNames { get; set; } = Enumerable.Empty<string>();
        public decimal? Price { get; set; }
        public double? AvgRating { get; set; }
        public string ProfileImageUrl { get; set; } = string.Empty;
    }
}
