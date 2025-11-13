using HealthCare.Api.DTOs.ClientDTo;

namespace HealthCare.Api.Services.ClientServices
{
    public interface IClientProfileService
    {
        Task<ClientProfileDto> GetByUserIdAsync(string userId);  // جلب بيانات العميل
        Task<ClientProfileDto> UpdateProfileAsync(string userId, UpdateClientProfileDto dto); // تعديل البيانات
    }

}
