using HealthCare.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HealthCare.Api.EFConfigurations
{
    public class ClientProfileConfiguration : IEntityTypeConfiguration<ClientProfile>
    {
        public void Configure(EntityTypeBuilder<ClientProfile> builder)
        {
            // Primary Key
            builder.HasKey(c => c.Id);

            // Fields
            builder.Property(c => c.FullName)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(c => c.PhoneNumber)
                   .HasMaxLength(20);

            builder.Property(c => c.Address)
                   .HasMaxLength(500);

            builder.Property(c => c.ProfileImagePath)
                   .HasMaxLength(500);

            // Timestamps
            builder.Property(c => c.CreatedAt)
                   .HasDefaultValueSql("GETUTCDATE()");

            builder.Property(c => c.UpdatedAt)
                   .ValueGeneratedOnAddOrUpdate()
                   .HasDefaultValueSql("GETUTCDATE()");
        }
    }
}
