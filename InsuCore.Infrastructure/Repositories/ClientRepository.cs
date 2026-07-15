using InsuCore.Domain.Entities.Clients;
using InsuCore.Infrastructure.Instances;
using Z.EntityFramework.Plus;

namespace InsuCore.Infrastructure.Repositories
{
    public class ClientRepository : DbContextInstance
    {



        public Client? Save(Client client) {

            client.ClientCode = Client.GenerateClientCode();
            InsuCoreDbContext.Clients.Add(client);
            InsuCoreDbContext.SaveChanges();
            return GetClient(client.Id);
       }


        public List<Client> GetClients()
        {

            return InsuCoreDbContext.Clients.IncludeOptimized(x=>x.ClientAddress)
                                            .IncludeOptimized(x => x.BirthDistrict)
                                            .IncludeOptimized(x => x.BirthDistrict.Province)
                                            //.IncludeOptimized(x => x.ClientDocuments)

                                            .IncludeOptimized(x => x.DegreeTitle)
                                            .IncludeOptimized(x => x.ClientSegment)
                                            .IncludeOptimized(x => x.ClientIdentityDocument)
                                            .IncludeOptimized(x => x.ClientIdentityDocument.MaritalStatus)
                                            .IncludeOptimized(x => x.Profession)
                                            .IncludeOptimized(x => x.PhoneNumbers)
                                            .IncludeOptimized(x => x.Creator)
                                            .IncludeOptimized(x => x.Occupation)
                                            .IncludeOptimized(x => x.Nationality)
                                            .ToList();
        }
        public Client? GetClient(int id)
        {

            return InsuCoreDbContext.Clients.IncludeOptimized(x => x.ClientAddress)
                                            .IncludeOptimized(x => x.BirthDistrict)
                                            .IncludeOptimized(x => x.BirthDistrict.Province)
                                            //.IncludeOptimized(x => x.ClientDocuments)
                                            .IncludeOptimized(x => x.DegreeTitle)
                                            .IncludeOptimized(x => x.ClientSegment)
                                            .IncludeOptimized(x => x.ClientIdentityDocument)
                                            .IncludeOptimized(x => x.ClientIdentityDocument.MaritalStatus)
                                            .IncludeOptimized(x => x.Profession)
                                            .IncludeOptimized(x => x.PhoneNumbers)
                                            .IncludeOptimized(x => x.Creator)
                                            .IncludeOptimized(x => x.Occupation)
                                            .IncludeOptimized(x => x.Nationality)
                                            .FirstOrDefault(x=>x.Id==id);
        }
    }
}
