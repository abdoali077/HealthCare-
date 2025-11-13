using HealthCare.Api.DTOs.ServiceRequestDTo;
using HealthCare.Api.Enums;
using HealthCare.Api.Interfaces;
using HealthCare.Api.Models.Service;

namespace HealthCare.Api.Services.ServiceRequestServices
{
    public class ServiceRequestService : IServiceRequestService
    {
        private readonly IUnitOfWork _uow;

        public ServiceRequestService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        // إنشاء طلب خدمة
        public async Task<ServiceRequestDto> CreateRequestAsync(string userId, CreateServiceRequestDto dto)
        {
            var entity = new ServiceRequest
            {
                UserId = userId,
                NurseId = dto.NurseId,
                ServiceTypeId = dto.ServiceTypeId,
                RequestedDateTime = dto.RequestedDateTime,
                Address = dto.Address,
                Price = dto.Price,
                Status = dto.NurseId != null ? ServiceRequestStatus.PendingAdminApproval
                                             : ServiceRequestStatus.PendingNurseAcceptance,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            await _uow.ServiceRequests.AddAsync(entity);
            await _uow.CommitAsync();

            return MapToDto(entity);
        }

        // جلب طلب حسب Id
        public async Task<ServiceRequestDto> GetRequestByIdAsync(int requestId)
        {
            var request = await _uow.ServiceRequests.GetByIdAsync(requestId);
            if (request == null) return null;

            return MapToDto(request);
        }

        // جلب كل طلبات مستخدم
        public async Task<IEnumerable<ServiceRequestDto>> GetRequestsByUserAsync(string userId)
        {
            var requests = await _uow.ServiceRequests.GetByUserIdAsync(userId);
            return requests.Select(r => MapToDto(r));
        }

        // جلب كل طلبات ممرضة
        public async Task<IEnumerable<ServiceRequestDto>> GetRequestsByNurseAsync(string nurseId)
        {
            var requests = await _uow.ServiceRequests.GetByNurseIdAsync(nurseId);
            return requests.Select(r => MapToDto(r));
        }

        // تحديث حالة الطلب (Admin/Nurse)
        public async Task<ServiceRequestDto> UpdateRequestStatusAsync(int requestId, UpdateServiceRequestStatusDto dto)
        {
            var entity = await _uow.ServiceRequests.GetByIdAsync(requestId);
            if (entity == null) throw new Exception("ServiceRequest not found");

            entity.Status = dto.NewStatus;
            if (dto.NewPrice.HasValue) entity.Price = dto.NewPrice.Value;
            if (dto.NewDateTime.HasValue) entity.RequestedDateTime = dto.NewDateTime.Value;

            entity.UpdatedAt = DateTime.UtcNow;

            _uow.ServiceRequests.Update(entity);
            await _uow.CommitAsync();

            return MapToDto(entity);
        }
        // ---------------- C2: Admin approves/rejects/edit ----------------
        public async Task<ServiceRequestDto> AdminUpdateRequestAsync(int requestId, AdminUpdateServiceRequestDto dto, string adminId)
        {
            var request = await _uow.ServiceRequests.GetByIdAsync(requestId);
            if (request == null) throw new Exception("ServiceRequest not found");

            request.Status = dto.NewStatus;
            request.AdminId = adminId;
            request.AdminNotes = dto.Notes;

            if (dto.NewPrice.HasValue) request.Price = dto.NewPrice.Value;
            if (dto.NewDateTime.HasValue) request.RequestedDateTime = dto.NewDateTime.Value;

            request.UpdatedAt = DateTime.UtcNow;

            _uow.ServiceRequests.Update(request);
            await _uow.CommitAsync();

            return MapToDto(request);
        }

        // ---------------- C3: Nurse accepts/declines ----------------
        public async Task<ServiceRequestDto> NurseUpdateRequestAsync(int requestId, NurseUpdateRequestDto dto, string nurseId)
        {
            var request = await _uow.ServiceRequests.GetByIdAsync(requestId);
            if (request == null) throw new Exception("ServiceRequest not found");

            request.Status = dto.NewStatus;
            request.NurseId = nurseId;
            request.UpdatedAt = DateTime.UtcNow;
            // ------------------ تحديث Availability ------------------
            if (dto.NewStatus == ServiceRequestStatus.Assigned) // فقط عند القبول
            {
                var date = request.RequestedDateTime;
                var dayOfWeek = date.DayOfWeek;
                var time = date.TimeOfDay;

                var availability = await _uow.NurseAvailabilities
                    .GetAvailableSlotAsync(nurseId, dayOfWeek, time, date.Date);

                if (availability != null)
                {
                    availability.IsBooked = true;
                    _uow.NurseAvailabilities.Update(availability);
                }
            }

            _uow.ServiceRequests.Update(request);
            await _uow.CommitAsync();

            // TODO: إذا Decline → إرسال Notification للAdmin

            return MapToDto(request);
        }

        // ---------------- C5: Nurse updates status during visit ----------------
        public async Task<ServiceRequestDto> NurseVisitUpdateAsync(int requestId, NurseVisitUpdateDto dto)
        {
            var request = await _uow.ServiceRequests.GetByIdAsync(requestId);
            if (request == null) throw new Exception("ServiceRequest not found");

            request.Status = dto.NewStatus;
            request.UpdatedAt = DateTime.UtcNow;

            // Optional: حفظ الملاحظات
            if (!string.IsNullOrEmpty(dto.Notes))
            {
                request.AdminNotes = dto.Notes; // أو حقل آخر Notes مخصص للزيارة
            }

            _uow.ServiceRequests.Update(request);
            await _uow.CommitAsync();

            return MapToDto(request);
        }

        // ---------------- C6: Client rates Nurse ----------------
        public async Task<ServiceRequestDto> RateNurseAsync(int requestId, ClientRateNurseDto dto)
        {
            var request = await _uow.ServiceRequests.GetByIdAsync(requestId);
            if (request == null) throw new Exception("ServiceRequest not found");

            request.Rating = dto.Rating;
            request.RatingComment = dto.Comment;
            request.UpdatedAt = DateTime.UtcNow;

            _uow.ServiceRequests.Update(request);
            await _uow.CommitAsync();

            return MapToDto(request);
        }

        // -------------------------
        // Mapping يدوي
        private ServiceRequestDto MapToDto(ServiceRequest sr)
        {
            return new ServiceRequestDto
            {
                Id = sr.Id,
                UserId = sr.UserId,
                UserFullName = sr.User?.FullName ?? string.Empty,
                NurseId = sr.NurseId,
                NurseFullName = sr.Nurse?.FullName ?? string.Empty,
                ServiceTypeId = sr.ServiceTypeId,
                Address = sr.Address,
                Price = sr.Price,
                Status = sr.Status,
                RequestedDateTime = sr.RequestedDateTime,
                CreatedAt = sr.CreatedAt,
                UpdatedAt = sr.UpdatedAt,
                Rating = sr.Rating,
                RatingComment = sr.RatingComment
            };
        }
    }

}
