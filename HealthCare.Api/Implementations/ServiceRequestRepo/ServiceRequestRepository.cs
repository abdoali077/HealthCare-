using HealthCare.Api.AppDbContext;
using HealthCare.Api.Enums;
using HealthCare.Api.Interfaces.IserviceRequestServices;
using HealthCare.Api.Models.Service;
using Microsoft.EntityFrameworkCore;

namespace HealthCare.Api.Implementations.ServiceRequestRepo
{
    public class ServiceRequestRepository : GenericRepository<ServiceRequest>, IServiceRequestRepository
    {
        public ServiceRequestRepository(HealthCareDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<ServiceRequest>> GetByStatusAsync(ServiceRequestStatus status)
        {
            return await _dbSet.Where(sr => sr.Status == status)
                               .Include(sr => sr.User)
                               .Include(sr => sr.Nurse)
                               .ToListAsync();
        }

        public async Task<IEnumerable<ServiceRequest>> GetByUserIdAsync(string userId)
        {
            return await _dbSet.Where(sr => sr.UserId == userId)
                               .Include(sr => sr.Nurse)
                               .ToListAsync();
        }

        public async Task<IEnumerable<ServiceRequest>> GetByNurseIdAsync(string nurseId)
        {
            return await _dbSet.Where(sr => sr.NurseId == nurseId)
                               .Include(sr => sr.User)
                               .ToListAsync();
        }
    }
}
