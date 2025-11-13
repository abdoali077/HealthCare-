using HealthCare.Api.AppDbContext;
using HealthCare.Api.Interfaces.IClientRepo;
using HealthCare.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace HealthCare.Api.Implementations.ClientRepo
{
    public class ClientProfileRepository : GenericRepository<ClientProfile>, IClientProfileRepository
    {
        public ClientProfileRepository(HealthCareDbContext context) : base(context) { }

        public async Task<ClientProfile> GetByUserIdAsync(string userId)
        {
            return await _dbSet.FirstOrDefaultAsync(c => c.UserId == userId);
        }
    }
}
