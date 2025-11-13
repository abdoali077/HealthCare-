using HealthCare.Api.AppDbContext;
using HealthCare.Api.Enums;
using HealthCare.Api.Interfaces.INurseRepo;
using HealthCare.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace HealthCare.Api.Implementations.NurseRepo
{
    public class NurseDocumentRepository : GenericRepository<NurseDocument>, INurseDocumentRepository
    {
        public NurseDocumentRepository(HealthCareDbContext context) : base(context) { }

        public async Task<IEnumerable<NurseDocument>> GetByNurseIdAsync(int nurseId)
        {
            return await _dbSet.Where(d => d.NurseProfileId == nurseId).ToListAsync();
        }

        public async Task<IEnumerable<NurseDocument>> GetPendingVerificationAsync()
        {
            return await _dbSet.Where(d => d.Status == DocumentStatus.PendingVerification)
                               .ToListAsync();
        }
    }
}
