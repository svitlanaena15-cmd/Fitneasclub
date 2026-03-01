using System.Collections.Generic;
using System.Threading.Tasks;
using FitnessClub.BLL.Dtos;

namespace FitnessClub.BLL.Services
{
    public interface IClubLocationService
    {
        Task<ClubLocationDto> AddLocationAsync(ClubLocationDto dto);
        Task<IEnumerable<ClubLocationDto>> GetAllLocationsAsync();
    }
}