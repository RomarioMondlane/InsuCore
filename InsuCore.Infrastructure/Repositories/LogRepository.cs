using InsuCore.Domain.Entities;
using InsuCore.Infrastructure.DBContexts;
using InsuCore.Infrastructure.Instances;

namespace InsuCore.Infrastructure.Repositories
{
    public class LogRepository : DbContextInstance
    {

        public Log Save(string exception, string source)
        {
            var log = new Log { Details = exception, LogType = LogType.Error, Source = source };
            InsuCoreDbContext.Logs.Add(log);
            InsuCoreDbContext.SaveChanges();
            return log;
        }
        public Log Save(Exception exception, string source)
        {
            var log = new Log { Details = exception.ToString(), LogType = LogType.Error, Source = source };
            InsuCoreDbContext.Logs.Add(log);
            InsuCoreDbContext.SaveChanges();
            return log;
        }
    }
}
