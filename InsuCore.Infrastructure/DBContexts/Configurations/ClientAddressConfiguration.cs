using InsuCore.Domain.Entities.Clients;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InsuCore.Infrastructure.DBContexts.Configurations
{
    public class ClientAddressConfiguration : IEntityTypeConfiguration<ClientAddress>
    {
        public void Configure(EntityTypeBuilder<ClientAddress> builder)
        {
            builder.HasKey(ca => ca.Id);

            builder.Property(ca => ca.Street)
                   .HasMaxLength(200)
                   .IsRequired();

            builder.Property(ca => ca.HouseNumber)
                   .HasMaxLength(50)
                   .IsRequired();


            // ClientAddress -> District
            builder.HasOne(ca => ca.District)
                   .WithMany()
                   .HasForeignKey(ca => ca.DistrictId)
                   .OnDelete(DeleteBehavior.Restrict);
             
           
        }
    }
}
