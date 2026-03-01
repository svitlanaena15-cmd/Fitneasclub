using System.Collections.Generic;
using System.Threading.Tasks;
using FitnessClub.BLL.Dtos;

namespace FitnessClub.BLL.Services
{
    public interface IClientService
    {
        Task<ClientDto> GetClientByIdAsync(int id);
        Task<IEnumerable<ClientDto>> GetAllClientsAsync();
        Task<ClientDto> AddClientAsync(ClientDto clientDto);
    }
}