using HealthCare.Api.Models;

namespace HealthCare.Api.Interfaces.NurseServicesRepo
{
    // واجهة repository خاصة بأنواع الخدمات التي تقدمها الممرضة، ترث من Generic Repository
    // يعني كل العمليات الأساسية CRUD موجودة بالفعل في IGenericRepository<NurseServiceType>
    public interface INurseServiceTypeRepository : IGenericRepository<NurseServiceType>
    {
        /// <summary>
        /// جلب جميع أنواع الخدمات التي تقدمها ممرضة معينة حسب الـ NurseId
        /// </summary>
        /// <param name="nurseId">معرف الممرضة</param>
        /// <returns>قائمة بأنواع الخدمات التي تقدمها هذه الممرضة</returns>
        Task<IEnumerable<NurseServiceType>> GetByNurseIdAsync(int nurseId);

        /// <summary>
        /// جلب جميع الممرضات اللواتي يقدمون نوع خدمة معين حسب ServiceTypeId
        /// </summary>
        /// <param name="serviceTypeId">معرف نوع الخدمة</param>
        /// <returns>قائمة بجميع NurseServiceType المرتبطة بهذا النوع من الخدمات</returns>
        Task<IEnumerable<NurseServiceType>> GetByServiceTypeIdAsync(int serviceTypeId);
    }

}
