using HealthCare.Api.DTOs.NurseDTo;
using HealthCare.Api.Utilities;

namespace HealthCare.Api.Services.NurseService
{
    public interface INurseProfileService
    {
        Task<Response<NurseProfileDto>> GetByUserIdAsync(string userId);  // جلب بيانات بروفايل الممرضة مع المستندات
        Task<Response<NurseProfileDto>> UpdateProfileAsync(string userId, CreateOrUpdateNurseProfileDto dto); // تعديل بيانات البروفايل
    }
}
