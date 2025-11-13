using HealthCare.Api.Enums;
using HealthCare.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HealthCare.Api.EFConfigurations
{
    // NurseDocument configuration
    public class NurseDocumentConfiguration : IEntityTypeConfiguration<NurseDocument>
    {
        public void Configure(EntityTypeBuilder<NurseDocument> builder)
        {
            builder.HasKey(d => d.Id);
            builder.Property(d => d.FilePath).IsRequired().HasMaxLength(500);
            builder.Property(d => d.RejectionReason).HasMaxLength(500);
            builder.Property(d => d.Status).HasDefaultValue(DocumentStatus.PendingVerification);
        }
    }
}
