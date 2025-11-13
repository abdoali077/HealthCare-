using HealthCare.Api.AppDbContext;
using HealthCare.Api.Enums;
using HealthCare.Api.Interfaces.INurseRepo;
using HealthCare.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace HealthCare.Api.Implementations.NurseRepo
{
    public class NurseProfileRepository : GenericRepository<NurseProfile>, INurseProfileRepository
    {
        public NurseProfileRepository(HealthCareDbContext context) : base(context) { }

        public async Task<NurseProfile> GetByUserIdAsync(string userId)
        {
            return await _dbSet.Include(n => n.Documents)
                               .FirstOrDefaultAsync(n => n.UserId == userId);
        }

        public async Task<IEnumerable<NurseProfile>> GetPendingVerificationAsync()
        {
            return await _dbSet.Include(n => n.Documents)
                               .Where(n => n.Status == VerificationStatus.PendingVerification)
                               .ToListAsync();
        }
        public IQueryable<NurseProfile> GetAllQueryable()
        {
            return _context.NurseProfiles
                           .Include(n => n.NurseServiceTypes)
                               .ThenInclude(ns => ns.ServiceType)
                           .Include(n => n.Availabilities);
        }

    }
}
