using InsuCore.Domain.Entities;
using InsuCore.Infrastructure.Instances;

namespace InsuCore.Infrastructure.Repositories
{
    public class InsuranceTypeRepository : DbContextInstance
    {

        public List<InsuranceType> GetInsuranceTypes() { 
          
            return InsuCoreDbContext.InsuranceTypes.ToList();
        }
    }
}
