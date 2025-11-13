using HealthCare.Api.Models;

namespace HealthCare.Api.Interfaces.INurseRepo
{
    public interface INurseProfileRepository : IGenericRepository<NurseProfile>
    {
        Task<NurseProfile> GetByUserIdAsync(string userId);
        Task<IEnumerable<NurseProfile>> GetPendingVerificationAsync();
        IQueryable<NurseProfile> GetAllQueryable();

    }
}
