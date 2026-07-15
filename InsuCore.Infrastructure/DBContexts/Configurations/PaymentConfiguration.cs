using InsuCore.Domain.Entities.PaymentConfig;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InsuCore.Infrastructure.DBContexts.Configurations
{
    public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
    {
        public void Configure(EntityTypeBuilder<Payment> builder)
        {
            builder
                  .HasOne(x => x.PaymentChannel)
                  .WithMany()
                  .HasForeignKey(x => x.PaymentChannelId);
        }
    }
}
