using HealthCare.Api.Enums;
using HealthCare.Api.Models.Service;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HealthCare.Api.EFConfigurations
{
    public class ServiceRequestConfiguration : IEntityTypeConfiguration<ServiceRequest>
    {
        public void Configure(EntityTypeBuilder<ServiceRequest> builder)
        {
            builder.HasKey(sr => sr.Id);

            builder.Property(sr => sr.Address)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(sr => sr.Price)
                .HasColumnType("decimal(18,2)");

            builder.Property(sr => sr.Status)
                .HasDefaultValue(ServiceRequestStatus.PendingAdminApproval);

            builder.Property(sr => sr.CreatedAt)
                .HasDefaultValueSql("GETUTCDATE()");

            builder.Property(sr => sr.UpdatedAt)
                .HasDefaultValueSql("GETUTCDATE()");

            builder.HasOne(sr => sr.User)
                .WithMany()
                .HasForeignKey(sr => sr.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(sr => sr.Nurse)
                .WithMany()
                .HasForeignKey(sr => sr.NurseId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
