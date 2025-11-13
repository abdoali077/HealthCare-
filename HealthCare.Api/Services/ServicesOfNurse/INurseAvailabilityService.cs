using HealthCare.Api.DTOs.NurseAvailability;
using HealthCare.Api.Utilities;

namespace HealthCare.Api.Services.ServicesOfNurse
{
    public interface INurseAvailabilityService
    {
        /// <summary>
        /// جلب كل الشرائح الزمنية لممرضة معينة.
        /// </summary>
        Task<IEnumerable<NurseAvailabilityDto>> GetByNurseIdAsync(int nurseId);

        /// <summary>
        /// إضافة أو تعديل شريحة تفرغ للممرضة.
        /// يتحقق من duplicates قبل الإضافة.
        /// </summary>
        Task<Response<NurseAvailabilityDto>> CreateOrUpdateAsync(int nurseId, CreateOrUpdateAvailabilityDto dto);

        /// <summary>
        /// جلب الشرائح المتاحة (غير محجوزة) لتاريخ معين.
        /// </summary>
        Task<IEnumerable<NurseAvailabilityDto>> GetAvailableSlotsAsync(int nurseId, DateTime date);
    }
}
