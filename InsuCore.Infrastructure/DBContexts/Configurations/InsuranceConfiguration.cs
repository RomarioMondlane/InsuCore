using InsuCore.Domain.Entities.Insurances;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InsuCore.Infrastructure.DBContexts.Configurations
{
    public class InsuranceConfiguration : IEntityTypeConfiguration<Insurance>
    {
        public void Configure(EntityTypeBuilder<Insurance> builder)
        {
            builder.HasKey(ca => ca.Id);
            builder.HasOne(x => x.CreatedBy)
            .WithMany()
            .HasForeignKey(x => x.CreatedById)
            .IsRequired(false);

            
            builder
              .HasOne(x => x.InsuranceType)
              .WithMany()
              .HasForeignKey(x => x.InsuranceTypeId);

            builder
              .HasOne(x => x.PaymentMode)
              .WithMany()
              .HasForeignKey(x => x.PaymentModeId);
        } 
    }
}
