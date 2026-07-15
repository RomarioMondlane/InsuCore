using Microsoft.EntityFrameworkCore.Design;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace InsuCore.Infrastructure.DBContexts
{

    public class InsuCoreDbContextFactory : IDesignTimeDbContextFactory<InsuCoreDbContext>
    {
        public InsuCoreDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<InsuCoreDbContext>();

            // Load configuration
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            // Fetch the connection string
            var connectionString = configuration.GetConnectionString("DefaultConnection");
            if (string.IsNullOrEmpty(connectionString))
            {
                throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
            }

            // Use SQL Server
            optionsBuilder.UseSqlServer(connectionString);

            return new InsuCoreDbContext(optionsBuilder.Options);
        }

        public InsuCoreDbContext CreateDbContext()
        {
            var optionsBuilder = new DbContextOptionsBuilder<InsuCoreDbContext>();

            // Load configuration
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            // Fetch the connection string
            var connectionString = configuration.GetConnectionString("DefaultConnection");
            if (string.IsNullOrEmpty(connectionString))
            {
                throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
            }

            // Use SQL Server
            optionsBuilder.UseSqlServer(connectionString);

            return new InsuCoreDbContext(optionsBuilder.Options);
        }


        public static string GetConnectionString()
        {

            var configuration = new ConfigurationBuilder()
               .SetBasePath(Directory.GetCurrentDirectory())
               .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
               .Build();

            // Fetch the connection string
            var connectionString = configuration.GetConnectionString("DefaultConnection");
            if (string.IsNullOrEmpty(connectionString))
            {
                throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
            }
            return connectionString;
        }
    }

}
