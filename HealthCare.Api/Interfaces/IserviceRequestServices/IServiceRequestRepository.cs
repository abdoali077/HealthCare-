using HealthCare.Api.Enums;
using HealthCare.Api.Models.Service;

namespace HealthCare.Api.Interfaces.IserviceRequestServices
{
    public interface IServiceRequestRepository : IGenericRepository<ServiceRequest>
    {
        // جلب الطلبات حسب الحالة
        Task<IEnumerable<ServiceRequest>> GetByStatusAsync(ServiceRequestStatus status);

        // جلب الطلبات الخاصة بمستخدم محدد
        Task<IEnumerable<ServiceRequest>> GetByUserIdAsync(string userId);

        // جلب الطلبات الخاصة بممرضة محددة
        Task<IEnumerable<ServiceRequest>> GetByNurseIdAsync(string nurseId);
    }
}
