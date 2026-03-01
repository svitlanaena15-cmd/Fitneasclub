using System.Threading.Tasks;
using FitnessClub.BLL.Dtos;
using FitnessClub.DAL.UnitOfWork;
using FitnessClub.BLL.Mappers;

namespace FitnessClub.BLL.Services
{
    public class ReservationService : IReservationService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ReservationService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task MakeReservationAsync(ReservationDto reservationDto)
        {
            var entity = EntityToDtoMapper.MapToReservation(reservationDto);
            entity.ReservationTime = System.DateTime.Now;
            await _unitOfWork.Reservations.AddAsync(entity);
            await _unitOfWork.SaveAsync();
        }
    }
}