using InsuCore.Domain.Entities.Clients;
using InsuCore.Infrastructure.Repositories;

namespace InsuCore.Application.Services.Clients
{
    public class ClientService
    {

        private ClientRepository _clientRepository;

        public ClientService() {

            _clientRepository=new ClientRepository();
        }


        public Client Save(Client client) 
        { 
            return _clientRepository.Save(client);
        }
        public List<Client> GetClients()
        {
            return _clientRepository.GetClients();
        }
        public Client GetClient(int id)
        {
            return _clientRepository.GetClient(id);
        }

    }
}
