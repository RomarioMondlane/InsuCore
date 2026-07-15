using InsuCore.Domain.Entities;
using InsuCore.Domain.Entities.Clients;
using InsuCore.Domain.Entities.Insurances;
using InsuCore.Domain.Entities.PaymentConfig;
using Microsoft.EntityFrameworkCore;

namespace InsuCore.Infrastructure.DBContexts
{
    public class InsuCoreDbContext : DbContext
    {
        public InsuCoreDbContext(DbContextOptions<InsuCoreDbContext> options) : base(options) { }
        
        public DbSet<Client> Clients { get; set; }
        public DbSet<Partner> Partners { get; set; }
        public DbSet<Employee> Employees { get; set; } 
        public DbSet<AppConfiguration> AppConfigurations { get; set; }
        public DbSet<DocumentType> DocumentTypes { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<PaymentChannel> PaymentChannels { get; set; }
        public DbSet<PaymentMode> PaymentModes { get; set; }
        public DbSet<Insurance> Insurances { get; set; }
        public DbSet<Branch> Branches { get; set; }
        public DbSet<ClientIdentityDocument> ClientIdentityDocuments { get; set; }
        public DbSet<Log> Logs { get; set; }
        public DbSet<InsuranceType> InsuranceTypes { get; set; }

        public DbSet<ClientDocumentMetadata> ClientDocumentMetadata { get; set; }
        public DbSet<EmployeeRole> EmployeeRole { get; set; }
        public DbSet<Profession> Professions { get; set; }

        public DbSet<Occupation> Occupations { get; set; }

        public DbSet<PhoneNumber> PhoneNumbers { get; set; }
       
        public DbSet<DegreeTitle> DegreeTitles { get; set; }
        public DbSet<Nationality> Nationalities { get; set; }
        public DbSet<ClientSegment>  ClientSegments { get; set; }
        public DbSet<Province> Provinces { get; set; }
        public DbSet<District> Districts { get; set; }
        public DbSet<RelationshipDegree> RelationshipDegrees { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<DocumentCategory> DocumentCategories { get; set; }
        public DbSet<RequestLog> RequestLogs { get; set; }
        public DbSet<ClientAddress> ClientAddresses { get; set; }

        

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Payment>().HasKey(x => x.Id);
            modelBuilder.Entity<PaymentChannel>().HasKey(x => x.Id);
            modelBuilder.Entity<PaymentMode>().HasKey(x => x.Id);
            
            modelBuilder.Entity<Profession>().HasKey(x => x.Id);
            modelBuilder.Entity<AppConfiguration>().HasKey(x => x.Id);
            modelBuilder.Entity<Occupation>().HasKey(x => x.Id);
            modelBuilder.Entity<PhoneNumber>().HasKey(x => x.Id);
            modelBuilder.Entity<DegreeTitle>().HasKey(x => x.Id);
            modelBuilder.Entity<Nationality>().HasKey(x => x.Id);
            modelBuilder.Entity<Province>().HasKey(x => x.Id);
            modelBuilder.Entity<ClientAddress>().HasKey(x => x.Id);
            modelBuilder.Entity<District>().HasKey(x => x.Id);
            modelBuilder.Entity<ClientIdentityDocument>()
              .HasIndex(d => new { d.Number});
            modelBuilder.Entity<District>()
                                            .HasOne(p => p.Province)
                                            .WithMany()
                                            .HasForeignKey(p => p.ProvinceId)
                                            .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<RelationshipDegree>().HasKey(x => x.Id);
            modelBuilder.Entity<Role>().HasKey(x => x.Id);
            modelBuilder.Entity<DocumentCategory>().HasKey(x => x.Id);
            modelBuilder.Entity<RequestLog>().HasKey(x => x.Id);

            modelBuilder.Entity<ClientIdentityDocument>()
                                             .HasOne(d => d.DocumentType)
                                             .WithMany()  
                                             .HasForeignKey(d => d.DocumentTypeId)
                                             .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<EmployeeRole>()
           .HasKey(er => new { er.EmployeeId, er.RoleId });

            modelBuilder.Entity<EmployeeRole>()
                .HasOne(er => er.Employee)
                .WithMany(e => e.EmployeeRoles)
                .HasForeignKey(er => er.EmployeeId);

            modelBuilder.Entity<EmployeeRole>()
                .HasOne(er => er.Role)
                .WithMany() // unidirectional, Role has no navigation back
                .HasForeignKey(er => er.RoleId);

            modelBuilder.ApplyConfigurationsFromAssembly(
                typeof(InsuCoreDbContext).Assembly
            );

        }
    }
}