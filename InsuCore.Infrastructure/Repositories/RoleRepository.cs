using InsuCore.Domain.Entities;
using InsuCore.Infrastructure.Instances;

namespace InsuCore.Infrastructure.Repositories
{
    public class RoleRepository : DbContextInstance
    {


        public List<Role> GetRoles()
        {
            return InsuCoreDbContext.Roles
                .ToList();
        }
    }
}
