using FluentEmail.Core;
using FluentEmail.Smtp;
using FluentValidation;
using HealthCare.Api.AppDbContext;
using HealthCare.Api.Implementations;
using HealthCare.Api.Implementations.ClientRepo;
using HealthCare.Api.Implementations.NurseRepo;
using HealthCare.Api.Implementations.NurseService;
using HealthCare.Api.Implementations.ServiceRequestRepo;
using HealthCare.Api.Interfaces;
using HealthCare.Api.Interfaces.IClientRepo;
using HealthCare.Api.Interfaces.INurseRepo;
using HealthCare.Api.Interfaces.IserviceRequestServices;
using HealthCare.Api.Interfaces.NurseServicesRepo;
using HealthCare.Api.Services.AuthServices;
using HealthCare.Api.Services.ClientServices;
using HealthCare.Api.Services.NurseService;
using HealthCare.Api.Services.ServiceRequestServices;
using HealthCare.Api.Services.ServicesOfNurse;
using HealthCare.Api.Validators;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using FluentValidation;



namespace HealthCare.Api.Extenstions
{
    public static class DataAccessServiceCollectionExtensions
    {
        // ---------------- Database ----------------
        public static IServiceCollection AddDatabase(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<HealthCareDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));
            return services;
        }

        // ---------------- Repositories ----------------
        public static IServiceCollection AddRepositories(this IServiceCollection services)
        {
            // Generic Repository
            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

            // Specific Repositories
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<INurseProfileRepository, NurseProfileRepository>();
            services.AddScoped<INurseDocumentRepository, NurseDocumentRepository>();
            services.AddScoped<IClientProfileRepository, ClientProfileRepository>();

            // Nurse-specific Repos
            services.AddScoped<INurseAvailabilityRepository, NurseAvailabilityRepository>();
            services.AddScoped<INurseServiceTypeRepository, NurseServiceTypeRepository>();

            // Service Requests
            services.AddScoped<IServiceRequestRepository, ServiceRequestRepository>();

            return services;
        }

        // ---------------- UnitOfWork ----------------
        public static IServiceCollection AddUnitOfWork(this IServiceCollection services)
        {
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            return services;
        }

        // ---------------- Application Services ----------------
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddMemoryCache();

            // Core Services
            services.AddScoped<IEmailService, EmailService>();

            // Auth
            services.AddScoped<IAuthService, AuthService>();

            // Nurse + Client Services
            services.AddScoped<INurseProfileService, NurseProfileService>();
            services.AddScoped<INurseDocumentService, NurseDocumentService>();
            services.AddScoped<IClientProfileService, ClientProfileService>();

            // Nurse Availability + Services
            services.AddScoped<INurseAvailabilityService, NurseAvailabilityService>();
           

            // Search & Filtering
            services.AddScoped<INurseSearchService, NurseSearchService>();

            // Service Requests
            services.AddScoped<IServiceRequestService, ServiceRequestService>();

            return services;
        }

        // ---------------- Validators ----------------
        //public static IServiceCollection AddValidatorsSetup(this IServiceCollection services)
        //{
        //    services.AddValidatorsFromAssemblyContaining<CreateOrUpdateAvailabilityDtoValidator>();
        //    services.AddValidatorsFromAssemblyContaining<NurseSearchFilterDtoValidator>();
        //    services.AddValidatorsFromAssemblyContaining<CreateServiceTypeDtoValidator>();
        //    services.AddValidatorsFromAssemblyContaining<RegisterRequestValidator>();


        //    return services;
        //}

        // ---------------- Combine All ----------------
        public static IServiceCollection AddAllDataAccessServices(this IServiceCollection services, IConfiguration configuration)
        {
            return services
                .AddDatabase(configuration)
                .AddRepositories()
                .AddUnitOfWork()
                .AddApplicationServices();
                
        }
    }
}
