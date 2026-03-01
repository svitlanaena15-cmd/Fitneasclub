using System.Collections.Generic;
using System.Threading.Tasks;
using FitnessClub.BLL.Dtos;

namespace FitnessClub.BLL.Services
{
    public interface IClassScheduleService
    {
        Task<ClassScheduleDto> AddScheduleAsync(ClassScheduleDto dto);
        Task<IEnumerable<ClassScheduleDto>> GetAllSchedulesAsync();
    }
}