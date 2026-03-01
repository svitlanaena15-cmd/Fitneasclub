using System.Collections.Generic;
using System.Threading.Tasks;
using FitnessClub.BLL.Dtos;
using FitnessClub.DAL.UnitOfWork;
using FitnessClub.BLL.Mappers;

namespace FitnessClub.BLL.Services
{
    public class ClubLocationService : IClubLocationService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ClubLocationService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ClubLocationDto> AddLocationAsync(ClubLocationDto dto)
        {
            var entity = EntityToDtoMapper.MapToClubLocation(dto);
            await _unitOfWork.Locations.AddAsync(entity);
            await _unitOfWork.SaveAsync();
            return EntityToDtoMapper.MapToClubLocationDto(entity); // повертаємо з Id
        }

        public async Task<IEnumerable<ClubLocationDto>> GetAllLocationsAsync()
        {
            var entities = await _unitOfWork.Locations.GetAllAsync();
            return EntityToDtoMapper.MapToClubLocationDtos(entities);
        }
    }
}