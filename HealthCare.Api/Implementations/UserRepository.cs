using HealthCare.Api.AppDbContext;
using HealthCare.Api.Interfaces;
using HealthCare.Api.Models.User;
using Microsoft.EntityFrameworkCore;

namespace HealthCare.Api.Implementations
{
    // User Repository implementation مع وظائف خاصة بالـ User
    public class UserRepository : GenericRepository<User>,IUserRepository
    {
        public UserRepository(HealthCareDbContext context) : base(context) { }
        public async Task<User> GetByEmailAsync(string email)
        {
            return await _dbSet.FirstOrDefaultAsync(u => u.Email == email);
        }
    }

}
