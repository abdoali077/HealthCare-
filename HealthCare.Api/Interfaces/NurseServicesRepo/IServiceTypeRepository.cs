using HealthCare.Api.Models;

namespace HealthCare.Api.Interfaces.NurseServicesRepo
{
    public interface IServiceTypeRepository : IGenericRepository<ServiceType>
    {
        /// <summary>
        /// جلب نوع الخدمة بناءً على الاسم.
        /// </summary>
        Task<ServiceType?> GetByNameAsync(string name);

        /// <summary>
        /// التحقق من وجود نوع خدمة باسم معين لتجنب duplicates.
        /// </summary>
        Task<bool> ExistsByNameAsync(string name);
    }
}
