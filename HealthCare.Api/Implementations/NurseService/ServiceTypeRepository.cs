using HealthCare.Api.AppDbContext;
using HealthCare.Api.Interfaces.NurseServicesRepo;
using HealthCare.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace HealthCare.Api.Implementations.NurseService
{
    public class ServiceTypeRepository : GenericRepository<ServiceType>, IServiceTypeRepository
    {
        public ServiceTypeRepository(HealthCareDbContext context) : base(context) { }

        public async Task<ServiceType?> GetByNameAsync(string name)
        {
            return await _dbSet.FirstOrDefaultAsync(s => s.Name == name);
        }

        public async Task<bool> ExistsByNameAsync(string name)
        {
            return await _dbSet.AnyAsync(s => s.Name == name);
        }
    }
}
