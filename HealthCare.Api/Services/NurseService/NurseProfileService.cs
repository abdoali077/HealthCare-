using HealthCare.Api.DTOs.NurseAvailability;
using HealthCare.Api.DTOs.NurseDTo;
using HealthCare.Api.DTOs.NurseServiceDTo;
using HealthCare.Api.Interfaces;
using HealthCare.Api.Utilities;

namespace HealthCare.Api.Services.NurseService
{
    public class NurseProfileService : INurseProfileService
    {
        private readonly IUnitOfWork _unitOfWork;

        public NurseProfileService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // جلب بيانات بروفايل الممرضة مع المستندات
        public async Task<Response<NurseProfileDto>> GetByUserIdAsync(string userId)
        {
            var profile = await _unitOfWork.NurseProfiles.GetByUserIdAsync(userId);
            if (profile == null)
                return Response<NurseProfileDto>.Fail("Nurse profile not found");
            // جلب أنواع الخدمات
            var services = await _unitOfWork.NurseServiceTypes.GetByNurseIdAsync(profile.Id);
            if (services == null)
                return Response<NurseProfileDto>.Fail("Nurse services not found");
            // جلب التوافر
            var availabilities = await _unitOfWork.NurseAvailabilities.GetByNurseIdAsync(profile.Id);
            if (availabilities == null)
                return Response<NurseProfileDto>.Fail("Nurse availabilities not found");

            // تحويل البيانات إلى DTO
            var dto = new NurseProfileDto
            {
                Id = profile.Id,
                UserId = profile.UserId,
                LicenseNumber = profile.LicenseNumber,
                Qualifications = profile.Qualifications,
                Specialties = profile.Specialties,
                Bio = profile.Bio,
                ProfileImageUrl = profile.ProfileImagePath ?? string.Empty,
                Status = profile.Status,
                RejectionReason = profile.RejectionReason ?? string.Empty,
                CreatedAt = profile.CreatedAt,
                UpdatedAt = profile.UpdatedAt,
                Documents = profile.Documents.Select(d => new NurseDocumentDto
                {
                    Id = d.Id,
                    Type = d.Type,
                    FileUrl = d.FilePath ?? string.Empty,
                    Status = d.Status,
                    RejectionReason = d.RejectionReason ?? string.Empty,
                    UploadedAt = d.UploadedAt
                }).ToList(),
                Services = services.Select(s => new NurseServiceInfoDto
                {
                    ServiceTypeNames = new List<string> { s.ServiceType.Name },
                    Price = s.Price
                }).ToList(),
                Availabilities = availabilities.Select(a => new NurseAvailabilityDto
                {
                    Id = a.Id,
                    DayOfWeek = a.DayOfWeek,
                    StartTime = a.StartTime,
                    EndTime = a.EndTime,
                    SpecificDate = a.SpecificDate,
                    IsBooked = a.IsBooked
                }).ToList()
            };

            return Response<NurseProfileDto>.Success(dto);
        }


        // تعديل بيانات البروفايل
        public async Task<Response<NurseProfileDto>> UpdateProfileAsync(string userId, CreateOrUpdateNurseProfileDto dto)
        {
            var profile = await _unitOfWork.NurseProfiles.GetByUserIdAsync(userId);
            if (profile == null)
                return Response<NurseProfileDto>.Fail("Nurse profile not found");

            // تحديث الحقول
            profile.LicenseNumber = dto.LicenseNumber;
            profile.Qualifications = dto.Qualifications;
            profile.Specialties = dto.Specialties;
            profile.Bio = dto.Bio;
            profile.ProfileImagePath = dto.ProfileImageUrl ?? profile.ProfileImagePath;
            profile.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.NurseProfiles.Update(profile);
            await _unitOfWork.CommitAsync();

            // إعادة البيانات المحدثة
            return await GetByUserIdAsync(userId);
        }

    }
}
