using HealthCare.Api.Models;

namespace HealthCare.Api.Interfaces.INurseRepo
{
    public interface INurseDocumentRepository : IGenericRepository<NurseDocument>
    {
        Task<IEnumerable<NurseDocument>> GetByNurseIdAsync(int nurseId);
        Task<IEnumerable<NurseDocument>> GetPendingVerificationAsync();
    }
}
