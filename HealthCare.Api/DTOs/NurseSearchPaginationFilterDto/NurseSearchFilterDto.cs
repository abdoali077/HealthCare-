namespace HealthCare.Api.DTOs.NurseSearchFilterDto
{
    public class NurseSearchFilterDto
    {
        public int? ServiceTypeId { get; set; }
        public DateTime? RequestedDateTime { get; set; }
        public string? City { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public int? MinRating { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
