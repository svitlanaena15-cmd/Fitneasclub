using System.Collections.Generic;
using System.Threading.Tasks;
using FitnessClub.BLL.Dtos;
using FitnessClub.DAL.UnitOfWork;
using FitnessClub.BLL.Mappers;

namespace FitnessClub.BLL.Services
{
    public class ClassScheduleService : IClassScheduleService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ClassScheduleService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ClassScheduleDto> AddScheduleAsync(ClassScheduleDto dto)
        {
            var entity = EntityToDtoMapper.MapToClassSchedule(dto);
            await _unitOfWork.Schedules.AddAsync(entity);
            await _unitOfWork.SaveAsync();
            return EntityToDtoMapper.MapToClassScheduleDto(entity); // з Id
        }

        public async Task<IEnumerable<ClassScheduleDto>> GetAllSchedulesAsync()
        {
            var entities = await _unitOfWork.Schedules.GetAllAsync();
            return EntityToDtoMapper.MapToClassScheduleDtos(entities);
        }
    }
}