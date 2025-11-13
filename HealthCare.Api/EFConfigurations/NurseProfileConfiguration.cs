using HealthCare.Api.Enums;
using HealthCare.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HealthCare.Api.EFConfigurations
{
    public class NurseProfileConfiguration : IEntityTypeConfiguration<NurseProfile>
    {
        public void Configure(EntityTypeBuilder<NurseProfile> builder)
        {
            builder.HasKey(n => n.Id);

            builder.Property(n => n.LicenseNumber).HasMaxLength(50);
            builder.Property(n => n.Qualifications).HasMaxLength(500);
            builder.Property(n => n.Specialties).HasMaxLength(500);
            builder.Property(n => n.Bio).HasMaxLength(1000);
            builder.Property(n => n.Status).HasDefaultValue(VerificationStatus.PendingVerification);

            // UpdatedAt يتحدث تلقائيًا عند التعديل
            builder.Property(n => n.UpdatedAt)
                   .ValueGeneratedOnAddOrUpdate()
                   .HasDefaultValueSql("GETUTCDATE()");

            builder.HasMany(n => n.Documents)
                   .WithOne(d => d.NurseProfile)
                   .HasForeignKey(d => d.NurseProfileId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
