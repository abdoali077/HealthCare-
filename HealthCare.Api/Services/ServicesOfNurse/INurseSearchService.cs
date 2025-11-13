using HealthCare.Api.DTOs.NurseSearchFilterDto;

namespace HealthCare.Api.Services.ServicesOfNurse
{
    public interface INurseSearchService
    {
        Task<NurseSearchResultDto> SearchNursesAsync(NurseSearchFilterDto filter);
    }
}
