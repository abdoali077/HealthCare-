using HealthCare.Api.AppDbContext;
using HealthCare.Api.Implementations.ClientRepo;
using HealthCare.Api.Implementations.NurseRepo;
using HealthCare.Api.Implementations.NurseService;
using HealthCare.Api.Implementations.ServiceRequestRepo;
using HealthCare.Api.Interfaces;
using HealthCare.Api.Interfaces.IClientRepo;
using HealthCare.Api.Interfaces.INurseRepo;
using HealthCare.Api.Interfaces.IserviceRequestServices;
using HealthCare.Api.Interfaces.NurseServicesRepo;
using HealthCare.Api.Models.User;
using HealthCare.Api.Services.NurseService;

namespace HealthCare.Api.Implementations
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly HealthCareDbContext _context;
        private IUserRepository? _users;
        private INurseProfileRepository _nurseProfiles;
        private INurseDocumentRepository _nurseDocuments;
        private IClientProfileRepository _clientProfiles;
        private IServiceRequestRepository? _serviceRequests; 
        private INurseAvailabilityRepository? _nurseAvailabilities;
        private INurseServiceTypeRepository? _nurseServiceTypeRepository;
        private IServiceTypeRepository? _serviceTypes;

        public UnitOfWork(HealthCareDbContext context )
        {
         _context = context;
        }

        public IUserRepository Users =>
         _users ??= new UserRepository(_context);
        public INurseProfileRepository NurseProfiles => _nurseProfiles ??= new NurseProfileRepository(_context);
        public INurseDocumentRepository NurseDocuments => _nurseDocuments ??= new NurseDocumentRepository(_context);
        public IClientProfileRepository ClientProfiles => _clientProfiles ??= new ClientProfileRepository(_context);
        public IServiceRequestRepository ServiceRequests => 
            _serviceRequests ??= new ServiceRequestRepository(_context);
        public INurseAvailabilityRepository NurseAvailabilities =>
            _nurseAvailabilities ??= new NurseAvailabilityRepository(_context);
        public IServiceTypeRepository ServiceTypes =>
            _serviceTypes ??= new ServiceTypeRepository(_context);
        public INurseServiceTypeRepository NurseServiceTypes =>
            _nurseServiceTypeRepository ??= new NurseServiceTypeRepository(_context);

        public async Task<int> CommitAsync()
        {
            return await  _context.SaveChangesAsync();
        }
        public void Dispose()
        {
            _context.Dispose();
        }


    }
}
