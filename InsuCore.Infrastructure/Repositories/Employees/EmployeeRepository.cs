using InsuCore.Domain.Entities;
using InsuCore.Infrastructure.Instances;
using Z.EntityFramework.Plus;

namespace InsuCore.Infrastructure.Repositories.Employees
{
    public class EmployeeRepository : DbContextInstance
    {
        public Employee? GetEmployee(string externaId)
        {
            return InsuCoreDbContext.Employees
                                       .IncludeOptimized(x => x.Branch)
                                      .IncludeOptimized(x => x.EmployeeRoles)
                                      .IncludeOptimized(x => x.EmployeeRoles.Select(r => r.Role))
                                      .FirstOrDefault(x => x.ExternalId == externaId);
        }

        public Employee? GetEmployeeById(int id)
        {
            return InsuCoreDbContext.Employees.IncludeOptimized(e => e.Branch).FirstOrDefault(x => x.Id == id);
        }
        public Employee setEmployeeStatus(int id, string status)
        {

            var employee = InsuCoreDbContext.Employees.FirstOrDefault(x => x.Id == id);
            employee.Status = status;
            employee.UpdatedAt = DateTime.Now;
            InsuCoreDbContext.SaveChanges();
            return employee;
        }
    }
}
