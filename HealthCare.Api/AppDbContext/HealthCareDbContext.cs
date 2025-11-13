using HealthCare.Api.EFConfigurations;
using HealthCare.Api.Models;
using HealthCare.Api.Models.Service;
using HealthCare.Api.Models.User;
using HealthCare.Api.Models.User;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace HealthCare.Api.AppDbContext
{
    public class HealthCareDbContext : IdentityDbContext<User>
    {
        public HealthCareDbContext(DbContextOptions<HealthCareDbContext> options)
            : base(options)
        {
        }
        public DbSet<User> Users { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }
        public DbSet<ClientProfile> clientProfile { get; set; }
        public DbSet<NurseProfile> NurseProfiles { get; set; }
        public DbSet<NurseDocument> NurseDocuments { get; set; }
        public DbSet<ServiceRequest> ServiceRequests { get; set; }
        public DbSet<ServiceType> ServiceTypes { get; set; }
        public DbSet<NurseServiceType> NurseServiceTypes { get; set; }
        public DbSet<NurseAvailability> NurseAvailabilities { get; set; }



        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // إعداد العلاقات بين User و RefreshTokens
            builder.Entity<User>()
                .HasMany(u => u.RefreshTokens)
                .WithOne(rt => rt.User)
                .HasForeignKey(rt => rt.UserId);
          
        }
    }
}
