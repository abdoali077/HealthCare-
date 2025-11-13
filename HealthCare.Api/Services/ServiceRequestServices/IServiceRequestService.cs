using HealthCare.Api.DTOs.ServiceRequestDTo;
using HealthCare.Api.Models.Service;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HealthCare.Api.Interfaces
{
    public interface IServiceRequestService
    {
        // إنشاء طلب خدمة جديد
        Task<ServiceRequestDto> CreateRequestAsync(string userId, CreateServiceRequestDto dto);

        // جلب طلب حسب Id
        Task<ServiceRequestDto> GetRequestByIdAsync(int requestId);

        // جلب كل الطلبات الخاصة بمستخدم (Client)
        Task<IEnumerable<ServiceRequestDto>> GetRequestsByUserAsync(string userId);

        // جلب كل الطلبات الخاصة بممرضة (Nurse)
        Task<IEnumerable<ServiceRequestDto>> GetRequestsByNurseAsync(string nurseId);

        // تحديث الحالة العامة للطلب (Admin/Nurse)
        Task<ServiceRequestDto> UpdateRequestStatusAsync(int requestId, UpdateServiceRequestStatusDto dto);

        // ---------------- C2: Admin approves/rejects/edit ----------------
        Task<ServiceRequestDto> AdminUpdateRequestAsync(int requestId, AdminUpdateServiceRequestDto dto, string adminId);

        // ---------------- C3: Nurse accepts/declines ----------------
        Task<ServiceRequestDto> NurseUpdateRequestAsync(int requestId, NurseUpdateRequestDto dto, string nurseId);

        // ---------------- C5: Nurse updates status during visit ----------------
        Task<ServiceRequestDto> NurseVisitUpdateAsync(int requestId, NurseVisitUpdateDto dto);

        // ---------------- C6: Client rates Nurse ----------------
        Task<ServiceRequestDto> RateNurseAsync(int requestId, ClientRateNurseDto dto);
    }
}
