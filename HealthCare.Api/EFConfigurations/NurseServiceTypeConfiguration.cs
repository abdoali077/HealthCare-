using HealthCare.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HealthCare.Api.EFConfigurations
{
    public class NurseServiceTypeConfiguration : IEntityTypeConfiguration<NurseServiceType>
    {
        public void Configure(EntityTypeBuilder<NurseServiceType> builder)
        {
            builder.HasKey(x => new { x.NurseProfileId, x.ServiceTypeId });

            builder.HasOne(x => x.NurseProfile)
                   .WithMany(n => n.NurseServiceTypes)
                   .HasForeignKey(x => x.NurseProfileId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.ServiceType)
                   .WithMany(s => s.NurseServiceTypes)
                   .HasForeignKey(x => x.ServiceTypeId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.Property(x => x.Price).HasColumnType("decimal(18,2)");
        }
    }
}
