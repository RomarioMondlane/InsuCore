using InsuCore.Domain.Entities.Clients;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InsuCore.Infrastructure.DBContexts.Configurations
{
    public class ClientIdentityDocumentConfiguration : IEntityTypeConfiguration<ClientIdentityDocument>
    {
        public void Configure(EntityTypeBuilder<ClientIdentityDocument> builder)
        {
            builder.HasKey(c => c.Id);
            builder.HasOne(ca => ca.MaritalStatus)
                   .WithMany()
                   .HasForeignKey(ca => ca.MaritalStatusId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
