using InsuCore.Domain.Entities;
using InsuCore.Infrastructure.Instances;
using Z.EntityFramework.Plus;

namespace InsuCore.Infrastructure.Repositories.Employees
{
    public class EmployeeRoleRepository : DbContextInstance
    {

        public Employee GetEmployeeByRole(int partnerId, int roleId)
        {
            var employee = (from e in InsuCoreDbContext.Employees
                            join er in InsuCoreDbContext.EmployeeRole on e.Id equals er.EmployeeId
                            where er.RoleId == roleId && e.Branch.PartenerId == partnerId
                            select e)
                           .IncludeOptimized(e => e.Branch)
                           .FirstOrDefault();

            return employee;
        }

        public List<EmployeeRole> GetEmployeeRoles(string externalId)
        {
            var eRole = InsuCoreDbContext.EmployeeRole
                                            .IncludeOptimized(er => er.Role)
                                            .IncludeOptimized(er => er.Employee).Where(e => e.Employee.ExternalId == externalId).ToList();
            return eRole;
        }

        public List<EmployeeRole> AddEmployeeRole(string externalId, int roleId)
        {
            var eRole = InsuCoreDbContext.EmployeeRole
                                            .IncludeOptimized(er => er.Role)
                                            .IncludeOptimized(er => er.Employee)
                                            .FirstOrDefault(e => e.Employee.ExternalId == externalId && e.RoleId == roleId);
            if (eRole == null)
            {
                var employee = InsuCoreDbContext.Employees.FirstOrDefault(e => e.ExternalId == externalId);
                var employeeRole = new EmployeeRole
                {
                    EmployeeId = employee.Id,
                    RoleId = roleId
                };
                InsuCoreDbContext.EmployeeRole.Add(employeeRole);
                InsuCoreDbContext.SaveChanges();
            }
            return GetEmployeeRoles(externalId);
        }

        public List<EmployeeRole> RemoveEmployeeRole(string externalId, int roleId)
        {
            // Find the specific EmployeeRole entry to remove
            var employeeRole = InsuCoreDbContext.EmployeeRole
                .IncludeOptimized(er => er.Role)
                .IncludeOptimized(er => er.Employee)
                .FirstOrDefault(er => er.Employee.ExternalId == externalId && er.RoleId == roleId);

            if (employeeRole != null)
            {
                // Remove it from the database
                InsuCoreDbContext.EmployeeRole.Remove(employeeRole);
                InsuCoreDbContext.SaveChanges();
            }

            // Return the updated list of roles
            return GetEmployeeRoles(externalId);
        }
    }
}
