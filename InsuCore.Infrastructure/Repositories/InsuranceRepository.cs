using InsuCore.Domain.Entities.Insurances;
using InsuCore.Infrastructure.Instances;

namespace InsuCore.Infrastructure.Repositories
{
    public class InsuranceRepository : DbContextInstance
    {


        public Insurance Save(Insurance insurance) 
        {
                insurance.CreatedAt = DateTime.Now;
                insurance.Reference = Insurance.GenerateCode();
                InsuCoreDbContext.Add(insurance);
                InsuCoreDbContext.SaveChanges();
                return insurance;
        }

        public Insurance GetInsurance(int insuranceId)
        {
            return InsuCoreDbContext.Insurances
                                     .FirstOrDefault(x => x.Id == insuranceId);
        }
    }
}
