namespace HealthCare.Api.DTOs.NurseAvailability
{
    public class CreateOrUpdateAvailabilityDto
    {
        public DayOfWeek DayOfWeek { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public DateOnly? SpecificDate { get; set; }
    }
}
