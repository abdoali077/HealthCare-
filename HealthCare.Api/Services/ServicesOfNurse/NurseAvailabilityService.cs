using HealthCare.Api.DTOs.NurseAvailability;
using HealthCare.Api.Interfaces;
using HealthCare.Api.Models;
using HealthCare.Api.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HealthCare.Api.Services.ServicesOfNurse
{
    public class NurseAvailabilityService : INurseAvailabilityService
    {
        private readonly IUnitOfWork _unitOfWork;

        public NurseAvailabilityService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// جلب كل الشرائح الزمنية لممرضة معينة
        /// </summary>
        public async Task<IEnumerable<NurseAvailabilityDto>> GetByNurseIdAsync(int nurseId)
        {
            var availabilities = await _unitOfWork.NurseAvailabilities.GetByNurseIdAsync(nurseId);

            return availabilities.Select(a => new NurseAvailabilityDto
            {
                Id = a.Id,
                DayOfWeek = a.DayOfWeek,
                StartTime = a.StartTime,
                EndTime = a.EndTime,
                SpecificDate = a.SpecificDate,
                IsBooked = a.IsBooked
            });
        }

        /// <summary>
        /// إضافة أو تعديل شريحة تفرغ، مع التحقق من duplicates
        /// </summary>
        public async Task<Response<NurseAvailabilityDto>> CreateOrUpdateAsync(int nurseId, CreateOrUpdateAvailabilityDto dto)
        {
            // تحقق من وجود الشريحة مسبقًا
            var exists = await _unitOfWork.NurseAvailabilities.ExistsAsync(
                nurseId, dto.DayOfWeek, dto.StartTime, dto.EndTime, dto.SpecificDate
            );

            if (exists)
                return Response<NurseAvailabilityDto>.Fail("This availability already exists.");

            var availability = new NurseAvailability
            {
                NurseProfileId = nurseId,
                DayOfWeek = dto.DayOfWeek,
                StartTime = dto.StartTime,
                EndTime = dto.EndTime,
                SpecificDate = dto.SpecificDate,
                IsActive = true,
                IsBooked = false
            };

            await _unitOfWork.NurseAvailabilities.AddAsync(availability);
            await _unitOfWork.CommitAsync();

            var resultDto = new NurseAvailabilityDto
            {
                Id = availability.Id,
                DayOfWeek = availability.DayOfWeek,
                StartTime = availability.StartTime,
                EndTime = availability.EndTime,
                SpecificDate = availability.SpecificDate,
                IsBooked = availability.IsBooked
            };

            return Response<NurseAvailabilityDto>.Success(resultDto);
        }

        /// <summary>
        /// جلب الشرائح المتاحة (غير محجوزة) لتاريخ معين
        /// </summary>
        public async Task<IEnumerable<NurseAvailabilityDto>> GetAvailableSlotsAsync(int nurseId, DateTime date)
        {
            var availabilities = await _unitOfWork.NurseAvailabilities.GetAvailableSlotsAsync(nurseId, date);

            // تحويل SpecificDate للتحقق باستخدام DateOnly
            return availabilities
                .Where(a => a.IsActive && !a.IsBooked &&
                            (a.SpecificDate == null || a.SpecificDate == DateOnly.FromDateTime(date)))
                .Select(a => new NurseAvailabilityDto
                {
                    Id = a.Id,
                    DayOfWeek = a.DayOfWeek,
                    StartTime = a.StartTime,
                    EndTime = a.EndTime,
                    SpecificDate = a.SpecificDate,
                    IsBooked = a.IsBooked
                });
        }
    }
}
