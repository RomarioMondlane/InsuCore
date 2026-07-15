using InsuCore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InsuCore.Infrastructure.DBContexts.Configurations
{
    public class BranchConfiguration : IEntityTypeConfiguration<Branch>
    
    {
        public void Configure(
            EntityTypeBuilder<Branch> builder)
        {

            builder.HasKey(x => x.Id);
            builder
               .HasOne(b => b.Partener)
               .WithMany(p => p.Branches)
               .HasForeignKey(b => b.PartenerId)
               .OnDelete(DeleteBehavior.Restrict);



        }
        }
}
