using InsuCore.Domain.Entities;
using InsuCore.Domain.Entities.Clients;
using InsuCore.Domain.Entities.PaymentConfig;
using InsuCore.Infrastructure.Instances;
using InsuCore.Shared.Models;

namespace InsuCore.Infrastructure.Repositories
{
    public class SelectRepository : DbContextInstance
    {


        public List<Occupation> GetOccupations()
        {

            return InsuCoreDbContext.Occupations.OrderBy(x => x.Name).ToList();
        }
        
        public List<PaymentChannel> PaymentChannels()
        {

            return InsuCoreDbContext.PaymentChannels.OrderBy(x => x.Name).ToList();
        }
        

         


        public List<PaymentMode> PaymentModes()
        {

            return InsuCoreDbContext.PaymentModes.OrderBy(x => x.Name).ToList();
        }

        public List<DegreeTitle> GetDegreeTitles()
        {

            return InsuCoreDbContext.DegreeTitles.OrderBy(x => x.Name).ToList();
        }
        
        public List<Partner> GetPartners()
        {
            return InsuCoreDbContext.Partners.OrderBy(x => x.Name).ToList();
        }
        public List<InsuranceType> GetInsuranceType()
        {
            return InsuCoreDbContext.InsuranceTypes.OrderBy(x => x.Name).ToList();
        }
         
        public List<Profession> GetProfessions()
        {
            return InsuCoreDbContext.Professions.OrderBy(x => x.Name).ToList();
        }
        public List<Nationality> GetNationalities()
        {
            return InsuCoreDbContext.Nationalities.OrderBy(x => x.Name).ToList();
        }
        public List<Province> GetProvinces()
        {
            return InsuCoreDbContext.Provinces.OrderBy(x => x.Name).ToList();
        }
        public List<District> GetDistricts(int provinceId)
        {
            return InsuCoreDbContext.Districts.Where(d => d.ProvinceId == provinceId).OrderBy(x => x.Name).ToList();

        }
        public List<RelationshipDegree> GetRelationshipDegrees()
        {
            return InsuCoreDbContext.RelationshipDegrees.Where(x => x.Name != "N/A" || x.Name != "Recursos Humanos").OrderBy(x => x.Name).ToList();
        }
        //TO-DO REMANAME
        public List<DocumentType> GetDocumentTypes()
        {
            return InsuCoreDbContext.DocumentTypes.Where(x => x.Loadable && x.DocumentCategoryId == 2).OrderBy(x => x.Name).ToList();
        }
        public List<ClientSegment> ClientSegments()
        {
            return InsuCoreDbContext.ClientSegments.OrderBy(x => x.Name).ToList();
        }
        public List<InsuranceType> GetInsuranceTypes()
        {

            return InsuCoreDbContext.InsuranceTypes.OrderBy(x => x.Name).ToList();

        }

    }
}
