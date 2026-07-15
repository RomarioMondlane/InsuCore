using InsuCore.Domain.Entities.Clients;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InsuCore.Infrastructure.DBContexts.Configurations
{
    public class ClientDocumentMetadataConfiguration : IEntityTypeConfiguration<ClientDocumentMetadata>
    {
        public void Configure(
            EntityTypeBuilder<ClientDocumentMetadata> builder)
        {
            builder.HasKey(x => x.Id);
            builder.HasKey(e => e.Id);

            builder.Property(e => e.Data)
                  .IsRequired();


            builder.HasOne(e => e.Client)
                  .WithMany(c => c.ClientDocuments)
                  .HasForeignKey(e => e.ClientId)
                  .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(e => e.DocumentType)
                  .WithMany()
                  .HasForeignKey(e => e.DocumentTypeId)
                  .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
