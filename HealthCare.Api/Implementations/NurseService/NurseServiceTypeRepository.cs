using HealthCare.Api.AppDbContext;
using HealthCare.Api.Interfaces.NurseServicesRepo;
using HealthCare.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace HealthCare.Api.Implementations.NurseService
{
    public class NurseServiceTypeRepository : GenericRepository<NurseServiceType>, INurseServiceTypeRepository
    {
        public NurseServiceTypeRepository(HealthCareDbContext context) : base(context) { }

        public async Task<IEnumerable<NurseServiceType>> GetByNurseIdAsync(int nurseId)
        {
            return await _dbSet.Include(n => n.ServiceType)
                               .Where(n => n.NurseProfileId == nurseId)
                               .ToListAsync();
        }

        public async Task<IEnumerable<NurseServiceType>> GetByServiceTypeIdAsync(int serviceTypeId)
        {
            return await _dbSet.Include(n => n.NurseProfile)
                               .Include(n => n.ServiceType) // added for details
                               .Where(n => n.ServiceTypeId == serviceTypeId)
                               .ToListAsync();
        }
    }
}
