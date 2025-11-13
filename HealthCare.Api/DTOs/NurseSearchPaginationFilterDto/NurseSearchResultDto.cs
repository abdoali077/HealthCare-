using HealthCare.Api.DTOs.NurseServiceDTo;

namespace HealthCare.Api.DTOs.NurseSearchFilterDto
{
    public class NurseSearchResultDto
    {
        public IEnumerable<NurseServiceInfoDto> Items { get; set; } = Enumerable.Empty<NurseServiceInfoDto>();
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
    }
}
