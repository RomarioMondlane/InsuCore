using InsuCore.Infrastructure.DBContexts;

namespace InsuCore.Infrastructure.Instances
{
    public class DbContextInstance
    {
        protected InsuCoreDbContext InsuCoreDbContext = new InsuCoreDbContextFactory().CreateDbContext();
    }
}
