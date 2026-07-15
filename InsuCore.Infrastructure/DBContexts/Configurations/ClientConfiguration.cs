using InsuCore.Domain.Entities.Clients;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Reflection.Emit;

namespace InsuCore.Infrastructure.DBContexts.Configurations
{
    public class ClientConfiguration
    : IEntityTypeConfiguration<Client>
    {
        public void Configure(
            EntityTypeBuilder<Client> builder)
        {
            builder.HasKey(c => c.Id);

            builder.Property(c => c.ClientCode)
                .HasMaxLength(30)
                .IsRequired();

            builder.Property(c => c.FirstName)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(c => c.LastName)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(c => c.NUIT)
                .HasMaxLength(9)
                .IsRequired();


            // Client -> Occupation
            builder.HasOne(c => c.Occupation)
                .WithMany()
                .HasForeignKey(c => c.OccupationId)
                .OnDelete(DeleteBehavior.Restrict);


            // Client -> Profession
            builder.HasOne(c => c.Profession)
                .WithMany()
                .HasForeignKey(c => c.ProfessionId)
                .OnDelete(DeleteBehavior.Restrict);


            // Client -> Nationality
            builder.HasOne(c => c.Nationality)
                .WithMany()
                .HasForeignKey(c => c.NationalityId)
                .OnDelete(DeleteBehavior.Restrict);


            // Client -> DegreeTitle
            builder.HasOne(c => c.DegreeTitle)
                .WithMany()
                .HasForeignKey(c => c.DegreeTitleId)
                .OnDelete(DeleteBehavior.Restrict);


            // Client -> BirthDistrict
            builder.HasOne(c => c.BirthDistrict)
                .WithMany()
                .HasForeignKey(c => c.BirthDistrictId)
                .OnDelete(DeleteBehavior.Restrict);


            // Client -> ClientSegment
            builder.HasOne(c => c.ClientSegment)
                .WithMany()
                .HasForeignKey(c => c.ClientSegmentId)
                .OnDelete(DeleteBehavior.Restrict);

             

            // Client -> Creator (Employee)
            builder.HasOne(c => c.Creator)
                .WithMany()
                .HasForeignKey(c => c.CreatorId)
                .OnDelete(DeleteBehavior.Restrict);

            builder
               .HasOne(c => c.ClientIdentityDocument)
               .WithOne(l => l.Client)
               .HasForeignKey<ClientIdentityDocument>(l => l.ClientId)
               .OnDelete(DeleteBehavior.Cascade);

            // Client -> ModifiedBy (Employee)
            builder.HasOne(c => c.ModifiedBy)
                .WithMany()
                .HasForeignKey(c => c.ModifiedById)
                .OnDelete(DeleteBehavior.Restrict);


            // Client -> ClientAddress
            builder.HasOne(c => c.ClientAddress)
                .WithMany()
                .HasForeignKey(c => c.ClientAddressId)
                .OnDelete(DeleteBehavior.Cascade);


            // Client -> PhoneNumbers
            builder.HasMany(c => c.PhoneNumbers)
                .WithOne(p => p.Client)
                .HasForeignKey(p => p.ClientId)
                .OnDelete(DeleteBehavior.Cascade);


            // Client -> Documents
            builder.HasMany(c => c.ClientDocuments)
                .WithOne(d => d.Client)
                .HasForeignKey(d => d.ClientId)
                .OnDelete(DeleteBehavior.Cascade);
            builder.Property(c => c.Status)
            .HasConversion<string>()
            .HasMaxLength(30);
        }
    }
}
