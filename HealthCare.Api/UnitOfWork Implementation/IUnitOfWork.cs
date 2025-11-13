using HealthCare.Api.Interfaces.IClientRepo;
using HealthCare.Api.Interfaces.INurseRepo;
using HealthCare.Api.Interfaces.IserviceRequestServices;
using HealthCare.Api.Interfaces.NurseServicesRepo;

namespace HealthCare.Api.Interfaces
{
    // UnitOfWork لتجميع كل الـ repositories وتنفيذ SaveChanges بشكل موحد
    public interface IUnitOfWork : IDisposable
    {
        IUserRepository Users { get; }
        // Nurse Repositories
        
        INurseServiceTypeRepository NurseServiceTypes { get; }
        INurseAvailabilityRepository NurseAvailabilities { get; }
        IServiceTypeRepository ServiceTypes { get; }


        INurseProfileRepository NurseProfiles { get; }
        INurseDocumentRepository NurseDocuments { get; }
        IClientProfileRepository ClientProfiles { get; }
        IServiceRequestRepository ServiceRequests { get; }

        Task<int> CommitAsync(); // يحفظ كل التغييرات في DB
    }
}
