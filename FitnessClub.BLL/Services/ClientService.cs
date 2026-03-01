using System.Collections.Generic;
using System.Threading.Tasks;
using FitnessClub.BLL.Dtos;
using FitnessClub.DAL.UnitOfWork;
using FitnessClub.BLL.Mappers;

namespace FitnessClub.BLL.Services
{
    public class ClientService : IClientService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ClientService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ClientDto> GetClientByIdAsync(int id)
        {
            var entity = await _unitOfWork.Clients.GetByIdAsync(id);
            return EntityToDtoMapper.MapToClientDto(entity);
        }

        public async Task<IEnumerable<ClientDto>> GetAllClientsAsync()
        {
            var entities = await _unitOfWork.Clients.GetAllAsync();
            return EntityToDtoMapper.MapToClientDtos(entities);
        }

        public async Task<ClientDto> AddClientAsync(ClientDto clientDto)
        {
            var entity = EntityToDtoMapper.MapToClient(clientDto);
            await _unitOfWork.Clients.AddAsync(entity);
            await _unitOfWork.SaveAsync();
            return EntityToDtoMapper.MapToClientDto(entity); 
        }
    }
}