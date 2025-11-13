namespace HealthCare.Api.DTOs.NurseAvailability
{
    public class NurseAvailabilityDto
    {
        public int Id { get; set; }
        public DayOfWeek DayOfWeek { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public DateOnly? SpecificDate { get; set; }
        public bool IsBooked { get; set; }
    }
}
