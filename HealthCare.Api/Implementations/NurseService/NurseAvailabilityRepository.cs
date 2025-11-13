using HealthCare.Api.AppDbContext;
using HealthCare.Api.Interfaces.NurseServicesRepo;
using HealthCare.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace HealthCare.Api.Implementations.NurseService
{
    public class NurseAvailabilityRepository : GenericRepository<NurseAvailability>, INurseAvailabilityRepository
    {
        public NurseAvailabilityRepository(HealthCareDbContext context) : base(context) { }

        public async Task<IEnumerable<NurseAvailability>> GetByNurseIdAsync(int nurseId)
        {
            return await _dbSet.Where(a => a.NurseProfileId == nurseId).ToListAsync();
        }

        public async Task<IEnumerable<NurseAvailability>> GetAvailableSlotsAsync(int nurseId, DateTime date)
        {
            var dateOnly = DateOnly.FromDateTime(date);
            return await _dbSet.Where(a => a.NurseProfileId == nurseId
                                           && a.IsActive
                                           && !a.IsBooked
                                           && (a.SpecificDate == null || a.SpecificDate == dateOnly))
                               .ToListAsync();
        }

        public async Task<bool> ExistsAsync(int nurseId, DayOfWeek dayOfWeek, TimeSpan start, TimeSpan end, DateOnly? specificDate)
        {
            return await _dbSet.AnyAsync(a => a.NurseProfileId == nurseId
                                             && a.DayOfWeek == dayOfWeek
                                             && a.StartTime == start
                                             && a.EndTime == end
                                             && a.SpecificDate == specificDate);
        }
        public async Task<NurseAvailability?> GetAvailableSlotAsync(string nurseId, DayOfWeek day, TimeSpan time, DateTime specificDate)
        {
            return await _context.NurseAvailabilities
                .Where(a => a.NurseProfile.UserId == nurseId &&
                            a.IsActive && !a.IsBooked &&
                            a.DayOfWeek == day &&
                            a.StartTime <= time && a.EndTime > time &&
                            (a.SpecificDate == null || a.SpecificDate == DateOnly.FromDateTime(specificDate)))
                .FirstOrDefaultAsync();
        }

    }
}
