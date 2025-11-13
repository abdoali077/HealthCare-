using HealthCare.Api.Models;

namespace HealthCare.Api.Interfaces.IClientRepo
{
    public interface IClientProfileRepository : IGenericRepository<ClientProfile>
    {
        Task<ClientProfile> GetByUserIdAsync(string userId);
    }
}
