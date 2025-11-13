using HealthCare.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HealthCare.Api.EFConfigurations
{
    public class NurseAvailabilityConfiguration : IEntityTypeConfiguration<NurseAvailability>
    {
        public void Configure(EntityTypeBuilder<NurseAvailability> builder)
        {
            builder.HasKey(a => a.Id);

            builder.Property(a => a.StartTime).IsRequired();
            builder.Property(a => a.EndTime).IsRequired();

            builder.HasOne(a => a.NurseProfile)
                   .WithMany(n => n.Availabilities)
                   .HasForeignKey(a => a.NurseProfileId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.Property(a => a.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
            builder.Property(a => a.UpdatedAt).HasDefaultValueSql("GETUTCDATE()");
        }
    }
}
